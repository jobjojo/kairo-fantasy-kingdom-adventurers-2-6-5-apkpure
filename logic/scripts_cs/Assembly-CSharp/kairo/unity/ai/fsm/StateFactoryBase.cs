namespace kairo.unity.ai.fsm;

public abstract class StateFactoryBase
{
	private static StateFactoryBase instance_;

	public StateFactoryBase Instance { get; private set; }

	public abstract IState Create(int state);
}
