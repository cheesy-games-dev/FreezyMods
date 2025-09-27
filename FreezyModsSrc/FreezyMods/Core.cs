using MelonLoader;
using Riptide;
using Riptide.Utils;
using UnityEngine;

[assembly: MelonInfo(typeof(FreezyMods.Core), "FreezyMods", "1.0.0", "cheesydev", null)]
[assembly: MelonGame(null, null)]

namespace FreezyMods
{
    public class Core : MelonMod
    {
        public static Core Singleton;
        public UnityGame CurrentGame;
        public Server server;
        public const ushort port = 14242;

        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Initialized.");
            Singleton = this;
            CurrentGame = new UnityGame(Application.productName, Application.version, Application.companyName);
            RiptideLogger.Initialize(LoggerInstance.Msg, LoggerInstance.Msg, LoggerInstance.Warning, LoggerInstance.Error, true);
            MelonEvents.OnFixedUpdate.Subscribe(FixedUpdate);
            LoggerInstance.Msg(CurrentGame.data);
            StartServer();
        }

        private void FixedUpdate() {
            server?.Update();
        }

        [MessageHandler(1)]
        internal static void HandleReceivedJoinMessage(ushort clientId, Message message) {
            Singleton.server.TryGetClient(clientId, out var connection);
            Singleton.LoggerInstance.Msg(connection);
            if (message.GetString() != Singleton.CurrentGame.data) {

                Singleton.server.Disconnect(connection, DisconnectReason.ConnectionRejected);
                Singleton.LoggerInstance.Msg($"Disconnected: {connection}, Game did not match");
            }
        }

        private void StartServer() {
            server = new Server();
            server.Start(port, 1, 0);
            LoggerInstance.Msg(server.IsRunning);
        }
    }

    [Serializable]
    public struct UnityGame {
        public string productName;
        public string gameVersion;
        public string companyName;
        public string data => productName + gameVersion + companyName;
        public UnityGame(string productName, string gameVersion, string companyName) {
            this.productName = productName;
            this.gameVersion = gameVersion;
            this.companyName = companyName;
        }
    }

}