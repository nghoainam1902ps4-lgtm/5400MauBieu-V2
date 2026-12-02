using System;
using Controls.Services;
using Models.Interfaces.Main;
using Models.ResourceFiles.Main;

namespace BUS.Homes;

public class ConnectBusiness
{
	public bool TestConnect(string serverHost, out string message)
	{
		WcfService<IConnectService> wcfService = new WcfService<IConnectService>(serverHost);
		try
		{
			if (wcfService.Channel.TestConnect())
			{
				message = MainRes.ConnectSuccess;
				return true;
			}
			message = MainRes.CantConnect;
			return false;
		}
		catch (Exception ex)
		{
			message = ex.Message;
			return false;
		}
	}
}
