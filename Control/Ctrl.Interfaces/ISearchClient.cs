using System;
using System.Collections.Generic;

namespace Controls.Interfaces;

public interface ISearchClient
{
	event EventHandler SelectClient;

	event EventHandler DeleteClient;

	void Show();

	void ShowDialog();

	void Init(Guid templateId, Dictionary<Guid, string> attributes);
}
