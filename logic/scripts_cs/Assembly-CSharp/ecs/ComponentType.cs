namespace ecs;

public class ComponentType
{
	public const int Position = 0;

	public const int Speed = 1;

	public const int Seb = 2;

	public const int Camera = 3;

	public const int Depth = 4;

	public const int Cell = 5;

	public const int Color = 6;

	public const int Image = 7;

	public const int Visible = 8;

	public const int Equip = 9;

	public const int Stock = 10;

	public const int MapChip = 11;

	public const int Animation = 12;

	public const int Map = 13;

	public const int Direction = 14;

	public const int SyncAnimation = 15;

	public const int Land = 16;

	public const int Resident = 17;

	public const int Human = 18;

	public const int ModifyAnimation = 19;

	public const int Monster = 20;

	public const int Button = 21;

	public const int MapChipRect = 22;

	public const int Town = 23;

	public const int Construction = 24;

	public const int Queue = 25;

	public const int Fukidashi = 26;

	public const int Gauge = 27;

	public const int AI = 28;

	public const int Material = 29;

	public const int Invisible = 30;

	public const int Product = 31;

	public const int Garbage = 32;

	public const int Parameter = 33;

	public const int Block = 34;

	public const int Area = 35;

	public const int Enemy = 36;

	public const int Battle = 37;

	public const int Effect = 38;

	public const int Projectile = 39;

	public const int Kingdom = 40;

	public const int Visitor = 41;

	public const int Mining = 42;

	public const int Facility = 43;

	public const int Treasure = 44;

	public const int Trigger = 45;

	public const int Attack = 46;

	public const int Gatherable = 47;

	public const int OwnerPlayer = 48;

	public const int Ally = 49;

	public const int Egg = 50;

	public const int Skill = 51;

	public const int Counts = 52;

	public static string[] Names { get; private set; }

	static ComponentType()
	{
	}
}
