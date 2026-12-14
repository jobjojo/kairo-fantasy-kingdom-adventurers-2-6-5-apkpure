using kairo.unity.ecs;

namespace ecs;

public class Worlds
{
	public static class Name
	{
		public const string Main = "Main";

		public const string Battle = "Battle";

		public const string ExpeditionBattle = "ExpeditionBattle";

		public const string Airship = "Airship";
	}

	private static Worlds instance_;

	public static Worlds Instance => null;

	public World Main { get; set; }

	public World Battle { get; set; }

	public World ExpeditionBattle { get; set; }

	public World Airship { get; set; }
}
