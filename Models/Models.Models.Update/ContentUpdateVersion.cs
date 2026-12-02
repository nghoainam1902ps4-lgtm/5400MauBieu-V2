using System.Collections.Generic;

namespace Models.Models.Update;

public class ContentUpdateVersion
{
	public CreateUpdateModel Content { get; set; }

	public List<string> UpdateInfo { get; set; }
}
