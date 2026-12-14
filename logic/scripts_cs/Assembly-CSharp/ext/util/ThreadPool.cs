using System.Threading;

namespace ext.util;

public static class ThreadPool
{
	private static int threadCount_;

	static ThreadPool()
	{
	}

	public static bool QueueThread(WaitCallback callback, object state = null)
	{
		return false;
	}
}
