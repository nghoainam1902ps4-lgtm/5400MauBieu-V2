using System;
using System.Net;
using System.Net.Sockets;
using Models.Extensions;

namespace Models.Helpers;

public static class ServerInfoHelper
{
	public static string FromIP { get; set; }

	public static string GetChatIPAddress()
	{
		if (FromIP.IsNotNullAndWhiteSpace())
		{
			return "http://" + FromIP.ToString() + ":9999";
		}
		IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
		foreach (IPAddress iPAddress in addressList)
		{
			if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
			{
				return "http://" + iPAddress.ToString() + ":9999";
			}
		}
		throw new Exception("Local IP Address Not Found!");
	}

	public static string GetCurrentIPAddress()
	{
		IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
		foreach (IPAddress iPAddress in addressList)
		{
			if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
			{
				return iPAddress.ToString();
			}
		}
		throw new Exception("Local IP Address Not Found!");
	}
}
