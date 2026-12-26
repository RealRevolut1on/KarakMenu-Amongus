using AmongUs.GameOptions;
using HarmonyLib;

namespace KarakMenu;

// Applies the roles chosen in the Assign Roles window when the host starts
// a normal game. While assignments are present, the game's own role
// assignment is skipped so it cannot add or overwrite roles. Unassigned
// players become Crewmate.
public static class ManualRoleAssignment
{
    public static bool AppliedThisGame;

    public static void Reset()
    {
        AppliedThisGame = false;
    }

    public static void ApplyAll()
    {
        AppliedThisGame = true;

        var assignments = new System.Collections.Generic.Dictionary<byte, RoleTypes>(RolesUI.AssignedRoles);
        RolesUI.AssignedRoles.Clear();

        var players = PlayerControl.AllPlayerControls;
        if (players == null) return;

        var ghostRoles = new System.Collections.Generic.List<(PlayerControl player, RoleTypes role)>();
        var normalRoles = new System.Collections.Generic.List<(PlayerControl player, RoleTypes role)>();

        foreach (var player in players)
        {
            if (player == null || player.Data == null || player.Data.Disconnected) continue;

            RoleTypes role = assignments.TryGetValue(player.PlayerId, out var assigned)
                ? assigned
                : RoleTypes.Crewmate;

            if (RoleManager.IsGhostRole(role))
            {
                ghostRoles.Add((player, role));
            }
            else
            {
                normalRoles.Add((player, role));
            }
        }

        // Assign ghost roles first so the final SetRole RPC is a non-ghost
        // role; otherwise the intro cutscene can fail to start.
        var ordered = new System.Collections.Generic.List<(PlayerControl player, RoleTypes role)>(ghostRoles.Count + normalRoles.Count);
        ordered.AddRange(ghostRoles);
        ordered.AddRange(normalRoles);

        for (int i = 0; i < ordered.Count; i++)
        {
            var (player, role) = ordered[i];
            if (player == null) continue;

            if (RoleManager.IsGhostRole(role) && i == ordered.Count - 1)
            {
                player.RpcSetRole(RoleManager.IsImpostorRole(role) ? RoleTypes.Impostor : RoleTypes.Crewmate);
            }

            player.RpcSetRole(role);
        }
    }
}

[HarmonyPatch(typeof(LogicRoleSelectionNormal), nameof(LogicRoleSelectionNormal.AssignRolesForTeam))]
public static class LogicRoleSelectionNormal_AssignRolesForTeam
{
    public static bool Prefix()
    {
        if (!Utils.isHost) return true;
        if (RolesUI.AssignedRoles.Count == 0 && !ManualRoleAssignment.AppliedThisGame) return true;

        if (!ManualRoleAssignment.AppliedThisGame)
        {
            ManualRoleAssignment.ApplyAll();
        }

        // Skip Among Us's random/default role distribution entirely.
        return false;
    }
}

[HarmonyPatch(typeof(GameManager), nameof(GameManager.StartGame))]
public static class GameManager_StartGame_ManualRoleReset
{
    public static void Prefix()
    {
        ManualRoleAssignment.Reset();
    }
}

[HarmonyPatch(typeof(LobbyBehaviour), nameof(LobbyBehaviour.Start))]
public static class LobbyBehaviour_Start_ManualRoleReset
{
    public static void Postfix()
    {
        ManualRoleAssignment.Reset();
    }
}
