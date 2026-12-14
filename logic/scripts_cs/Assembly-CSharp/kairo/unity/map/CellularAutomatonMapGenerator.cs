using System;
using data;

namespace kairo.unity.map;

public class CellularAutomatonMapGenerator : BaseMapGenerator
{
	private static readonly int[] RATES;

	public override Map Generate(int width, int height)
	{
		return null;
	}

	private int[][] CreateInitialStates(int width, int height, int margin, Func<int> func)
	{
		return null;
	}

	private int[][] CreateInitialStates(int[][] source, int sxi, int syi, int width, int height, int margin, Func<int, int> func)
	{
		return null;
	}

	private int[][] Simulate(int[][] initialStates, int sxi, int syi, int width, int height, int alive, int immutable, int itelation)
	{
		return null;
	}

	private void CopyStates(int[][] source, int[][] dest, int sxi, int syi, int width, int height)
	{
	}

	private static int GetState(int[][] states, int xi, int yi, int alive, int immutable)
	{
		return 0;
	}

	private static void AdjustState(int[][] states, int xi, int yi, int alive, int dead)
	{
	}

	private static bool CheckNeighborAll(int[][] states, int xi, int yi, Func<int, bool> predicate)
	{
		return false;
	}

	private static bool CheckNeighborAny(int[][] states, int xi, int yi, Func<int, bool> predicate)
	{
		return false;
	}

	private static void FillWaterWithGround(int[][] states, int xi, int yi, MapChipData data)
	{
	}
}
