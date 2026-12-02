using System;
using System.Collections.Generic;

namespace Models.Models.Profile;

public class ProfileTemplateTableModel
{
	public string Code { get; set; }

	public string Title { get; set; }

	public Guid CategoryId { get; set; }

	public List<ProfileTemplateTableRowModel> Properties { get; set; }

	public List<ProfileTemplateAssetTotalModel> AssetTotals { get; set; }

	public ProfileTemplateTableModel()
	{
		AssetTotals = new List<ProfileTemplateAssetTotalModel>();
	}
}
