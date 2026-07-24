using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(NoPlacementCollision.NoPlacementCollisionMod), "No Placement Collision", "1.0.0", "Codex")]
[assembly: MelonGame("Hinterland", "TheLongDark")]

namespace NoPlacementCollision;

public sealed class NoPlacementCollisionMod : MelonMod
{
    public override void OnInitializeMelon()
    {
        LoggerInstance.Msg("已加载：物品与安全屋家具摆放将忽略碰撞重叠。");
    }
}

[HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.ObjectToPlaceOverlapsWithObjectsThatBlockPlacement))]
internal static class IgnorePlacementBlockerOverlapPatch
{
    private static void Postfix(ref Collider __result) => __result = null!;
}

[HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.CheckBoundsAgainstObjectsThatBlockPlacement))]
internal static class IgnorePlacementObjectBoundsPatch
{
    private static void Postfix(ref Collider __result) => __result = null!;
}

[HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.CheckBoundsAgainstBlockPlacementColliders))]
internal static class IgnorePlacementColliderBoundsPatch
{
    private static void Postfix(ref Collider __result) => __result = null!;
}

[HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.HasCollisionPenetration))]
internal static class IgnorePlacementPenetrationPatch
{
    private static void Postfix(ref bool __result) => __result = false;
}

[HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.HasOverlapsWithWallObjects))]
internal static class IgnorePlacementWallOverlapPatch
{
    private static void Postfix(ref bool __result) => __result = false;
}

[HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.ObjectToPlaceOverlapsWithInteractiveProp))]
internal static class IgnorePlacementInteractivePropOverlapPatch
{
    private static void Postfix(ref bool __result) => __result = false;
}

[HarmonyPatch(typeof(DecorationPlacePoint), nameof(DecorationPlacePoint.GetOverlappingDecoration))]
internal static class IgnoreDecorationPointOverlapPatch
{
    private static void Postfix(ref DecorationItem __result) => __result = null!;
}
