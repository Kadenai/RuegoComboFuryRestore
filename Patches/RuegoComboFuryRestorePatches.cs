using HarmonyLib;
using Il2CppGame.Components.Attack;
using Il2CppTGK.Game.Components.Attack;
using Il2CppTGK.Game.Components.Attack.Data;

namespace BlasII.RuegoComboFuryRestore.Patches;

internal static class RuegoComboFuryRestorePatches
{
    private const int RuegoCombo4 = -222371600;
    private const int RuegoCombo4Berserk = 1199531546;

    internal static BladeBerserkModeFiller BerserkModeFiller { get; set; }

    internal static void FillIfRuegoComboFinisher(AttackInfo attackInfo)
    {
        if (attackInfo?.attackReceiver == null)
            return;

        int attackId = attackInfo.attackID.id;
        if (attackId == RuegoCombo4 || attackId == RuegoCombo4Berserk)
            BerserkModeFiller?.ForceFill();
    }
}

[HarmonyPatch(typeof(BladeBerserkModeFiller), nameof(BladeBerserkModeFiller.OnEnable))]
internal static class BladeBerserkModeFillerOnEnablePatch
{
    private static void Postfix(BladeBerserkModeFiller __instance)
    {
        RuegoComboFuryRestorePatches.BerserkModeFiller = __instance;
    }
}

[HarmonyPatch(typeof(HitJump), nameof(HitJump.OnAttackHit))]
internal static class HitJumpOnAttackHitPatch
{
    private static void Postfix(AttackInfo attackInfo)
    {
        RuegoComboFuryRestorePatches.FillIfRuegoComboFinisher(attackInfo);
    }
}
