using System;

namespace Models.Interfaces.Client;

public interface IImportAttributeModel
{
	bool IsSelected { get; set; }

	bool IsNotImport { get; set; }

	Guid Id { get; set; }

	string Title { get; set; }

	int DataType { get; set; }
}
