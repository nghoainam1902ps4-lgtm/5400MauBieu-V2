using System.Collections.Generic;

namespace Models.Models.Profile;

public class ProfileFolderTemplateModel
{
	public string Title { get; set; }

	public string FullTitle { get; set; }

	public bool IsShowAsset { get; set; }

	public List<ProfileTemplateButtonModel> TemplateButtons { get; set; }

	public bool IsShowProjectButton { get; set; }

	public bool IsHideBranchAttributes { get; set; }

	public bool IsHideFolderAttributes { get; set; }

	public bool IsHidePersonalAttributes { get; set; }

	public List<ProfileTemplateTableModel> Tables { get; set; }

	public List<ProfileTemplatePropertyModel> Properties { get; set; }

	public List<ProfilePersonalPropertyModel> PersonalProperties { get; set; }
}
