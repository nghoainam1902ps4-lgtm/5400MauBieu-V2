using System;

namespace Models.Models.Update;

public class InforModel
{
	public Guid Id { get; set; }

	public Guid RefId { get; set; }

	public string Name { get; set; }

	public string Value { get; set; }

	public string RefValue { get; set; }
}
