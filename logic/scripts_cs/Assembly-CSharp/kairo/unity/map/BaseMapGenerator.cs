namespace kairo.unity.map;

public abstract class BaseMapGenerator : IMapGenerator
{
	public const int TYPE_WATER = 0;

	public const int TYPE_GROUND = 1;

	public const int TYPE_GRASS = 2;

	public const int TYPE_SAND = 3;

	public const int TYPE_ROCK = 4;

	public const int TYPE_VOLCANO = 5;

	public const int TYPE_SNOW = 6;

	public const int TYPE_SWAMP = 7;

	public const int TYPE_SNOW_SOIL = 8;

	public const int TYPE_DESERT_SOIL = 9;

	public const int TYPE_VOLCANO_SOIL = 10;

	public const int TYPE_ROCKY_SOIL = 11;

	public const int TYPE_SWAMP_SOIL = 12;

	public const int TYPE_GRASSLAND_SOIL = 13;

	public const int TYPE_END = 14;

	public static int[][][] TEXTURES;

	protected static readonly int[][] DIRECT;

	public abstract Map Generate(int width, int height);
}
