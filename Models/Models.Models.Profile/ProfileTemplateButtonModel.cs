using System;

namespace Models.Models.Profile;

public class ProfileTemplateButtonModel
{
	public bool IsPdf { get; set; }

	public string Title { get; set; }

	public string FileId { get; set; }

	public string Color { get; set; }

	public Guid TemplateId { get; set; }

	public string RemoteFileName { get; set; }

	public string Note { get; set; }

	public bool IsShowBreakLine { get; set; }

	public int FromFileType { get; set; }

	public bool IsMultiPrint { get; set; }

	public string MultiPrintAssetCode { get; set; }
}
