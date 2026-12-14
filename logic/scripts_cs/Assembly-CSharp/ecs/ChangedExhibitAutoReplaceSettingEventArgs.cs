using System;

namespace ecs;

public class ChangedExhibitAutoReplaceSettingEventArgs : EventArgs
{
	public readonly bool Enabled;

	public ChangedExhibitAutoReplaceSettingEventArgs(bool enabled)
	{
	}
}
