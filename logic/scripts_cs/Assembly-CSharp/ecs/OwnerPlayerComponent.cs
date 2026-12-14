using System;
using java.io;
using kairo.unity.ecs;
using kairo.unity.util;

namespace ecs;

public class OwnerPlayerComponent : IComponent
{
	[NonSerialized]
	public SecureString friendId;

	[NonSerialized]
	public SecureString name;

	[NonSerialized]
	public SecureInt stayLife;

	[NonSerialized]
	public SecureInt[] equipLevels;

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
