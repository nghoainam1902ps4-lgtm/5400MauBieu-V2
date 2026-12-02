using Models.Attributes;

namespace Models.Models.Task;

public class TaskAddModel
{
	[MustNotEmpty]
	[MinLength(5)]
	[Display("Tên task")]
	public string Title { get; set; }
}
