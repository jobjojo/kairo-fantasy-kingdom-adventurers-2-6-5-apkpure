using System;
using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.ai;
using kairo.unity.ai.behaviortree;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

public class AIComponent : IComponent
{
	public int state;

	public int priorityState;

	public int nextState;

	public int phase;

	public int phaseBackup;

	public Entity subject;

	public Entity subject2;

	public Entity subject3;

	public Entity subject4;

	public int work1;

	public int work2;

	public int work3;

	public int loopCounter;

	public BlackboardInt bi;

	public BlackboardLong bl;

	public Queue<Vector2D<int>> path;

	[NonSerialized]
	public List<int[]> scripts;

	[NonSerialized]
	public Blackboard blackboard;

	public void RemoveFirstCommand()
	{
	}

	public void RemoveAllCommands()
	{
	}

	public void RemoveAllCommands(int scr)
	{
	}

	public int RemoveAllCommands(Predicate<int[]> match)
	{
		return 0;
	}

	public void RemoveCommand(int scr)
	{
	}

	public void RemoveCommandAt(int index)
	{
	}

	public void AddCommand(int[] command, bool first = false)
	{
	}

	public void AddCommandFirst(int[] command)
	{
	}

	public void AddCommandLast(int[] command)
	{
	}

	public void AddCommandMove(int x, int y, int rapid = 0, bool first = false)
	{
	}

	public void AddCommandMoveRoute(Vector2D<int> location, int stepX, int stepZ, int rapid = 0, bool first = false, bool abort = false)
	{
	}

	public void AddCommandMoveRoute(Location location, int stepX, int stepZ, int rapid = 0, bool first = false, bool abort = false)
	{
	}

	public void AddCommandMoveRoute(PositionComponent pos, int rapid = 0, bool first = false, bool abort = false)
	{
	}

	public void AddCommandMoveRoute(float x, float y, int rapid = 0, bool first = false, bool abort = false)
	{
	}

	public void AddCommandMoveRoute(Vector3 pos, int rapid = 0, bool first = false, bool abort = false)
	{
	}

	public void AddCommandMoveRoute(int x, int y, int rapid = 0, bool first = false, bool abort = false)
	{
	}

	public void AddCommandMoveAttackRoute(int x, int y, int rapid = 0, bool first = false, bool abort = false)
	{
	}

	public void AddCommandRemove(bool first = false)
	{
	}

	public void AddCommandWait(int wait, bool stopAnimation = false, bool first = false)
	{
	}

	public void AddCommandFukidashi(BalloonFlags flag)
	{
	}

	public void AddCommandQueue(int targetModelId, int xi, int yi, int time)
	{
	}

	public void AddCommandState(int state, int phase = 0, bool first = false)
	{
	}

	public void AddCommandPhase(int phase, bool first = false)
	{
	}

	public void AddCommandFlagOn(int bits)
	{
	}

	public void AddCommandFlagOff(int bits)
	{
	}

	public void AddCommandReturn(int reason)
	{
	}

	public void AddCommandAction()
	{
	}

	public void AddCommandReturnQueue()
	{
	}

	public void AddCommandSleep()
	{
	}

	public void AddCommendWakeUp()
	{
	}

	public void AddCommandGather(bool leveling = true)
	{
	}

	public void AddCommandChangeAnime(int anime)
	{
	}

	public void AddCommandPickUp(int subjectId)
	{
	}

	public void AddCommandDropOff(int subjectId, bool first = false)
	{
	}

	public void AddCommandLift(bool first = false)
	{
	}

	public void AddCommandRotate(int dir, bool first = false)
	{
	}

	public void AddCommandClimb(float y)
	{
	}

	public void AddCommandExp(int paramId, int exp, bool first = false)
	{
	}

	public void AddCommandFadeIn(int length, bool first = false)
	{
	}

	public void AddCommandFadeOut(int length, bool first = false)
	{
	}

	public void AddCommandSkill(Entity opponent, SkillData skill, bool first = false)
	{
	}

	public void AddCommandEquipExp(EquipData equipData, int exp, bool first = false)
	{
	}

	public void AddCommandFly(int x, int z, int rapid, int sx, int sy, int sz, bool first = false)
	{
	}

	public void AddCommandPlayAnime(int behavior, bool first = false)
	{
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
