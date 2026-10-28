using UnityEngine;

namespace ZENGGame.World.Generation
{
    public sealed class RoomData
    {
        public int Id { get; }
        public RectInt Bounds { get; }
        public Vector2Int Center => new Vector2Int(
            Bounds.xMin + Bounds.width / 2,
            Bounds.yMin + Bounds.height / 2);

        public RoomData(int id, RectInt bounds)
        {
            Id = id;
            Bounds = bounds;
        }
    }
}
