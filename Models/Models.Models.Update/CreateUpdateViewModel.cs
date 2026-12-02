using System.ComponentModel;

namespace Models.Models.Update;

public class CreateUpdateViewModel : INotifyPropertyChanged
{
	public bool Folder { get; set; }

	public bool General { get; set; }

	public bool Branch { get; set; }

	public bool Personal { get; set; }

	public string UpdateContent { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public void NotifyPropertyChanged(string propName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}
}
