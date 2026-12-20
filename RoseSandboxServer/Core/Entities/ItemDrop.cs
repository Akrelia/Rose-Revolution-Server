using RevolutionCore.Configurations;
using RevolutionCore.Utils;
using RevolutionShared.Data;
using RevolutionShared.Networking.Packets;
using RevolutionShared.Rose.Data;
using RevolutionShared.Rose.Data.NPC.Drops;
using RoseSandboxServer.Core.World;
using RoseSandboxServer.Networking.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoseSandboxServer.Core.Entities
{
    /// <summary>
    /// Item drop.
    /// </summary>
    public class ItemDrop : Entity
    {
        public Player owner;
        public DropData data;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="id">ID.</param>
        /// <param name="position">Position.</param>
        /// <param name="type">Type.</param>
        /// <param name="map">Map.</param>
        /// <param name="owner">Owner.</param>
        public ItemDrop(int id,DropData data, WorldPosition position, Map map, Player owner) : base(id, position, EntityType.ItemDrop, map)
        {
            this.data = data;
            this.owner = owner;
        }

        /// <summary>
        /// Update the item drop.
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public override async Task Update(TickContext context)
        {
            if (isActive)
            {
                await base.Update(context);

                if (IsExpired(context.Time))
                {
                    context.AddMapPacket(Packets.RemoveItemDrop(id), map);

                    isActive = false;
                }
            }
        }

        /// <summary>
        /// Pick up the item.
        /// </summary>
        /// <param name="player">Player.</param>
        public void PickUp(Player player)
        {
            isActive = false;

            // Give the item here or just call player.AddItem
        }


        /// <summary>
        /// Check if the player can pick up the item drop.
        /// </summary>
        /// <param name="player">Player.</param>
        /// <returns>Player.</returns>
        public bool CanPickUp(Player player)
        {
            if (!isActive)
            {
                return false;
            }

            if (owner != null) // Not all item drops have an owner, some are free for all
            {
                return owner == player;
            }

            else
            {
                return true;
            }
        }

        /// <summary>
        /// Write the item drop to the packet.
        /// </summary>
        /// <param name="packet">Packet.</param>
        public override void WriteToPacket(PacketOut packet)
        {
            base.WriteToPacket(packet);

            packet.AddNew(ToItemDropInfos());
        }

        /// <summary>
        /// Convert to item drop infos.
        /// </summary>
        /// <returns></returns>
        public ItemDropInfos ToItemDropInfos()
        {
            return new ItemDropInfos(data.Type, data.ID);
        }

        /// <summary>
        /// TO sub infos.
        /// </summary>
        /// <returns></returns>
        public override ServerEntityInfos ToSubInfos()
        {
            return null;
        }

        /// <summary>
        /// Check if the item drop is expired.
        /// </summary>
        /// <param name="currentTime">Current time.</param>
        /// <returns>Expiration.</returns>
        public bool IsExpired(double currentTime)
        {
            return startingTime + SandboxConfiguration.DropDuration <= currentTime;
        }
    }
}
