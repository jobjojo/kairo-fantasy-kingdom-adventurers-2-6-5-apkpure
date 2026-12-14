using System;
using MoonSharp.Interpreter;

namespace ext.lua;

public class LuaScript
{
	public Script Script { get; private set; }

	public string Path { get; private set; }

	public LuaScript(Script script, string path)
	{
	}

	public LuaScript SetGlobalValue(string name, object o)
	{
		return null;
	}

	public LuaScript SetGlobalType<T>()
	{
		return null;
	}

	public LuaScript SetGlobalType(Type type)
	{
		return null;
	}

	public LuaScript Load()
	{
		return null;
	}

	public DynValue Call(string name, params object[] args)
	{
		return null;
	}
}
