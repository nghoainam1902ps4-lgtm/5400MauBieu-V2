using System;
using Models.Attributes;

namespace Models.Models.Client;

public class ClientAssetAttributeEditModel
{
	public Guid Id { get; set; }

	[MustNotEmpty]
	[MinLength(3)]
	public string Title { get; set; }
}
