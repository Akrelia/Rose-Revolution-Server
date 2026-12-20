using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevolutionCore.Configurations
{
    /// <summary>
    /// Configuration for the sandbox server.
    /// </summary>
    public class SandboxConfiguration : ServerConfiguration
    {
        /// <summary>
        /// Server address.
        /// </summary>
        private static string SandboxServerLocalAddress = "192.168.1.198";
        /// <summary>
        /// Server port.
        /// </summary>
        private static short SandboxServerLocalPort = 27900;
        /// <summary>
        /// Server address.
        /// </summary>
        private static string SandboxServerAddress = "192.168.1.57";
        /// <summary>
        /// Server port.
        /// </summary>
        private static short SandboxServerPort = 27900;
        /// <summary>
        /// Server isc port.
        /// </summary>
        private static short SandboxServerPortIsc = 30010;
        /// <summary>
        /// Starting map id.
        /// </summary>  
        public int StartingMapID = 61;
        /// <summary>
        /// Max monster spawn amount.
        /// </summary>
        public int MaxMonsterSpawnAmount = 100;
        /// <summary>
        /// MOTD.
        /// </summary>
        public string MOTD = "Welcome to the Sandbox server of Rose Revolution !";
        /// <summary>
        /// Drop duration (in seconds).
        /// </summary>
        public static float DropDuration = 120;

        /// <summary>
        /// Constructor.
        /// </summary>
        public SandboxConfiguration() : base(
#if DEBUG
            SandboxServerLocalAddress, SandboxServerLocalPort, SandboxServerPortIsc
#else
    SandboxServerAddress, SandboxServerPort, SandboxServerPortIsc
#endif
        )
        {
        }
    }
}
