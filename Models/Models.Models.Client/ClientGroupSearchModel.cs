using System;

namespace Models.Models.Client;

public class ClientGroupSearchModel
{
	public string ClientIds { get; set; }

	public DateTime LastModified { get; set; }

	public int Count
	{
		get
		{
			if (string.IsNullOrWhiteSpace(ClientIds))
			{
				return 0;
			}
			return ClientIds.Split(',').Length;
		}
	}

	public string First
	{
		get
		{
			if (string.IsNullOrWhiteSpace(ClientIds))
			{
				return Guid.Empty.ToString();
			}
			return ClientIds.Split(',')[0];
		}
	}
}
