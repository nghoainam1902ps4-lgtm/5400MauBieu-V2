using System;

namespace Models.Models.User;

public class User_GeneralInfoModel
{
	public Guid RefId { get; set; }

	public string Key { get; set; }

	public string Value { get; set; }

	public string DefaultValue { get; set; }
}
