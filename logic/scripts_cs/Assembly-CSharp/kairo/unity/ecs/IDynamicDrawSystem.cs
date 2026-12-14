using kairo.unity.ui;

namespace kairo.unity.ecs;

public interface IDynamicDrawSystem : IDrawable
{
	bool NeedsDrawDynamic();

	void DrawDynamic(Graphics g);
}
