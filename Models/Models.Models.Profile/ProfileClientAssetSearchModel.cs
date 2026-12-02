using System;
using System.ComponentModel;

namespace Models.Models.Profile;

public class ProfileClientAssetSearchModel
{
	[DisplayName("Chọn")]
	public bool Checked { get; set; }

	[Browsable(false)]
	public Guid ClientId { get; set; }

	[Browsable(false)]
	public Guid AssetId { get; set; }

	public string Column0 { get; set; }

	public string Column1 { get; set; }

	public string Column2 { get; set; }

	public string Column3 { get; set; }

	public string Column4 { get; set; }

	public string Column5 { get; set; }

	[Browsable(false)]
	public int Position { get; set; }

	[Browsable(false)]
	public string AssetTitle { get; set; }

	[Browsable(false)]
	public string AssetCategoryTitle { get; set; }

	[DisplayName("Tên danh sách")]
	public string AssetTitleString
	{
		get
		{
			if (string.IsNullOrWhiteSpace(AssetTitle))
			{
				return AssetCategoryTitle + " " + (Position + 1);
			}
			return AssetTitle;
		}
		set
		{
		}
	}
}
