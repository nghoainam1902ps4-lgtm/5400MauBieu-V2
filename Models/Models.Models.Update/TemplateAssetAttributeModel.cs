using System;

namespace Models.Models.Update;

public class TemplateAssetAttributeModel
{
	public string Title { get; set; }

	public Guid CategoryId { get; set; }

	public string CategoryTitle { get; set; }

	public string CategoryCode { get; set; }

	public int CategoryPosition { get; set; }

	public int DataType { get; set; }

	public string Color { get; set; }

	public string Formular { get; set; }

	public bool ShowTotal { get; set; }

	public string TotalExt { get; set; }

	public bool IsShow { get; set; }

	public int Position { get; set; }

	public string FontColor { get; set; }
}
