using System;
using System.ComponentModel;

namespace Models.Models.Update;

public class RecentUpdateDocumentModel : INotifyPropertyChanged
{
	private bool? _selected;

	public bool? Selected
	{
		get
		{
			return _selected;
		}
		set
		{
			_selected = value;
			NotifyPropertyChanged("Selected");
		}
	}

	public string FileId { get; set; }

	public string FileName { get; set; }

	public string Title { get; set; }

	public DateTime UpdatedDate { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public void NotifyPropertyChanged(string propName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}
}
