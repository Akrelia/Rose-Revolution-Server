using RevolutionCore.Utils;
using RevolutionShared.Data;
using RevolutionShared.Rose.Data;
using RevolutionShared.Rose.Data.NPC;
using RevolutionShared.Rose.Data.NPC.Drops;
using RoseSandboxServer.Core.Entities;
using RoseSandboxServer.Networking.Contexts;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RoseSandboxServer.Core.World
{
    /// <summary>
    /// A ROSE Map.
    /// </summary>
    public class Map
    {
        int currentEntityID;
        MapData mapData;
        Dictionary<int, Entity> enemies;
        Dictionary<int, NPC> npcs;
        Dictionary<int, Player> players;
        Dictionary<int, ItemDrop> itemDrops;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="mapData">Map data.</param>
        public Map(MapData mapData)
        {
            this.mapData = mapData;

            players = new Dictionary<int, Player>();
            enemies = new Dictionary<int, Entity>();
            npcs = new Dictionary<int, NPC>();
            itemDrops = new Dictionary<int, ItemDrop>();
        }

        /// <summary>
        /// Update.
        /// </summary>
        /// <param name="context">Context.</param>
        /// <returns></returns>
        public async Task Update(TickContext context)
        {
            foreach (var player in players.Values)
            {
                await player.Update(context);
            }

            foreach (var entity in enemies.Values)
            {
                await entity.Update(context);
            }

            foreach (var npc in npcs.Values)
            {
                await npc.Update(context);
            }

            foreach (var itemDrop in itemDrops.Values)
            {
                await itemDrop.Update(context);
            }

            InternalUpdate(context);
        }

        /// <summary>
        /// Internal update.
        /// </summary>
        public void InternalUpdate(TickContext context)
        {
            CleanUpEntities(enemies);
            CleanUpEntities(npcs);
            CleanUpEntities(itemDrops);
        }

        /// <summary>
        /// Clean up entities that are not active anymore.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entities"></param>
        public void CleanUpEntities<T>(Dictionary<int, T> entities) where T : Entity
        {
            foreach (var id in entities.Values.Where(x => !x.isActive).Select(x => x.id).ToList())
            {
                entities.Remove(id);
            }
        }

        /// <summary>
        /// Get the default spawn of the map.
        /// </summary>
        /// <returns></returns>
        public MapSpawn GetDefaultSpawn()
        {
            var spawn = mapData.spawns.FirstOrDefault(e => e.name == "start") ?? mapData.spawns.FirstOrDefault(e => e.name == "restore"); // TODO : Avoid those legacy name to something better, like an enum

            return spawn;
        }

        /// <summary>
        /// Do zone damage to all entities in range.
        /// </summary>
        /// <param name="damage">Damage.</param>
        /// <param name="range">Range.</param>
        /// <param name="center">Center.</param>
        public void DoZoneDamage(int damage, int range, Player player)
        {
            var entities = GetNearbyEnemies(player, range);

            for (int i = 0; i < entities.Count; i++)
            {
                entities[i].DoDamage(damage, player);
            }
        }

        /// <summary>
        /// Spawn entity by ID.
        /// </summary>
        /// <param name="dataID">Data ID.</param>
        /// <param name="position">Position.</param>
        public Entity SpawnNPCByID(NPCData data, WorldPosition position)
        {
            var entityID = GetNewEntityId();

            NPC entity = new NPC(entityID, position, data, this);

            entity.position = position;

            npcs.Add(entityID, entity);

            return entity;
        }

        /// <summary>
        /// Spawn entity by ID.
        /// </summary>
        /// <param name="dataID">Data ID.</param>
        /// <param name="position">Position.</param>
        public Enemy SpawnEnemyByID(EnemyData data, WorldPosition position)
        {
            var entityID = GetNewEntityId();

            Enemy entity = new Enemy(entityID, position, data, this);

            entity.position = position;

            enemies.Add(entityID, entity);

            return entity;
        }

        /// <summary>
        /// Spawn a player in the map.
        /// </summary>
        /// <param name="name">Name of the player.</param>
        /// <param name="position">Position.</param>
        /// <returns>Player.</returns>
        public Player SpawnPlayer(Player player, WorldPosition position)
        {
            if (!players.ContainsKey(player.id))
            {
                var entityID = GetNewEntityId();

                player.id = entityID;
                player.position = position;

                players.Add(entityID, player);

                return player;
            }

            else
            {
                Logger.LogImportantMessage($"Player {player} already exists in map {mapData.mapName}");
            }

            return player;
        }

        /// <summary>
        /// Spawn an item drop in the map.
        /// </summary>
        /// <param name="dropData">Drop data.</param>
        /// <param name="worldPosition">World position.</param>
        /// <param name="owner">Owner.</param>
        /// <returns>Item drop.</returns>
        public ItemDrop SpawnItemDrop(DropData dropData, WorldPosition worldPosition, Player owner)
        {
            var id = GetNewEntityId(); // TODO : index per entity type when confirmed that we will not merge every entity type into one dictionary

            ItemDrop drop = new ItemDrop(id, dropData, worldPosition, this, owner);

            itemDrops.Add(id, drop);

            return drop;
        }

        /// <summary>
        /// Get random point around.
        /// </summary>
        /// <param name="range">Range.</param>
        /// <param name="position">Position.</param>
        /// <returns>Position.</returns>
        public WorldPosition GetRandomPointAround(float range, WorldPosition position)
        {
            return new WorldPosition(position.x + Tools.Random.NextFloat(-range, range), position.y, position.z + Tools.Random.NextFloat(-range, range)); // Square, for efficiency
        }

        /// <summary>
        /// Get a new entity id.
        /// </summary>
        /// <returns>ID.</returns>
        public int GetNewEntityId()
        {
            while (enemies.ContainsKey(currentEntityID))
            {
                Logger.LogImportantMessage($"COLLISION WOOHOO ! ID : {currentEntityID}");

                currentEntityID++;
            }

            return currentEntityID++;
        }

        /// <summary>
        /// Get entities nearby the client.
        /// </summary>
        /// <param name="originPlayer">Client.</param>
        /// <returns>List of nearby entities.</returns>
        public List<Player> GetNearbyPlayers(Player originPlayer)
        {
            var nearbyPlayers = new List<Player>();

            foreach (var player in players.Values)
            {
                if (WorldPosition.Distance(originPlayer.position, player.position) <= 10000)
                {
                    nearbyPlayers.Add(player);
                }
            }

            return nearbyPlayers;
        }

        /// <summary>
        /// Get entities nearby the client.
        /// </summary>
        /// <param name="player">Client.</param>
        /// <returns>List of nearby entities.</returns>
        public List<Enemy> GetNearbyEnemies(Player player, float range)
        {
            return GetNearbyEnemies(player.position, range);
        }

        /// <summary>
        /// Get entities nearby a position..
        /// </summary>
        /// <param name="position">Position.</param>
        /// <param name="range">Range.</param>
        /// <returns>Enemies.</returns>
        public List<Enemy> GetNearbyEnemies(WorldPosition position, float range)
        {
            var nearbyEntities = new List<Enemy>();

            foreach (Enemy entity in enemies.Values)
            {
                if (WorldPosition.Distance(position, entity.position) <= range)
                {
                    nearbyEntities.Add(entity);
                }
            }

            return nearbyEntities;
        }

        /// <summary>
        /// Remove a player from the map.
        /// </summary>
        /// <param name="client">Client.</param>
        public void RemovePlayer(Player player)
        {
            if (players.ContainsKey(player.id))
            {
                players.Remove(player.id);
            }

            else
            {
                Logger.LogImportantMessage($"Player {player} does not exist in map {mapData.mapName}");
            }
        }

        /// <summary>
        /// Remove an enemy.
        /// </summary>
        /// <param name="enemy">Enemy.</param>
        public void RemoveEnemy(Enemy enemy)
        {
            enemies.Remove(enemy.id);
        }

        /// <summary>
        /// Remove an item drop.
        /// </summary>
        /// <param name="itemDrop">Item drop.</param>
        public void RemoveItemDrop(ItemDrop itemDrop)
        {
            itemDrops.Remove(itemDrop.id);
        }

        /// <summary>
        /// Gets the map data associated with this map.
        /// </summary>
        public MapData MapData
        {
            get { return mapData; }
        }

        /// <summary>
        /// Gets the players currently in the map.
        /// </summary>
        public Dictionary<int, Player> Players
        {
            get { return players; }
        }

        /// <summary>
        /// Get the NPCs.
        /// </summary>
        public Dictionary<int, NPC> NPCs
        {
            get { return npcs; }
        }

        /// <summary>
        /// Gets the entities in the map.
        /// </summary>
        public Dictionary<int, Entity> Entities
        {
            get { return enemies; }
        }

        /// <summary>
        /// Get the item drops.
        /// </summary>
        public Dictionary<int, ItemDrop> ItemDrops
        {
            get { return itemDrops; }
        }

        /// <summary>
        /// Returns a string representation of the map, including its ID and name.
        /// </summary>
        /// <returns>String format.</returns>
        public override string ToString()
        {
            return $"[{mapData.ID}] {mapData.mapName}";
        }
    }
}
