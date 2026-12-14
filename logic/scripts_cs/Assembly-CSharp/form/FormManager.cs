using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using kairo.unity.form;
using kairo.unity.ui;

namespace form;

public class FormManager : FormManagerBase
{
	[CompilerGenerated]
	private sealed class _003CEnumerateForms_003Ed__20 : IEnumerable<FormBase>, IEnumerable, IEnumerator<FormBase>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private FormBase _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public FormManager _003C_003E4__this;

		private IEnumerator _003C_003E7__wrap1;

		FormBase IEnumerator<FormBase>.Current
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
		public _003CEnumerateForms_003Ed__20(int _003C_003E1__state)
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

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<FormBase> IEnumerable<FormBase>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private static FormManager instance_;

	private long startTime_;

	private int lastTopFormId_;

	private Stack<FormBase> tmpStack_;

	public new static FormManager GetInstance()
	{
		return null;
	}

	internal FormManager()
	{
	}

	public override void Resume()
	{
	}

	protected override void PreUpdate()
	{
	}

	protected override void Updated()
	{
	}

	protected override void PreDraw()
	{
	}

	protected override void Drawn()
	{
	}

	public bool RemoveForm(FormBase form)
	{
		return false;
	}

	public void DrawBackForm(Graphics g)
	{
	}

	public SubForm GetSubForm(int type)
	{
		return null;
	}

	public bool IsDrawAll()
	{
		return false;
	}

	public void PushTmpStack(FormBase form)
	{
	}

	public FormBase PopTmpStack()
	{
		return null;
	}

	public void ClearTmpStack()
	{
	}

	public bool ExistsFormInFront(FormBase form, Func<FormBase, bool> predicate)
	{
		return false;
	}

	public bool ExistsFormInBack(FormBase form, Func<FormBase, bool> predicate)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CEnumerateForms_003Ed__20))]
	public IEnumerable<FormBase> EnumerateForms()
	{
		return null;
	}
}
