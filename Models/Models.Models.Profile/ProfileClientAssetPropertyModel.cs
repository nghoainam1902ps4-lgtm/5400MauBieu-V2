using System;
using Models.Attributes;

namespace Models.Models.Profile;

public class ProfileClientAssetPropertyModel
{
	public Guid ClientAssetAttributeId { get; set; }

	public string Key { get; set; }

	[MaxLength(5000)]
	[Display("Dữ liệu")]
	public string Value { get; set; }

	public ProfileClientAssetPropertyModel Clone()
	{
		return (ProfileClientAssetPropertyModel)MemberwiseClone();
	}
}
