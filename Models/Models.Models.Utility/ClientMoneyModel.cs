using System;
using System.ComponentModel;
using Models.Attributes;

namespace Models.Models.Utility;

public class ClientMoneyModel
{
	[Browsable(false)]
	public Guid Id { get; set; }

	[Display("Tên khách hàng")]
	public string ClientName { get; set; }

	[Display("CMND")]
	public string IdentityNumber { get; set; }

	[Browsable(false)]
	[Display("Ngày cấp")]
	public DateTime? IdentityDate { get; set; }

	[Browsable(false)]
	[Display("Nơi cấp")]
	public string IdentityPlace { get; set; }

	[Display("Số điện thoại")]
	public string Phone { get; set; }

	[Display("Địa chỉ")]
	public string Address { get; set; }

	[Browsable(false)]
	public string ContentText { get; set; }

	[Display("Là Thu?")]
	public bool IsInput { get; set; }

	[Browsable(false)]
	public int T_500_000 { get; set; }

	[Browsable(false)]
	public int T_200_000 { get; set; }

	[Browsable(false)]
	public int T_100_000 { get; set; }

	[Browsable(false)]
	public int T_50_000 { get; set; }

	[Browsable(false)]
	public int T_20_000 { get; set; }

	[Browsable(false)]
	public int T_10_000 { get; set; }

	[Browsable(false)]
	public int T_5_000 { get; set; }

	[Browsable(false)]
	public int T_2_000 { get; set; }

	[Browsable(false)]
	public int T_1_000 { get; set; }

	[Browsable(false)]
	public int T_500 { get; set; }

	[Browsable(false)]
	public int T_200 { get; set; }

	[Browsable(false)]
	public int T_100 { get; set; }

	[Display("Tổng tiền")]
	public string Sum => (T_500_000 * 500000 + T_200_000 * 200000 + T_100_000 * 100000 + T_50_000 * 50000 + T_20_000 * 20000 + T_10_000 * 10000 + T_5_000 * 5000 + T_2_000 * 2000 + T_1_000 * 1000 + T_500 * 500 + T_200 * 200 + T_100 * 100).ToString("N0");

	[Display("Ngày tạo")]
	public DateTime? CreatedTime { get; set; }

	[Browsable(false)]
	public DateTime? UpdatedTime { get; set; }

	[Browsable(false)]
	public Guid CreatedBy { get; set; }
}
