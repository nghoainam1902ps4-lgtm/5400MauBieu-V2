using System;

namespace Models.Models.Main;

public class LicenceInfoModel
{
	public string ClientId { get; set; }

	public string Key { get; set; }

	public string Checksum { get; set; }

	public DateTime CreatedTime { get; set; }
}
