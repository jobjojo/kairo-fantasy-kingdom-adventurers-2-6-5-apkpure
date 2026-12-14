using System.Collections.Generic;
using java.io;
using kairo.unity.ecs;
using kairo.unity.util;
using main;
using parameter;

namespace game.friend;

public class GameFriend : ISerializable
{
	private const int DATA_VERSION = 100;

	private static AppData apdat_;

	public int friendId_;

	private string name_;

	public int rank_;

	public int jobId_;

	public int gender_;

	public int weaponId_;

	public int shieldId_;

	public int headId_;

	public int bodyId_;

	public int accessoryId_;

	public ParamSet paramSet_;

	public int skillMaxSlotNum_;

	public List<int> skillDataIds_;

	public List<int> skillInvocationLevels_;

	public int[] equipLevels_;

	public long timestamp_;

	private Entity friendCharaEntity_;

	public string GetName()
	{
		return null;
	}

	public void SetName(string name)
	{
	}

	public Entity GetFriendCharaEntity()
	{
		return null;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void DownloadDeserialize(byte[] datas)
	{
	}

	public Entity CreateHuman(float x = 0f, float y = 0f, float z = 0f, bool isDraft = true, int lifetime = -1)
	{
		return null;
	}

	public static byte[] UploadSerialize(Entity humanEntity)
	{
		return null;
	}
}
