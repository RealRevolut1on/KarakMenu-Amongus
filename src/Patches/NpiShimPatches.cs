using HarmonyLib;

namespace KarakMenu;

// Guards needed after spawning a hijacked PlayerControl (used by Revive,
// Give Noclip and Set Level). Once a local client owns an extra spawned
// PlayerControl, normal RpcShapeshift/RpcSetRole calls on other players are
// rejected by the game / flagged by the server, so block them while active.
public static class KarakNpiShim
{
    public static bool Active;

    public static void Reset()
    {
        Active = false;
    }
}

[HarmonyPatch(typeof(LobbyBehaviour), nameof(LobbyBehaviour.Start))]
public static class LobbyBehaviour_Start_NpiShimReset
{
    public static void Postfix() => KarakNpiShim.Reset();
}

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcShapeshift))]
public static class PlayerControl_RpcShapeshift_NpiShim
{
    public static bool Prefix(PlayerControl __instance)
    {
        if (!KarakNpiShim.Active) return true;
        try { __instance.RejectShapeshift(); } catch { }
        return false;
    }
}

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcSetRole))]
public static class PlayerControl_RpcSetRole_NpiShim
{
    public static bool Prefix()
    {
        return !KarakNpiShim.Active;
    }
}

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.ReportDeadBody))]
public static class PlayerControl_ReportDeadBody_NpiShim
{
    public static bool Prefix(PlayerControl __instance, NetworkedPlayerInfo target)
    {
        // A player given noclip via the kill + restore-role trick still has a
        // body on their own screen; don't let them report it.
        return !(KarakNpiShim.Active && __instance.Data == target);
    }
}
