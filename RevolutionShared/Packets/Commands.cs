using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevolutionShared.Packets
{
    /// <summary>
    /// Every packet commands from the client
    /// </summary>
    public enum ClientCommands : short
    {
        Ping = 0x998,
        Pong = 0x999,
        ConnectSandbox = 0x1000,
        SendNormalChat = 0x1001,
        SendShout = 0x1002,
        DisconnectSandbox = 0x1003,
        GetWorld = 0x1004,
        Move = 0x1005,
        Equip = 0x1006,
        PickUp = 0x1007,
        GMCommandSpawnMonster = 0x4500,
        GMCommandDamage = 0x4501
    }

    /// <summary>
    /// Every packet commands from the server.
    /// </summary>
    public enum ServerCommands : short
    {
        Ping = 0x998,
        Pong = 0x999,
        SandboxConnectionResponse = 0x1000,
        AddEntities = 0x1001,
        MessageReceived = 0x1002,
        PlayerConnected = 0x1003,
        PlayerDisconnected = 0x1004,
        SendWorld = 0x1005,
        PlayerMoved = 0x1006,
        PlayerUpdate = 0x1007,
        PlayerAction = 0x1008,
        SendSystemMessage = 0x1100,
        GMCommandExecuted = 0x2000,
        EntityUpdate = 0x2001,
        EntityDeath = 0x2002,
        AddItemDrop = 0x2011,
        ItemDropRemoved = 0x2012
    }
}
