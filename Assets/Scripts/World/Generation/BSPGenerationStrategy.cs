using System;
using System.Collections.Generic;
using UnityEngine;

namespace ZENGGame.World.Generation
{
    // Strategy Pattern: BSP rooms + hierarchy-derived room graph + L-shaped corridors.
    public sealed class BSPGenerationStrategy : IMapGenerationStrategy
    {
        private System.Random rng;
        private MapData map;
        private MapGenerationSettings settings;
        private RoomGraph graph;

        public MapData Generate(MapGenerationSettings configuration, int seed)
        {
            configuration.Validate();
            settings = configuration;
            rng = new System.Random(seed);
            map = new MapData(settings.width, settings.height, seed);
            graph = new RoomGraph();
            BSPNode root = new BSPNode(new RectInt(1, 1, settings.width - 2, settings.height - 2));
            Split(root, 0);
            CreateRooms(root);
            ConnectSubtrees(root);
            map.Graph = graph;
            if (!MapConnectivityValidator.AllRoomsReachable(map))
                throw new InvalidOperationException("Generated map is disconnected.");
            return map;
        }

        private void Split(BSPNode node, int depth)
        {
            // Two child partitions must each have space for the minimum room plus margins.
            if (depth >= settings.maxSplitDepth) return;
            int minimumPartition = settings.minRoomSize + 2;
            bool canSplitVertical = node.Bounds.width >= minimumPartition * 2;
            bool canSplitHorizontal = node.Bounds.height >= minimumPartition * 2;
            if (!canSplitVertical && !canSplitHorizontal) return;
            bool vertical;
            if (!canSplitHorizontal) vertical = true;
            else if (!canSplitVertical) vertical = false;
            else if (node.Bounds.width > node.Bounds.height * 1.25f) vertical = true;
            else if (node.Bounds.height > node.Bounds.width * 1.25f) vertical = false;
            else vertical = rng.Next(2) == 0;

            RectInt a, b;
            if (vertical)
            {
                int split = rng.Next(minimumPartition, node.Bounds.width - minimumPartition + 1);
                a = new RectInt(node.Bounds.x, node.Bounds.y, split, node.Bounds.height);
                b = new RectInt(node.Bounds.x + split, node.Bounds.y, node.Bounds.width - split, node.Bounds.height);
            }
            else
            {
                int split = rng.Next(minimumPartition, node.Bounds.height - minimumPartition + 1);
                a = new RectInt(node.Bounds.x, node.Bounds.y, node.Bounds.width, split);
                b = new RectInt(node.Bounds.x, node.Bounds.y + split, node.Bounds.width, node.Bounds.height - split);
            }
            node.SetChildren(new BSPNode(a), new BSPNode(b));
            Split(node.Left, depth + 1);
            Split(node.Right, depth + 1);
        }

        private void CreateRooms(BSPNode node)
        {
            if (!node.IsLeaf)
            {
                CreateRooms(node.Left);
                CreateRooms(node.Right);
                return;
            }
            int maxW = Math.Min(settings.maxRoomSize, node.Bounds.width - 2);
            int maxH = Math.Min(settings.maxRoomSize, node.Bounds.height - 2);
            if (maxW < settings.minRoomSize || maxH < settings.minRoomSize)
                throw new InvalidOperationException("BSP leaf is too small for a room.");
            int w = rng.Next(settings.minRoomSize, maxW + 1);
            int h = rng.Next(settings.minRoomSize, maxH + 1);
            int x = rng.Next(node.Bounds.xMin + 1, node.Bounds.xMax - w);
            int y = rng.Next(node.Bounds.yMin + 1, node.Bounds.yMax - h);
            node.Room = new RoomData(map.Rooms.Count, new RectInt(x, y, w, h));
            map.AddRoom(node.Room);
            for (int ix = x; ix < x + w; ix++)
                for (int iy = y; iy < y + h; iy++) map.SetFloor(ix, iy);
        }

        // Returns one representative room. Every internal node connects its two subtrees.
        private RoomData ConnectSubtrees(BSPNode node)
        {
            if (node.IsLeaf) return node.Room;
            RoomData a = ConnectSubtrees(node.Left);
            RoomData b = ConnectSubtrees(node.Right);
            graph.Connect(a, b);
            CarveCorridor(a.Center, b.Center);
            return rng.Next(2) == 0 ? a : b;
        }

        private void CarveCorridor(Vector2Int a, Vector2Int b)
        {
            bool horizontalFirst = rng.Next(2) == 0;
            if (horizontalFirst)
            {
                Horizontal(a.x, b.x, a.y);
                Vertical(a.y, b.y, b.x);
            }
            else
            {
                Vertical(a.y, b.y, a.x);
                Horizontal(a.x, b.x, b.y);
            }
        }

        private void Horizontal(int x1, int x2, int y)
        {
            for (int x = Math.Min(x1, x2); x <= Math.Max(x1, x2); x++)
                CarveBrush(x, y);
        }
        private void Vertical(int y1, int y2, int x)
        {
            for (int y = Math.Min(y1, y2); y <= Math.Max(y1, y2); y++)
                CarveBrush(x, y);
        }
        private void CarveBrush(int x, int y)
        {
            for (int dx = 0; dx < settings.corridorWidth; dx++)
                for (int dy = 0; dy < settings.corridorWidth; dy++)
                    map.SetFloor(x + dx, y + dy);
        }
    }
}
