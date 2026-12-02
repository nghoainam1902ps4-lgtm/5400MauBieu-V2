using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Models.Interfaces.Core;

namespace Models.Components;

public class Loading : ILoading, IDisposable
{
	private Form _form;

	private ProgressBar _bar;

	private BackgroundWorker _backgroundWorker;

	private Control _effectControl;

	public bool CancellationPending => _backgroundWorker.CancellationPending;

	public event DoWorkEventHandler DoWork;

	public event ProgressChangedEventHandler ProgressChanged;

	public event RunWorkerCompletedEventHandler RunWorkerCompleted;

	public Loading()
	{
		_backgroundWorker = new BackgroundWorker
		{
			WorkerReportsProgress = true,
			WorkerSupportsCancellation = true
		};
		_backgroundWorker.DoWork += _backgroundWorker_DoWork;
		_backgroundWorker.ProgressChanged += _backgroundWorker_ProgressChanged;
		_backgroundWorker.RunWorkerCompleted += _backgroundWorker_RunWorkerCompleted;
	}

	public ILoading Init(IFormOwner form)
	{
		if (form is Form)
		{
			_form = (Form)form;
			_bar = new ProgressBar
			{
				Visible = false,
				Dock = DockStyle.Top,
				Size = new Size(200, 5),
				Margin = new Padding(20),
				MarqueeAnimationSpeed = 10,
				Style = ProgressBarStyle.Marquee
			};
			_form.Controls.Add(_bar);
			_form.Disposed += _form_Disposed;
		}
		return this;
	}

	public ILoading Init(IFormOwner owner, Control effectControl)
	{
		_effectControl = effectControl;
		return Init(owner);
	}

	public void RunWorkerAsync()
	{
		if (_bar != null)
		{
			_bar.Visible = true;
		}
		if (_effectControl != null)
		{
			_effectControl.Enabled = false;
		}
		_backgroundWorker.RunWorkerAsync();
	}

	public void CancelAsync()
	{
		_backgroundWorker.CancelAsync();
	}

	public void RunWorkerAsync(object argument)
	{
		if (_bar != null)
		{
			_bar.Visible = true;
		}
		if (_effectControl != null)
		{
			_effectControl.Enabled = false;
		}
		_backgroundWorker.RunWorkerAsync(argument);
	}

	public void ReportProgress(int percentProgress)
	{
		_backgroundWorker.ReportProgress(percentProgress);
	}

	public void ReportProgress(int percentProgress, object userState)
	{
		_backgroundWorker.ReportProgress(percentProgress, userState);
	}

	public void Dispose()
	{
		if (_backgroundWorker != null)
		{
			_backgroundWorker.Dispose();
		}
		if (_bar != null)
		{
			_bar.Dispose();
		}
	}

	private void _backgroundWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		if (_bar != null)
		{
			_bar.Visible = false;
		}
		if (_effectControl != null && !_effectControl.IsDisposed)
		{
			_effectControl.Enabled = true;
			_effectControl.Focus();
		}
		if (e.Error != null)
		{
			ApcLog.Logger?.Error(e.Error);
		}
		try
		{
			this.RunWorkerCompleted?.Invoke(sender, e);
		}
		catch (Exception ex2) when (_form != null && (_form.IsDisposed || _form.Disposing) && (ex2 is ObjectDisposedException || ex2 is NullReferenceException || ex2 is InvalidOperationException))
		{
			// Form đã đóng trong lúc tác vụ nền chạy, callback chạm vào control đã huỷ
			// (NullReference/ObjectDisposed trong Log.txt). Vẫn chạy callback (có thể có việc không
			// thuộc giao diện), chỉ nuốt lỗi giao diện và ghi log.
			ApcLog.Logger?.Debug("Bỏ qua lỗi callback sau khi form đã đóng: " + ex2.Message);
		}
		catch (System.Reflection.TargetInvocationException ex) when (e.Error != null && ex.InnerException == e.Error)
		{
			// Handler đọc e.Result khi DoWork đã lỗi: trước đây ngoại lệ thoát ra message loop làm sập ứng dụng.
			string text = "Đã xảy ra lỗi khi xử lý dữ liệu:\r\n" + e.Error.Message;
			if (_form != null && !_form.IsDisposed)
			{
				MessageBox.Show(_form, text, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			else
			{
				MessageBox.Show(text, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}

	private void _backgroundWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
	{
		this.ProgressChanged?.Invoke(sender, e);
	}

	private void _backgroundWorker_DoWork(object sender, DoWorkEventArgs e)
	{
		this.DoWork?.Invoke(sender, e);
	}

	private void _form_Disposed(object sender, EventArgs e)
	{
		Dispose();
	}
}
