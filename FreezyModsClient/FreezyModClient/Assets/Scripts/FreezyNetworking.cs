using System;
using Riptide;
using Riptide.Utils;
using UnityEngine;

public class FreezyNetworking : MonoBehaviour
{
    public UnityGame CurrentGame;
    public Client client;
    public const ushort port = 14242;
    void Start()
    {
        CurrentGame = new("Wobbly Life", "1.0.0.2", "RubberBandGames");
        RiptideLogger.Initialize(print, print, Debug.LogWarning, Debug.LogError, true);
    }
    public void ChangeGame(UnityGame game)
    {
        CurrentGame = game;
    }
    void FixedUpdate()
    {
        client?.Update();
    }
    public void SendGameData()
    {
        Message message = Message.Create(MessageSendMode.Reliable, 1);
        message.AddString(CurrentGame.data);
        client.Send(message);
    }
    public void ConnectGame()
    {
        var address = $"127.0.0.1:{port}";

        client = new Client();
        client.Connect(address, 10);
        client.ClientConnected += (a, e) =>
        {
            print(client.IsConnected);
            SendGameData();
        };
    }
}

[Serializable]
public struct UnityGame
{
    public string productName;
    public string gameVersion;
    public string companyName;
    public string data => productName + gameVersion + companyName;
    public UnityGame(string productName, string gameVersion, string companyName)
    {
        this.productName = productName;
        this.gameVersion = gameVersion;
        this.companyName = companyName;
    }
}