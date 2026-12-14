using System.Collections.Generic;
using kairo.unity.ui;
using main;
using model.conquest;

namespace model.battle;

public class EffectManager
{
	private AppData apdat_;

	private List<GameObject> effects_;

	public void Add(GameObject go)
	{
	}

	public void Update()
	{
	}

	public void Draw(Graphics g, int x, int y)
	{
	}

	private void Draw(Graphics g, int x, int y, GameObject go)
	{
	}

	public static void Draw(Graphics g, int x, int y, EffectComponent.EffectType type, int sebId, int frame, int imgId = -1, int layer = 0, int scale = 100, int value = 0)
	{
	}
}
