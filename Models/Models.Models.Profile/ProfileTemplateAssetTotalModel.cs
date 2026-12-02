using System;

namespace Models.Models.Profile;

public class ProfileTemplateAssetTotalModel
{
	public Guid AttributeId { get; set; }

	public Guid ClientAssetAttributeId { get; set; }

	public string PropName { get; set; }

	public string TotalName { get; set; }

	public string ExtendTotalName { get; set; }

	public string TotalNameString { get; set; }
}
