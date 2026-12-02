using System;

namespace Models.Models.Profile;

public class ProfileShowTypeModel
{
	public bool IsShowCategoryType { get; set; }

	public Guid? SelectedFolderId { get; set; }
}
