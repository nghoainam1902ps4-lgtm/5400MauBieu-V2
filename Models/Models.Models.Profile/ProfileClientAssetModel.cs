using System;
using System.Collections.Generic;
using System.Linq;

namespace Models.Models.Profile;

public class ProfileClientAssetModel
{
	public Guid AssetId { get; set; }

	public Guid CategoryId { get; set; }

	public bool IsSelected { get; set; }

	public string Title { get; set; }

	public int Position { get; set; }

	public List<ProfileClientAssetPropertyModel> Properties { get; set; }

	public ProfileClientAssetModel Clone()
	{
		ProfileClientAssetModel obj = (ProfileClientAssetModel)MemberwiseClone();
		obj.Properties = Properties?.Select((ProfileClientAssetPropertyModel p) => p.Clone()).ToList();
		return obj;
	}

	public ProfileClientAssetModel()
	{
		Properties = new List<ProfileClientAssetPropertyModel>();
	}

	public ProfileClientAssetModel(Guid categoryId)
	{
		CategoryId = categoryId;
		Properties = new List<ProfileClientAssetPropertyModel>();
	}

	public ProfileClientAssetModel(Guid categoryId, bool isSelected)
	{
		CategoryId = categoryId;
		IsSelected = isSelected;
		Properties = new List<ProfileClientAssetPropertyModel>();
	}
}
