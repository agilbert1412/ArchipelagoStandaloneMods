namespace FishGetTired
{
    public class ModConfig
    {
        /// <summary>
        /// Delay in seconds before the fish starts getting tired
        /// </summary>
        public int DelayUntilTired { get; set; } = 10;

        /// <summary>
        /// Once the fish is starting to be tired, how much difficulty it should lose per second
        /// </summary>
        public int TiredPerSecond { get; set; } = 1;

        /// <summary>
        /// Maximum difficulty reduction the fish can reach by being tired
        /// </summary>
        public int MaxTired { get; set; } = 30;
    }
}
