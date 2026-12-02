using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Client_Money")]
public class ClientMoneyEntity : IEntity, ISite
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public string ClientName { get; set; }

	public string IdentityNumber { get; set; }

	public DateTime? IdentityDate { get; set; }

	public string IdentityPlace { get; set; }

	public string Phone { get; set; }

	public string Address { get; set; }

	public string ContentText { get; set; }

	public bool IsInput { get; set; }

	public int T_500_000 { get; set; }

	public int T_200_000 { get; set; }

	public int T_100_000 { get; set; }

	public int T_50_000 { get; set; }

	public int T_20_000 { get; set; }

	public int T_10_000 { get; set; }

	public int T_5_000 { get; set; }

	public int T_2_000 { get; set; }

	public int T_1_000 { get; set; }

	public int T_500 { get; set; }

	public int T_200 { get; set; }

	public int T_100 { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }
}
