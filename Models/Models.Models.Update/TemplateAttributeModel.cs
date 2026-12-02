using System;

namespace Models.Models.Update;

public class TemplateAttributeModel
{
	public Guid Id { get; set; }

	public Guid FolderId { get; set; }

	public string Title { get; set; }

	public int DataType { get; set; }

	public string Formular { get; set; }

	public string Color { get; set; }

	public int Position { get; set; }

	public bool IsShow { get; set; }

	public bool IsSearch { get; set; }

	public string FontColor { get; set; }
}
