using System;

namespace Models.Interfaces.Server;

public interface IEntity
{
	Guid Id { get; set; }

	DateTime CreatedTime { get; set; }

	DateTime? UpdatedTime { get; set; }

	Guid CreatedBy { get; set; }
}
