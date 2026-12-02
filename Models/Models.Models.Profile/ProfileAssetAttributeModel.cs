using System;
using Models.Enums;

namespace Models.Models.Profile;

public class ProfileAssetAttributeModel
{
	public Guid Id { get; set; }

	public string Key { get; set; }

	public string Formular { get; set; }

	public DataType DataType { get; set; }

	public int? Color { get; set; }
}
