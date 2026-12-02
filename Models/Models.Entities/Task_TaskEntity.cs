using System;
using System.ComponentModel.DataAnnotations;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Task_Tasks")]
public class Task_TaskEntity : IEntity
{
	[ExplicitKey]
	public Guid Id { get; set; }

	[StringLength(500)]
	public string Title { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }
}
