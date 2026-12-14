using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using java.io;
using kairo.unity.ui;

namespace kairo.unity.ecs;

public class SystemManager
{
	public delegate void SystemEventHandler(BaseSystem system);

	[CompilerGenerated]
	private SystemEventHandler m_OnSystemEnabled;

	[CompilerGenerated]
	private SystemEventHandler m_OnSystemDisabled;

	private readonly World world_;

	private readonly List<BaseSystem> systems_;

	private readonly List<IInitSystem> initSystems_;

	private readonly List<IUpdateSystem> updateSystems_;

	private readonly List<ILateUpdateSystem> lateUpdateSystems_;

	private readonly List<IDrawSystem> drawSystems_;

	private readonly List<IDynamicDrawSystem> dynamicDrawSystems_;

	private readonly List<IPausable> pausableSystems_;

	private readonly Dictionary<Type, BaseSystem> systemDictionary_;

	private List<string> systemNames_;

	public List<string> processTimeStrs_;

	private Stopwatch stopwatch_;

	public int Count => 0;

	public bool isPause { get; private set; }

	public event SystemEventHandler OnSystemEnabled
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event SystemEventHandler OnSystemDisabled
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public SystemManager(World world)
	{
	}

	public void Add(BaseSystem system)
	{
	}

	public void AddSystems(params BaseSystem[] systems)
	{
	}

	public void RemoveAllSystems()
	{
	}

	public void Init(World world)
	{
	}

	public void Update(int frameCount)
	{
	}

	public void LateUpdate()
	{
	}

	public void Draw(Graphics g)
	{
	}

	public void DynamicDraw(Graphics g)
	{
	}

	private void Draw<T>(Graphics g, List<T> systems, Action<T> Draw) where T : IDrawable
	{
	}

	public BaseSystem GetSystem(int index)
	{
		return null;
	}

	public void EnableSystem<T>() where T : BaseSystem
	{
	}

	public void EnableSystem(params Type[] systemType)
	{
	}

	public void DisableSystem<T>() where T : BaseSystem
	{
	}

	public void DisableSystem(params Type[] systemType)
	{
	}

	public T GetSystem<T>() where T : BaseSystem
	{
		return null;
	}

	public BaseSystem GetSystem(Type systemType)
	{
		return null;
	}

	public void PauseSystems(bool pauseStatus)
	{
	}

	private int IndexOf(ISystem system)
	{
		return 0;
	}

	private string GetSystemName(ISystem system)
	{
		return null;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
