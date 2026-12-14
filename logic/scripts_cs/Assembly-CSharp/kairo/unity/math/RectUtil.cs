using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ext.util;

namespace kairo.unity.math;

public static class RectUtil
{
	[CompilerGenerated]
	private sealed class _003CEnumerateLocationsInRangeRect_003Ed__5 : IEnumerable<Location>, IEnumerable, IEnumerator<Location>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Location _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private int cxi;

		public int _003C_003E3__cxi;

		private int cyi;

		public int _003C_003E3__cyi;

		private int cw;

		public int _003C_003E3__cw;

		private int ch;

		public int _003C_003E3__ch;

		private int radius;

		public int _003C_003E3__radius;

		private bool excludeCenter;

		public bool _003C_003E3__excludeCenter;

		private Rect _003Crect_003E5__2;

		private int _003Cdy_003E5__3;

		private int _003Cdx_003E5__4;

		Location IEnumerator<Location>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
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
		public _003CEnumerateLocationsInRangeRect_003Ed__5(int _003C_003E1__state)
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
		IEnumerator<Location> IEnumerable<Location>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public static Rect ClampMax(Rect r1, Rect r2)
	{
		return null;
	}

	public static Rect ClampMax(int x1, int y1, int w1, int h1, int x2, int y2, int w2, int h2)
	{
		return null;
	}

	public static int RandomX(Rect r)
	{
		return 0;
	}

	public static int RandomY(Rect r)
	{
		return 0;
	}

	public static Rect GetRangeRect(int cxi, int cyi, int cw, int ch, int radius)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CEnumerateLocationsInRangeRect_003Ed__5))]
	public static IEnumerable<Location> EnumerateLocationsInRangeRect(int cxi, int cyi, int cw, int ch, int radius, bool excludeCenter = false)
	{
		return null;
	}
}
