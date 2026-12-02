using System;
using Models.Attributes;

namespace Models.Models.Client;

public class ClientAtrributeEditModel
{
	public Guid Id { get; set; }

	[MinLength(5)]
	[Display("Tên Dữ liệu")]
	public string Title { get; set; }

	public int Total { get; set; }
}
