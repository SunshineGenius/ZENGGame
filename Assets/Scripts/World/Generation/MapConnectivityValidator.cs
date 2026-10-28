using System.Collections.Generic;
using UnityEngine;

namespace ZENGGame.World.Generation
{
    public static class MapConnectivityValidator
    {
        // BFS through walkable grid cells (not just through graph edges).
        public static bool AllRoomsReachable(MapData map)
        {
            if (map == null || map.Rooms.Count == 0) return false;
            var visited = new bool[map.Width, map.Height];
            var queue = new Queue<Vector2Int>();
            Vector2Int start = map.Rooms[0].Center;
            if (!map.IsFloor(start.x, start.y)) return false;
            visited[start.x, start.y] = true;
            queue.Enqueue(start);
            int[] dx = { 1, -1, 0, 0 };
            int[] dy = { 0, 0, 1, -1 };
            while (queue.Count > 0)
            {
                Vector2Int p = queue.Dequeue();
                for (int i = 0; i < 4; i++)
                {
                    int x = p.x + dx[i], y = p.y + dy[i];
                    if (!map.IsFloor(x, y) || visited[x, y]) continue;
                    visited[x, y] = true;
                    queue.Enqueue(new Vector2Int(x, y));
                }
            }
            foreach (RoomData room in map.Rooms)
            {
                Vector2Int c = room.Center;
                if (!visited[c.x, c.y]) return false;
            }
            return true;
        }
    }
}
