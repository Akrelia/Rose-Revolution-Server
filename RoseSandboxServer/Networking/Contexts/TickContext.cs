using RevolutionCore.Services;

namespace RoseSandboxServer.Networking.Contexts
{
    /// <summary>
    /// Tick context.
    /// </summary>
    public class TickContext : Context
    {
        double time;
        GameData data;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="time">Time.</param>
        public TickContext(double time, GameData data) : base()
        {
            this.time = time;
            this.data = data;
        }

        /// <summary>
        /// Get the time elapsed since last tick.
        /// </summary>
        public double Time
        {
            get { return time; }
        }

        /// <summary>
        /// Get the game data.
        /// </summary>
        public GameData Data
        {
            get { return data; }
        }
    }
}
