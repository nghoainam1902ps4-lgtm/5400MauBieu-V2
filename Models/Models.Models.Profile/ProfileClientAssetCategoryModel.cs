using System;
using System.Collections.Generic;
using System.Linq;

namespace Models.Models.Profile;

public class ProfileClientAssetCategoryModel
{
	public Guid CategoryId { get; set; }

	public string CategoryName { get; set; }

	public string CategoryCode { get; set; }

	public List<ProfileClientAssetModel> ClientAssets { get; set; }

	public ProfileClientAssetCategoryModel Clone()
	{
		ProfileClientAssetCategoryModel obj = (ProfileClientAssetCategoryModel)MemberwiseClone();
		obj.ClientAssets = ClientAssets?.Select((ProfileClientAssetModel x) => x.Clone()).ToList();
		return obj;
	}

	public ProfileClientAssetCategoryModel()
	{
		ClientAssets = new List<ProfileClientAssetModel>
		{
			new ProfileClientAssetModel()
		};
	}

	public ProfileClientAssetCategoryModel(Guid categoryId)
	{
		CategoryId = categoryId;
		ClientAssets = new List<ProfileClientAssetModel>
		{
			new ProfileClientAssetModel(categoryId)
		};
	}

	public ProfileClientAssetCategoryModel(Guid categoryId, bool isSelected)
	{
		CategoryId = categoryId;
		ClientAssets = new List<ProfileClientAssetModel>
		{
			new ProfileClientAssetModel(categoryId, isSelected)
		};
	}
}
