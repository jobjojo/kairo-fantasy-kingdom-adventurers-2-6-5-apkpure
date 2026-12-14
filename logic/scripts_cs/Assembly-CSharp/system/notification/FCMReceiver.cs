using System.Collections.Generic;
using Firebase.Messaging;
using UnityEngine;

namespace system.notification;

public class FCMReceiver : MonoBehaviour
{
	private bool initialized_;

	public bool LogEnabled { get; set; }

	private void Start()
	{
	}

	private void OnApplicationQuit()
	{
	}

	protected void Init()
	{
	}

	protected void Quit()
	{
	}

	public void OnTokenReceived(object sender, TokenReceivedEventArgs token)
	{
	}

	public void OnMessageReceived(object sender, MessageReceivedEventArgs receivedEventArgs)
	{
	}

	private string GetString(IDictionary<string, string> data, string key)
	{
		return null;
	}

	protected void Print(string s)
	{
	}
}
