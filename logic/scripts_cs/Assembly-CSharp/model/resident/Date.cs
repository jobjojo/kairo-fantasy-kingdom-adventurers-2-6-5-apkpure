using java.io;
using kairo.unity.util;

namespace model.resident;

public class Date : ISerializable
{
	public const int RESULT_FAILURE = 0;

	public const int RESULT_NORMAL = 1;

	public const int RESULT_SUCCESS = 2;

	public const int RESULT_MEDIUM_SUCCESS = 3;

	public const int RESULT_BIG_SUCCESS = 4;

	public CoupleId CoupleId { get; private set; }

	public int Result { get; private set; }

	public int FriendlyRisingRate { get; private set; }

	public int AdditionalFriendlyRate { get; private set; }

	public int TotalFriendlyRate => 0;

	public long FinishTimeMillis { get; set; }

	public long RemainingTimeSeconds => 0L;

	public long RemainingTimeMillis => 0L;

	public Date()
	{
	}

	public Date(CoupleId coupleId, int result, int friendlyRisingRate, int additionalFriendlyRate, long finishTimeMillis)
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
