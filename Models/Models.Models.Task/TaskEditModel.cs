using System;
using Models.Attributes;

namespace Models.Models.Task;

public class TaskEditModel
{
	public Guid Id { get; set; }

	[MustNotEmpty]
	[MinLength(5)]
	[Display("Tên task")]
	public string Title { get; set; }
}
