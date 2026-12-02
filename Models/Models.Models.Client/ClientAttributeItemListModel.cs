using System;
using Models.Attributes;

namespace Models.Models.Client;

public class ClientAttributeItemListModel
{
	public Guid Id { get; set; }

	[MustNotEmpty]
	public string Title { get; set; }

	public int Total { get; set; }

	public int DataType { get; set; }
}
