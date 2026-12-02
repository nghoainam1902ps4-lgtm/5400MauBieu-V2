using System.Collections.Generic;

namespace Models.Models.Update;

public class UpdatePackageModel
{
	public int Number { get; set; }

	public string Version { get; set; }

	public bool HasError { get; set; }

	public string Message { get; set; }

	public List<UpdateFileItemModel> Files { get; set; }
}
