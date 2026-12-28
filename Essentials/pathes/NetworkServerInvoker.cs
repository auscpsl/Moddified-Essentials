
using HarmonyLib;
using Mirror;
using System;

namespace Essentials.Paths
{
    internal class NetworkServerInvoker
    {
        private delegate void SendSpawnMessageDelegate(NetworkIdentity identity, NetworkConnection conn);

        private static readonly SendSpawnMessageDelegate _sendSpawnMessage;

        static NetworkServerInvoker()
        {
            var method = AccessTools.Method("Mirror.NetworkServer:SendSpawnMessage");
            if (method == null)
            {
                throw new Exception("Mirror.NetworkServer:SendSpawnMessage method not found via reflection - this likely means the game's Mirror version changed and the Harmony/reflection target needs updating.");
            }

            _sendSpawnMessage = (SendSpawnMessageDelegate)Delegate.CreateDelegate(typeof(SendSpawnMessageDelegate), method);
        }

        public static void InvokeSendSpawnMessage(NetworkIdentity identity, NetworkConnection conn)
        {
            _sendSpawnMessage?.Invoke(identity, conn);
        }
    }
}