using java.util;
using kairo.unity.ecs;
using system.friend.ui;

namespace system.friend;

public class MyFriend : FriendData
{
	internal MyFriend()
	{
	}

	public override void PlayBonus(int value)
	{
	}

	public new static MyFriend GetInstance()
	{
		return null;
	}

	public override Vector CgiGetFriendList()
	{
		return null;
	}

	public bool IsFriend(Entity e)
	{
		return false;
	}

	public bool IsFriend(int friendId)
	{
		return false;
	}

	public Friend GetFriendData(int friendid)
	{
		return null;
	}
}
