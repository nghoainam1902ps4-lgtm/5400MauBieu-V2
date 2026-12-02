using System;
using System.Collections.Generic;

namespace Models.Models.Template;

public class FontAndColorUpdateModel
{
	public List<Guid> Ids { get; set; }

	public string BackColor { get; set; }

	public string ForeColor { get; set; }
}
