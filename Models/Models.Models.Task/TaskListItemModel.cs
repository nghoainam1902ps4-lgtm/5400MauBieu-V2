using System;

namespace Models.Models.Task;

public class TaskListItemModel
{
	public Guid Id { get; set; }

	public string Title { get; set; }

	public DateTime CreatedTime { get; set; }
}
