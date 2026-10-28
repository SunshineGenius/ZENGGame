using System.Collections.Generic;
using UnityEngine;

namespace ZENGGame.World.Generation
{
    public sealed class MapData
    {
        private readonly bool[,] floor;
        private readonly List<RoomData> rooms = new List<RoomData>();
        public int Width { get; }
        public int Height { get; }
        public int Seed { get; }
        public IReadOnlyList<RoomData> Rooms => rooms;
        public RoomGraph Graph { get; internal set; }

        public MapData(int width, int height, int seed)
        {
            Width = width;
            Height = height;
            Seed = seed;
            floor = new bool[width, height];
        }

        public bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;
        public bool IsFloor(int x, int y) => InBounds(x, y) && floor[x, y];
        public void SetFloor(int x, int y)
        {
            if (InBounds(x, y)) floor[x, y] = true;
        }
        public void AddRoom(RoomData room) => rooms.Add(room);
    }
}
