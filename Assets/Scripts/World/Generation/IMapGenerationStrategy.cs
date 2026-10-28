namespace ZENGGame.World.Generation
{
    public interface IMapGenerationStrategy
    {
        MapData Generate(MapGenerationSettings settings, int seed);
    }
}
