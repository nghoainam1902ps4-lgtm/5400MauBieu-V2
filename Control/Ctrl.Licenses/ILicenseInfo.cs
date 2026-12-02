namespace Controls.Licenses;

public interface ILicenseInfo
{
	bool IsTrial { get; }

	int RemainDays { get; }

	int Users { get; }

	bool IsError { get; set; }

	string Messages { get; set; }
}
