using RevolutionCore.Services;
using RoseSandboxServer.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoseSandboxServer.Networking.Contexts
{
    /// <summary>
    /// Player context.
    /// </summary>
    public class PlayerContext : Context
    {
        Player player;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="player"></param>
        public PlayerContext(Player player)
        {
            this.player = player;
        }

        /// <summary>
        /// Get the player.
        /// </summary>
        public Player Player
        {
            get { return player; }
        }
    }
}
