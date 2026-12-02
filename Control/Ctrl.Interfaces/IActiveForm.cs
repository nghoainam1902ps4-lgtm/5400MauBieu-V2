using System.Windows.Forms;
using Models.Interfaces.Core;

namespace Controls.Interfaces;

public interface IActiveForm
{
	DialogResult ShowDialog(IFormOwner owner);
}
