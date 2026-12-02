using System;

namespace Models.Models.Client;

public class EditAttributeSearchModel
{
	public Guid Id { get; set; }

	public string Title { get; set; }

	public bool IsShow { get; set; }

	public int Position { get; set; }
}
