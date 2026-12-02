using System;
using System.Collections.Generic;

namespace Models.Models.Profile;

public class ProfileClientInfoModel
{
	public Guid FolderId { get; set; }

	public Guid? ClientId { get; set; }

	public Guid CreatedBy { get; set; }

	public string Title { get; set; }

	public List<ProfileClientPropertyModel> Properties { get; set; }

	public List<ProfileClientAssetCategoryModel> AssetCategories { get; set; }

	public List<TypeProfileCheckModel> Validate { get; set; }

	public ProfileClientInfoModel()
	{
		Properties = new List<ProfileClientPropertyModel>();
		AssetCategories = new List<ProfileClientAssetCategoryModel>();
	}

	public ProfileClientInfoModel(Guid folderId)
	{
		FolderId = folderId;
		Properties = new List<ProfileClientPropertyModel>();
		AssetCategories = new List<ProfileClientAssetCategoryModel>();
	}
}
