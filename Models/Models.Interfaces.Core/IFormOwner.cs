namespace Models.Interfaces.Core;

public interface IFormOwner
{
	void ShowError(string mess, string title = "");

	void ShowMessage(string message);
}
