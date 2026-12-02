using System;
using System.Collections.Generic;

namespace Models.Models.Client;

public class ImportAssetCategory
{
	public Guid Id { get; set; }

	public string Code { get; set; }

	public string Title { get; set; }

	public List<string> Attributes { get; set; }
}
