using System.Windows.Forms;

namespace Models.Models.Update;

public class UpdateCreateViewModel
{
	private CreateUpdateModel _model { get; set; }

	public string UpdateFolderPath
	{
		get
		{
			return _model.UpdateFolderPath;
		}
		set
		{
			_model.UpdateFolderPath = value;
		}
	}

	public string UpdateReport
	{
		get
		{
			return _model.UpdateReport;
		}
		set
		{
			_model.UpdateReport = value;
		}
	}

	public bool ImExport
	{
		get
		{
			return _model.ImExport;
		}
		set
		{
			_model.ImExport = value;
		}
	}

	public bool Clipboard
	{
		get
		{
			return _model.Clipboard;
		}
		set
		{
			_model.Clipboard = value;
		}
	}

	public bool QRCode
	{
		get
		{
			return _model.QRCode;
		}
		set
		{
			_model.QRCode = value;
		}
	}

	public bool PhuongAn
	{
		get
		{
			return _model.PhuongAn;
		}
		set
		{
			_model.PhuongAn = value;
		}
	}

	public bool FolderAndDoc
	{
		get
		{
			return _model.FolderAndDoc;
		}
		set
		{
			_model.FolderAndDoc = value;
		}
	}

	public bool General
	{
		get
		{
			return _model.General;
		}
		set
		{
			_model.General = value;
		}
	}

	public bool Branch
	{
		get
		{
			return _model.Branch;
		}
		set
		{
			_model.Branch = value;
		}
	}

	public bool Personal
	{
		get
		{
			return _model.Personal;
		}
		set
		{
			_model.Personal = value;
		}
	}

	public string UpdateContent
	{
		get
		{
			return _model.UpdateContent;
		}
		set
		{
			_model.UpdateContent = value;
		}
	}

	public UpdateCreateViewModel()
	{
		_model = new CreateUpdateModel
		{
			UpdateVersion = Application.ProductVersion,
			FolderAndDoc = true,
			General = true,
			Branch = true,
			Personal = true,
			ImExport = true,
			Clipboard = true,
			QRCode = true,
			PhuongAn = true
		};
	}

	public CreateUpdateModel GetViewModel()
	{
		return _model;
	}
}
