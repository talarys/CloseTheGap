using System;
using HarmonyLib;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.UnitLogic;
using Kingmaker.UnitLogic.Abilities.Blueprints;
using Kingmaker.UnitLogic.Commands;
using Kingmaker.UnitLogic.Commands.Base;
using Kingmaker.Utility;
using UnityModManagerNet;

namespace CloseTheGap
{
#if DEBUG
    [EnableReloading]
#endif
    static class Main
    {
        public static bool Enabled;
        public static UnityModManager.ModEntry ModEntry;
        public static SettingsModMenu Settings;
        static bool Load(UnityModManager.ModEntry modEntry)
        {
            Settings = new SettingsModMenu();
            var harmony = new Harmony(modEntry.Info.Id);
            ModEntry = modEntry;
            Enabled = true;
            modEntry.OnToggle = OnToggle;
#if DEBUG
            modEntry.OnUnload = OnUnload;
#endif
            try
            {
                harmony.PatchAll();
            }
            catch (Exception ex)
            {
                modEntry.Logger.LogException(ex);
                modEntry.Logger.Error("Close the Gap failed to apply its patches; the game may have changed.");
                return false;
            }
            modEntry.Logger.Log($"Close the Gap {modEntry.Info.Version} loaded");
            return true;
        }
        static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            Enabled = value;
            return true;
        }

        static bool OnUnload(UnityModManager.ModEntry modEntry)
        {
            return true;
        }
    }

    internal class SettingsStarter
    {
        [HarmonyPatch(typeof(BlueprintsCache), nameof(BlueprintsCache.Init))]
        internal static class BlueprintsCache_Init_Patch
        {
            private static bool _initialized;

            [HarmonyPostfix]
            static void Postfix()
            {
                if (_initialized) return;
                _initialized = true;
                Main.Settings.Initialize();
            }
        }
    }

    /// <summary>
    /// Every attack-like command stores an "approach radius": the distance from the
    /// target at which the unit stops moving and starts acting. The game derives it
    /// from the current weapon's range, so reach weapons stop farther away than a
    /// mount can attack.
    ///
    /// This rewrites that radius to the configured distance, which is measured from
    /// the enemy's center but never smaller than the two units' body radii.
    /// </summary>
    internal static class ApproachDistanceHelper
    {
        internal static void Apply(UnitCommand command)
        {
            if (!Main.Enabled || command == null) return;

            var executor = command.Executor;
            var target = command.TargetUnit;
            if (executor == null || target == null) return;

            // Ranged characters must keep their weapon range: this mod is only for
            // closing the distance so that a mount can reach the target.
            if (UsesRangedWeapon(command, executor)) return;

            if (Main.Settings.OnlyMountedCharacters)
            {
                bool isPartOfMountedPair = executor.GetSaddledUnit() != null || executor.SaddledPart != null;
                if (!isPartOfMountedPair) return;
            }

            var executorView = executor.View;
            var targetView = target.View;
            if (executorView == null || targetView == null) return;

            int setting = Main.Settings.ApproachDistance;
            float bodyRadius = executorView.Corpulence + targetView.Corpulence;
            float requestedDistance = setting.Feet().Meters;
            float closestAllowed = (float)Math.Max(bodyRadius, requestedDistance);

            if (command.ApproachRadius > closestAllowed)
            {
                command.ApproachRadius = closestAllowed;
            }
        }

        private static bool UsesRangedWeapon(UnitCommand command, UnitEntityData executor)
        {
            var weapon = (command as UnitAttack)?.PlannedAttack?.Hand?.Weapon
                         ?? executor.GetThreatHand()?.Weapon
                         ?? executor.GetFirstWeapon();
            return weapon?.Blueprint != null && weapon.Blueprint.IsRanged;
        }
    }

    [HarmonyPatch(typeof(UnitAttack), nameof(UnitAttack.Init))]
    static class UnitAttack_Init_Patch
    {
        [HarmonyPostfix]
        static void Postfix(UnitAttack __instance)
        {
            ApproachDistanceHelper.Apply(__instance);
        }
    }

    [HarmonyPatch(typeof(UnitAttack), "UpdateTarget")]
    static class UnitAttack_UpdateTarget_Patch
    {
        [HarmonyPostfix]
        static void Postfix(UnitAttack __instance)
        {
            ApproachDistanceHelper.Apply(__instance);
        }
    }

    /// <summary>
    /// Weapon-range abilities such as Cleave, Great Cleave, Vital Strike and similar
    /// attacks are UnitUseAbility commands, not UnitAttack. They use the same
    /// approach-radius movement, so clamp them too. Ranged spells keep their normal
    /// range and are deliberately not affected.
    /// </summary>
    [HarmonyPatch(typeof(UnitUseAbility), nameof(UnitUseAbility.Init))]
    static class UnitUseAbility_Init_Patch
    {
        [HarmonyPostfix]
        static void Postfix(UnitUseAbility __instance)
        {
            var ability = __instance.Ability;
            if (ability?.Blueprint == null) return;
            if (ability.Range != AbilityRange.Weapon) return;
            ApproachDistanceHelper.Apply(__instance);
        }
    }

    /// <summary>
    /// The base game only chains the mount's attacks to the rider's regular full
    /// attack (UnitAttack). Weapon abilities such as Cleave move the mount but never
    /// give it an attack command. Mirror the full-attack delegation for those
    /// abilities so the mount moves and attacks together with the rider.
    /// </summary>
    [HarmonyPatch(typeof(UnitUseAbility), "TryDelegateCommandToMount")]
    static class UnitUseAbility_TryDelegateCommandToMount_Patch
    {
        [HarmonyPostfix]
        static void Postfix(UnitUseAbility __instance)
        {
            if (!Main.Enabled || !Main.Settings.MountAttacksWithAbilities) return;

            var ability = __instance.Ability;
            if (ability?.Blueprint == null || ability.Range != AbilityRange.Weapon) return;

            // Some abilities already delegate their own mount version.
            if (__instance.MountCommand != null) return;

            var target = __instance.TargetUnit;
            var mount = __instance.Executor?.GetSaddledUnit();
            if (target == null || mount == null || mount.Commands == null) return;

            var mountAttack = new UnitAttack(target)
            {
                CreatedByPlayer = __instance.CreatedByPlayer,
                NeedLoS = __instance.NeedLoS
            };
            mountAttack.AddRiderCommand(__instance);
            __instance.AddMountCommand(mountAttack);
            mount.Commands.Run(mountAttack);
        }
    }
}
