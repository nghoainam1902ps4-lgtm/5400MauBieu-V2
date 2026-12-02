using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Models.Interfaces.Core;

namespace Models.Components;

public class ProcessForm : Form, IProcessForm
{
	private bool _reportStatus;

	private BackgroundWorker _backgroundWorker;

	private IContainer components;

	private ProgressBar _progressBar;

	private Label _lb_Status;

	public event DoWorkEventHandler DoWork;

	public event ProgressChangedEventHandler ProgressChanged;

	public event RunWorkerCompletedEventHandler RunWorkerCompleted;

	public ProcessForm()
	{
		InitializeComponent();
	}

	public IProcessForm Init(IFormOwner owner, bool reportStatus = false)
	{
		base.Owner = (Form)owner;
		_reportStatus = reportStatus;
		_backgroundWorker = new BackgroundWorker
		{
			WorkerReportsProgress = true,
			WorkerSupportsCancellation = true
		};
		if (!reportStatus)
		{
			base.Height = 80;
			_lb_Status.Visible = false;
		}
		_backgroundWorker.DoWork += _backgroundWorker_DoWork;
		_backgroundWorker.RunWorkerCompleted += _backgroundWorker_RunWorkerCompleted;
		_backgroundWorker.ProgressChanged += _backgroundWorker_ProgressChanged;
		return this;
	}

	public void RunWorkerAsync()
	{
		ShowDialog();
	}

	public void ReportStatus(string message, int percentProgress = 0)
	{
		_backgroundWorker.ReportProgress(percentProgress, message);
	}

	private void ProcessForm_Load(object sender, EventArgs e)
	{
		_backgroundWorker.RunWorkerAsync();
	}

	private void _backgroundWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
	{
		if (e != null && e.UserState != null)
		{
			_lb_Status.Text = e.UserState.ToString();
		}
		this.ProgressChanged?.Invoke(sender, e);
	}

	private void _backgroundWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		Hide();
		_progressBar.Value = 100;
		this.RunWorkerCompleted?.Invoke(sender, e);
		Close();
	}

	private void _backgroundWorker_DoWork(object sender, DoWorkEventArgs e)
	{
		this.DoWork?.Invoke(sender, e);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this._progressBar = new System.Windows.Forms.ProgressBar();
		this._lb_Status = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this._progressBar.Location = new System.Drawing.Point(12, 12);
		this._progressBar.MarqueeAnimationSpeed = 15;
		this._progressBar.Name = "_progressBar";
		this._progressBar.Size = new System.Drawing.Size(421, 18);
		this._progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
		this._progressBar.TabIndex = 0;
		this._lb_Status.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lb_Status.Location = new System.Drawing.Point(12, 34);
		this._lb_Status.Name = "_lb_Status";
		this._lb_Status.Size = new System.Drawing.Size(421, 23);
		this._lb_Status.TabIndex = 1;
		this._lb_Status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(445, 60);
		base.ControlBox = false;
		base.Controls.Add(this._lb_Status);
		base.Controls.Add(this._progressBar);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Name = "ProcessForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Đang trong quá trình xử lý";
		base.Load += new System.EventHandler(ProcessForm_Load);
		base.ResumeLayout(false);
	}
}
