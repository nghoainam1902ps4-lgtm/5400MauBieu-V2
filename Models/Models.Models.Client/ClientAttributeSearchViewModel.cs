using System;
using Models.Interfaces.Core;

namespace Models.Models.Client;

public class ClientAttributeSearchViewModel : IListItem
{
	public Guid Id { get; set; }

	public string Title { get; set; }

	public bool IsShow { get; set; }

	public int Position { get; set; }
}
