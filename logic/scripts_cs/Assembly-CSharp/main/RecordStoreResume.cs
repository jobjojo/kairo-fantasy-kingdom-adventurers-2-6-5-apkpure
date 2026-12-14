using System;
using java.io;
using kairo.unity.io;

namespace main;

public class RecordStoreResume : RecordStoreListener
{
	public bool OnWriteRecordError(DataOutputStream dos, Exception err)
	{
		return false;
	}
}
