using System.Windows.Forms;
using Sunny.UI;

namespace Controls.Interfaces;

public interface IMainForm
{
	void ReloadMenu();

	void ReloadAppName();

	void UpdateDays(int days);

	void Close();

    void ShowWithTab(Form form);
    //void ShowWithTab(UIForm2 form);
    void ShowWithoutTab(Form form);
    //void ShowWithoutTab(UIForm2 form);
    void CloseSelectedTab();
}
