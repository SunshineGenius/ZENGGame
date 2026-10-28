using System.Collections.Generic;

namespace ZENGGame.World.Generation
{
    public sealed class RoomGraph
    {
        public struct Edge
        {
            public readonly int A;
            public readonly int B;
            public Edge(int a, int b) { A = a; B = b; }
        }

        private readonly List<Edge> edges = new List<Edge>();
        public IReadOnlyList<Edge> Edges => edges;
        public void Connect(RoomData a, RoomData b)
        {
            if (a == null || b == null || a.Id == b.Id) return;
            edges.Add(new Edge(a.Id, b.Id));
        }
    }
}
