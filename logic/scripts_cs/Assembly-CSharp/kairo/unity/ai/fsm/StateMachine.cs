namespace kairo.unity.ai.fsm;

public class StateMachine<T>
{
	private T owner_;

	private IState currentState_;

	private StateFactoryBase factory_;

	public StateMachine(T owner)
	{
	}

	public void Update()
	{
	}

	public void ChangeState(int state)
	{
	}
}
