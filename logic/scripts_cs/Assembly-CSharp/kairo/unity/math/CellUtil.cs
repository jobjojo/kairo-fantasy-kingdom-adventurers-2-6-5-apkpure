using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ecs;
using ext.util;

namespace kairo.unity.math;

public static class CellUtil
{
	[CompilerGenerated]
	private sealed class _003CEnumerateRange_003Ed__3 : IEnumerable<Vector2D<int>>, IEnumerable, IEnumerator<Vector2D<int>>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Vector2D<int> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private int width;

		public int _003C_003E3__width;

		private int height;

		public int _003C_003E3__height;

		private int dir;

		public int _003C_003E3__dir;

		private int xi;

		public int _003C_003E3__xi;

		private int yi;

		public int _003C_003E3__yi;

		private int _003Cw_003E5__2;

		private int _003Ch_003E5__3;

		private int _003Cdy_003E5__4;

		private int _003Cdx_003E5__5;

		Vector2D<int> IEnumerator<Vector2D<int>>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEnumerateRange_003Ed__3(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<Vector2D<int>> IEnumerable<Vector2D<int>>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetCorners_003Ed__5 : IEnumerable<Vector2D<int>>, IEnumerable, IEnumerator<Vector2D<int>>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Vector2D<int> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private int xi;

		public int _003C_003E3__xi;

		private int yi;

		public int _003C_003E3__yi;

		private int width;

		public int _003C_003E3__width;

		private int height;

		public int _003C_003E3__height;

		Vector2D<int> IEnumerator<Vector2D<int>>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetCorners_003Ed__5(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<Vector2D<int>> IEnumerable<Vector2D<int>>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetRect_003Ed__4 : IEnumerable<Vector2D<int>>, IEnumerable, IEnumerator<Vector2D<int>>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Vector2D<int> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private bool excludeCorner;

		public bool _003C_003E3__excludeCorner;

		private int width;

		public int _003C_003E3__width;

		private int height;

		public int _003C_003E3__height;

		private int xi;

		public int _003C_003E3__xi;

		private int yi;

		public int _003C_003E3__yi;

		private int _003Cdy_003E5__2;

		private int _003Cdx_003E5__3;

		Vector2D<int> IEnumerator<Vector2D<int>>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetRect_003Ed__4(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<Vector2D<int>> IEnumerable<Vector2D<int>>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public static List<Vector2D<int>> GetRange(Rect rect, int dir = 2)
	{
		return null;
	}

	public static IEnumerable<Vector2D<int>> EnumerateRange(Rect rect, int dir = 2)
	{
		return null;
	}

	public static List<Vector2D<int>> GetRange(int xi, int yi, int width, int height, int dir = 2)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CEnumerateRange_003Ed__3))]
	public static IEnumerable<Vector2D<int>> EnumerateRange(int xi, int yi, int width, int height, int dir = 2)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetRect_003Ed__4))]
	public static IEnumerable<Vector2D<int>> GetRect(int xi, int yi, int width, int height, bool excludeCorner = false)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetCorners_003Ed__5))]
	public static IEnumerable<Vector2D<int>> GetCorners(int xi, int yi, int width, int height)
	{
		return null;
	}

	private static int CalcCellsNum(int range)
	{
		return 0;
	}

	private static int CalcTotalCellsNum(int range)
	{
		return 0;
	}

	public static IEnumerable<Vector2D<int>[]> GetRange(int xi, int yi, int range, bool includeCenter = true)
	{
		return null;
	}

	public static bool IsInRadius(int xi1, int yi1, int xi2, int yi2, int radius)
	{
		return false;
	}

	public static int MeasureManhattanDistance(int xi1, int yi1, int xi2, int yi2)
	{
		return 0;
	}

	public static int MeasureManhattanDistance(CellComponent cell1, CellComponent cell2)
	{
		return 0;
	}
}
