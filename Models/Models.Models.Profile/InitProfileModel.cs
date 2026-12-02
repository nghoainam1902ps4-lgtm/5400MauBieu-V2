using System.Collections.Generic;
using Models.Models.Info;

namespace Models.Models.Profile;

public class InitProfileModel
{
	public ProfileFolderTemplateModel Folder { get; set; }

	public List<InfoBranchModel> Branch { get; set; }

	public List<InfoGeneralModel> General { get; set; }

	public List<InfoPersonalModel> Personal { get; set; }

	public bool SaveCustomer { get; set; }

	public bool IsAutoPrint { get; set; }
}
