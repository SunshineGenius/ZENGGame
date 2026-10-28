using System;
using UnityEngine;

namespace ZENGGame.World.Generation
{
    [Serializable]
    public sealed class MapGenerationSettings
    {
        [Min(16)] public int width = 48;
        [Min(16)] public int height = 48;
        [Min(3)] public int minRoomSize = 5;
        [Min(3)] public int maxRoomSize = 10;
        [Range(0, 8)] public int maxSplitDepth = 4;
        [Min(1)] public int corridorWidth = 1;
        public int seed = 12345;
        public bool randomSeed;

        public void Validate()
        {
            if (width < 16 || height < 16) throw new ArgumentException("Map must be at least 16x16.");
            if (minRoomSize < 3 || maxRoomSize < minRoomSize) throw new ArgumentException("Invalid room sizes.");
            if (maxRoomSize > Math.Min(width, height) - 2) throw new ArgumentException("Maximum room size too large.");
            if (corridorWidth < 1 || corridorWidth > 4) throw new ArgumentException("Corridor width must be 1..4.");
            if (maxSplitDepth < 0 || maxSplitDepth > 8) throw new ArgumentException("Invalid BSP depth.");
        }
    }
}
