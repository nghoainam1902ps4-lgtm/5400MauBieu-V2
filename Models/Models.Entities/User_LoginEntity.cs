using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Users_Login")]
public class User_LoginEntity : IEntity, ISite
{
	// Thiếu [ExplicitKey]: Dapper.Contrib coi Id là khoá tự tăng, bỏ khỏi INSERT -> NOT NULL constraint failed khi đăng nhập.
	[ExplicitKey]
	public Guid Id { get; set; }

	public Guid UserId { get; set; }

	public int SiteId { get; set; }

	public string Token { get; set; }

	public Guid CreatedBy { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }
}
