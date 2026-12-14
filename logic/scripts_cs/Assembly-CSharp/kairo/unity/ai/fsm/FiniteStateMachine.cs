using System.Collections.Generic;

namespace kairo.unity.ai.fsm;

public class FiniteStateMachine
{
	private List<IState> stack_;

	public FiniteStateMachine(IState firstState = null)
	{
	}

	public void Update()
	{
	}

	public void ChangeState(IState state)
	{
	}

	public void Push(IState state)
	{
	}

	public IState Pop()
	{
		return null;
	}

	public IState Peek()
	{
		return null;
	}

	public bool IsEmpty()
	{
		return false;
	}
}
