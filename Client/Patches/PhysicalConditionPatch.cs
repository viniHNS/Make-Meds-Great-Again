using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace MakeMedsGreatAgain.Patches
{
    /// <summary>
    /// Removes from the local player the movement restrictions of healing:
    /// HealingLegs (surgery, can't walk) and UsingMeds (can't sprint).
    /// The game sets both inside OnHealthEffectAdded with an inlined copy of
    /// SetPhysicalCondition, so a patch on SetPhysicalCondition never sees them.
    /// </summary>
    internal class PhysicalConditionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(Player), nameof(Player.OnHealthEffectAdded));
        }

        [PatchPostfix]
        private static void Postfix(Player __instance)
        {
            if (!__instance.IsYourPlayer || __instance.TryCast<HideoutPlayer>() != null)
            {
                return;
            }

            if (Plugin.CanWalkInSurgery.Value)
            {
                __instance.MovementContext.SetPhysicalCondition(EPhysicalCondition.HealingLegs, false);
            }

            if (Plugin.CanSprintUsingMeds.Value)
            {
                __instance.MovementContext.SetPhysicalCondition(EPhysicalCondition.UsingMeds, false);
            }
        }
    }
}
