using kairo.unity.ui;

namespace kairo.unity.ecs;

public interface IDrawSystem : IDrawable
{
	bool NeedsDraw();

	void Draw(Graphics g);
}
