using System.Collections.Generic;

namespace kairo.unity.ecs;

public class EventManager
{
	private abstract class EventHandlerData<T>
	{
		public int eventType;

		public int hashcode;

		public T handler;
	}

	private class EventHandlerData1 : EventHandlerData<EventHandler<object>>
	{
	}

	private class EventHandlerData2 : EventHandlerData<EventHandler<object, object>>
	{
	}

	private Dictionary<int, EventHandler<object>> eventHandlers_;

	private Dictionary<int, EventHandler<object, object>> eventHandlers2_;

	private IList<EventHandlerData1> eventHandlerDataList_;

	private IList<EventHandlerData2> eventHandlerDataList2_;

	public void AddEventHandler<T>(int eventType, EventHandler<T> handler)
	{
	}

	public void AddEventHandler<T1, T2>(int eventType, EventHandler<T1, T2> handler)
	{
	}

	public void RemoveAllEventHandlers()
	{
	}

	public void RemoveEventHandler<T>(int eventType, EventHandler<T> handler)
	{
	}

	public void RemoveEventHandler<T1, T2>(int eventType, EventHandler<T1, T2> handler)
	{
	}

	public void Send<T>(int eventType, T e)
	{
	}

	public void Send<T1, T2>(int eventType, T1 e1, T2 e2)
	{
	}
}
