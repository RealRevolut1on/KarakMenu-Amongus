using HarmonyLib;
using Hazel;
using InnerNet;
using UnityEngine;

namespace KarakMenu;

// Extend Lobby Timer: when enabled, responds to the LobbyTimeExpiring RPC by
// sending back an ExtendLobbyTimer RPC, pushing the lobby close timer back
// to ~13 minutes instead of 10. Host-only.
[HarmonyPatch(typeof(LobbyBehaviour), nameof(LobbyBehaviour.HandleRpc))]
public static class LobbyBehaviour_HandleRpc_ExtendLobbyTimer
{
    public static bool Prefix(byte callId, MessageReader reader)
    {
        if (!CheatToggles.extendLobbyTimer || !AmongUsClient.Instance.AmHost || callId != (byte)RpcCalls.LobbyTimeExpiring) return true;

        int timeRemaining = reader.ReadPackedInt32();
        bool extensionAvailable = reader.ReadBoolean();

        int hostId = 255;
        int extensionId = 0;
        int extensionTime = 0;
        if (extensionAvailable)
        {
            hostId = reader.ReadPackedInt32();
            extensionId = reader.ReadPackedInt32();
            extensionTime = reader.ReadPackedInt32();
        }

        if (!extensionAvailable) return true;

        KarakCheats.ExtendLobbyTimerSend(extensionId);
        return false;
    }
}

// Rejoin Lobby on Game End: automatically clicks Play Again when the game
// ends so you rejoin the lobby instead of going to the main menu.
[HarmonyPatch(typeof(EndGameManager), nameof(EndGameManager.Start))]
public static class EndGameManager_Start_RejoinLobby
{
    public static void Postfix(EndGameManager __instance)
    {
        KarakNpiShim.Reset();

        if (!CheatToggles.rejoinLobby) return;
        try
        {
            __instance.Navigation.NextGame();
            if (__instance.Navigation.PlayAgainButton != null)
                Object.Destroy(__instance.Navigation.PlayAgainButton.gameObject);
        }
        catch { }
    }
}
