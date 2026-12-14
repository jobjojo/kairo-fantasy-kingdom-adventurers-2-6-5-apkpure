using System;
using System.Collections.Generic;

namespace ext.lua;

public class ScriptManager
{
	private static readonly string SCRIPTS_PATH;

	private Dictionary<string, LuaScript> scriptTable_;

	public static ScriptManager Instance { get; private set; }

	static ScriptManager()
	{
	}

	private ScriptManager()
	{
	}

	public ScriptManager RegisterType<T>()
	{
		return null;
	}

	public ScriptManager RegisterType(Type type)
	{
		return null;
	}

	public ScriptManager RegisterExtensionType<T>()
	{
		return null;
	}

	public ScriptManager RegisterExtensionType(Type type)
	{
		return null;
	}

	public LuaScript CreateScript(string fileName)
	{
		return null;
	}

	private void ReloadScript(string path)
	{
	}
}
