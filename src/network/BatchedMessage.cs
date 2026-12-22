using AmongUs.GameOptions;
using AmongUs.InnerNet.GameDataMessages;
using Hazel;
using InnerNet;
using UnityEngine;

namespace KarakMenu
{
    // Builds a GameData message carrying RPCs/spawns for an arbitrary player.
    // Sending SetColor for another player is risky: colors are validated
    // server-side and duplicates get you kicked, so callers only queue
    // Set*Str cosmetics. The local apply (AmTarget) keeps the sender's own
    // screen in sync. SetName is deliberately NOT implemented: names are
    // validated even for the host on server-authoritative lobbies and will
    // get you kicked.
    internal class BatchedMessage
    {
        public readonly MessageWriter writer;
        public readonly int targetClientId;
        public bool skipLocalHandling = false;
        public int msgCount = 0;

        public BatchedMessage(int targetClientId = -1)
        {
            writer = MessageWriter.Get(SendOption.Reliable);

            this.targetClientId = targetClientId;
            if (targetClientId == -1)
            {
                writer.StartMessage(InnerNet.Tags.GameData);
                writer.Write(AmongUsClient.Instance.GameId);
            }
            else
            {
                writer.StartMessage(InnerNet.Tags.GameDataTo);
                writer.Write(AmongUsClient.Instance.GameId);
                writer.WritePacked(targetClientId);
            }
        }

        private bool IsGlobal
        {
            get { return !skipLocalHandling && targetClientId == -1; }
        }

        private bool AmTarget
        {
            get { return !skipLocalHandling && targetClientId == AmongUsClient.Instance.ClientId; }
        }

        // Original cosmetic batching applied locally for both broadcasts and
        // self-targeted batches; keep that behaviour for the Set*Str helpers.
        private bool ApplyCosmeticLocally
        {
            get { return targetClientId == -1 || targetClientId == AmongUsClient.Instance.ClientId; }
        }

        public void QueueSetColor(PlayerControl source, byte color)
        {
            if (ApplyCosmeticLocally)
            {
                source.SetColor(color);
            }

            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(source.NetId);
            writer.Write((byte)RpcCalls.SetColor);
            writer.Write(source.Data.NetId);
            writer.Write(color);
            writer.EndMessage();
            msgCount++;
        }

        public void QueueSetHatStr(PlayerControl source, string hat, byte seqId)
        {
            if (ApplyCosmeticLocally)
            {
                source.SetHat(hat, source.Data.DefaultOutfit.ColorId);
            }

            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(source.NetId);
            writer.Write((byte)RpcCalls.SetHatStr);
            writer.Write(hat);
            writer.Write(seqId);
            writer.EndMessage();
            msgCount++;
        }

        public void QueueSetSkinStr(PlayerControl source, string skin, byte seqId)
        {
            if (ApplyCosmeticLocally)
            {
                source.SetSkin(skin, source.Data.DefaultOutfit.ColorId);
            }

            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(source.NetId);
            writer.Write((byte)RpcCalls.SetSkinStr);
            writer.Write(skin);
            writer.Write(seqId);
            writer.EndMessage();
            msgCount++;
        }

        public void QueueSetVisorStr(PlayerControl source, string visor, byte seqId)
        {
            if (ApplyCosmeticLocally)
            {
                source.SetVisor(visor, source.Data.DefaultOutfit.ColorId);
            }

            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(source.NetId);
            writer.Write((byte)RpcCalls.SetVisorStr);
            writer.Write(visor);
            writer.Write(seqId);
            writer.EndMessage();
            msgCount++;
        }

        public void QueueSetPetStr(PlayerControl source, string pet, byte seqId)
        {
            if (ApplyCosmeticLocally)
            {
                source.SetPet(pet, source.Data.DefaultOutfit.ColorId);
            }

            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(source.NetId);
            writer.Write((byte)RpcCalls.SetPetStr);
            writer.Write(pet);
            writer.Write(seqId);
            writer.EndMessage();
            msgCount++;
        }

        public void QueueSetNamePlateStr(PlayerControl source, string nameplate, byte seqId)
        {
            if (ApplyCosmeticLocally)
            {
                source.SetNamePlate(nameplate);
            }

            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(source.NetId);
            writer.Write((byte)RpcCalls.SetNamePlateStr);
            writer.Write(nameplate);
            writer.Write(seqId);
            writer.EndMessage();
            msgCount++;
        }

        public void QueueExtendLobbyTimer(int extensionId)
        {
            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(LobbyBehaviour.Instance.NetId);
            writer.Write((byte)RpcCalls.ExtendLobbyTimer);
            writer.WritePacked(extensionId);
            writer.Write(true);
            writer.EndMessage();
            msgCount++;
        }

        public void QueueSpawn(InnerNetObject netObject, int ownerId = -2, SpawnFlags flags = SpawnFlags.None)
        {
            SpawnGameDataMessage spawn = AmongUsClient.Instance.CreateSpawnMessage(netObject, ownerId, flags);
            spawn.Serialize(writer);
            msgCount++;
        }

        public void QueueDespawn(InnerNetObject netObject)
        {
            // Keep a copy of the net object's net ID: RemoveNetObject resets
            // the instance's NetId to uint.MaxValue.
            uint netId = netObject.NetId;

            if (IsGlobal || AmTarget)
            {
                UnityEngine.Object.Destroy(netObject.gameObject);
                AmongUsClient.Instance.RemoveNetObject(netObject);
                if (AmTarget) return;
            }

            QueueDespawn(netId);
        }

        public void QueueDespawn(uint netId)
        {
            writer.StartMessage((byte)GameDataTypes.DespawnFlag);
            writer.WritePacked(netId);
            writer.EndMessage();
            msgCount++;
        }

        public void QueueMurderPlayer(PlayerControl source, PlayerControl target, MurderResultFlags result)
        {
            if (IsGlobal || AmTarget)
            {
                source.MurderPlayer(target, result);
                if (AmTarget) return;
            }

            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(source.NetId);
            writer.Write((byte)RpcCalls.MurderPlayer);
            writer.WritePacked(target.NetId);
            writer.Write((int)result);
            writer.EndMessage();
            msgCount++;
        }

        public void QueueSnapTo(PlayerControl source, Vector2 position)
        {
            if (IsGlobal || AmTarget)
            {
                source.NetTransform.SnapTo(position, (ushort)(source.NetTransform.lastSequenceId + 1));
                if (AmTarget) return;
            }

            ushort seqId = (ushort)(source.NetTransform.lastSequenceId + 2);

            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(source.NetTransform.NetId);
            writer.Write((byte)RpcCalls.SnapTo);
            NetHelpers.WriteVector2(position, writer);
            writer.Write(seqId);
            writer.EndMessage();
            msgCount++;
        }

        public void QueueSetLevel(PlayerControl source, uint level)
        {
            if (IsGlobal || AmTarget)
            {
                source.SetLevel(level);
                if (AmTarget) return;
            }

            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(source.NetId);
            writer.Write((byte)RpcCalls.SetLevel);
            writer.WritePacked(level);
            writer.EndMessage();
            msgCount++;
        }

        public void QueueSetRole(PlayerControl source, RoleTypes role, bool canOverride = false)
        {
            if (IsGlobal || AmTarget)
            {
                source.StartCoroutine(source.CoSetRole(role, canOverride));
                if (AmTarget) return;
            }

            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(source.NetId);
            writer.Write((byte)RpcCalls.SetRole);
            writer.Write((ushort)role);
            writer.Write(canOverride);
            writer.EndMessage();
            msgCount++;
        }

        public void QueueProtectPlayer(PlayerControl source, PlayerControl target)
        {
            QueueProtectPlayer(source, target, source.Data.DefaultOutfit.ColorId);
        }

        public void QueueProtectPlayer(PlayerControl source, PlayerControl target, int colorId)
        {
            if (IsGlobal || AmTarget)
            {
                source.ProtectPlayer(target, colorId);
                if (AmTarget) return;
            }

            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(source.NetId);
            writer.Write((byte)RpcCalls.ProtectPlayer);
            writer.WriteNetObject(target);
            writer.Write(colorId);
            writer.EndMessage();
            msgCount++;
        }

        public void QueueShapeshift(PlayerControl source, PlayerControl target, bool shouldAnimate)
        {
            if (IsGlobal || AmTarget)
            {
                source.Shapeshift(target, shouldAnimate);
                if (AmTarget) return;
            }

            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(source.NetId);
            writer.Write((byte)RpcCalls.Shapeshift);
            writer.WriteNetObject(target);
            writer.Write(shouldAnimate);
            writer.EndMessage();
            msgCount++;
        }

        public void FinishBatch()
        {
            writer.EndMessage();
            if (msgCount > 0)
            {
                AmongUsClient.Instance.SendOrDisconnect(writer);
            }
            writer.Recycle();
        }
    }
}
