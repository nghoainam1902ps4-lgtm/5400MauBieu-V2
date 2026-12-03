using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Main;
using Models.Interfaces.Menu;
using Models.Interfaces.Update;
using Models.Models.Core;
using Models.Models.Menu;
using Models.Models.Update;
using Models.ResourceFiles.Main;
using Models.ResourceFiles.Messages;

namespace GD.Homes;

public class GD_Homes_KhoiDong : BaseForm, IFormOwner
{
	private IMainService _mainService;

	private IMenuService _menuService;

	private IUpdateBusiness _updateBusniess;

	private IMainStartupBusiness _startupBusiness;

	private IContainer components;

	private LabelMB _lb_status;

	private LabelMB _lb_version;

	public Action Ready { get; set; }

	public Action CheckAgreement { get; set; }

	public Action<int> RemainDays { get; set; }

	public Action<ResponseModel<AppInitInfoModel>> LoadInit { get; set; }

	public Action FormClosedAction { get; set; }

	public GD_Homes_KhoiDong(IMenuService menuService, IMainService mainService, IMainStartupBusiness startupBusiness, IUpdateBusiness updateBusniess)
	{
		InitializeComponent();
		_menuService = menuService;
		_mainService = mainService;
		_updateBusniess = updateBusniess;
		_startupBusiness = startupBusiness;
	}

	private void F_Main_Load_Load(object sender, EventArgs e)
	{
		_lb_version.Text = string.Format(MainRes.MauBieuVersion, FormCore.AppSetting.AppVersion);
		ProcessUpdate();
	}

	private void ProcessUpdate()
	{
		_updateBusniess.ProcessUpdate(this, FormCore.User, delegate(string message)
		{
			_lb_status.Text = message;
		}, delegate(ResponseModel<ProcessUpdateModel> updateRep)
		{
			if (updateRep.Status == Status.Success)
			{
				ProcessInit();
			}
			else
			{
				ShowMessage(updateRep.Message);
				Application.Exit();
			}
		});
	}

	private void ProcessInit()
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<AppInitInfoModel> responseModel = new ResponseModel<AppInitInfoModel>
			{
				Data = new AppInitInfoModel
				{
					AppTitle = _mainService.GetApptitle(FormCore.User),
					LinkUpdate = _mainService.GetLinkUpdate(FormCore.User),
					AutoUpdate = _mainService.GetAutoUpdate(FormCore.User),
					ProfileFontSize = _mainService.GetProfileFontSize(FormCore.User),
					IsShowTab = _mainService.GetShowType(FormCore.User),
					CheckUpdateInternal = _mainService.GetCheckUpdateInternal(FormCore.User),
					IsAutoPrint = _mainService.GetProfileIsAutoPrint(FormCore.User),
					PrinterConfig = _mainService.GetPrinterListConfig(FormCore.User)
				}
			};
			List<MenuModel> menus = _menuService.GetMenus(FormCore.User);
			if (menus != null)
			{
				responseModel.Data.Menus = menus;
				responseModel.Status = Status.Success;
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = Res_Messages.NotFound;
			}
			bool flag = true;
			while (true)
			{
				ResponseModel responseModel2 = _startupBusiness.CheckTime(FormCore.User);
				if (responseModel2 == null || responseModel2.Status == Status.Success)
				{
					break;
				}
				if (!flag || ShowConfirm(responseModel2.Message) != DialogResult.Yes)
				{
					Application.Exit();
					break;
				}
				Invoke((MethodInvoker)delegate
				{
					MauBieuIoc.Kernel.Get<GD_Homes_Time_Edit>(new IParameter[0]).ShowDialog();
				});
				flag = false;
			}
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel<AppInitInfoModel> obj = eLoading.Result as ResponseModel<AppInitInfoModel>;
			LoadInit?.Invoke(obj);
			_startupBusiness.Init(this);
			CheckAgreement?.Invoke();
			_startupBusiness.Check(FormCore.User, Resources.pro_pub, delegate(ResponseModel<ApcInfoModel> rep)
			{
				FormCore.ApcInfoModel = rep.Data;
				//RemainDays?.Invoke(FormCore.ApcInfoModel.Days);
                FormCore.ApcInfoModel.Days = 99999;
                RemainDays?.Invoke(FormCore.ApcInfoModel.Days);
                Ready?.Invoke();
			});
			Close();
		};
		loading.ProgressChanged += delegate(object loadingSender, ProgressChangedEventArgs eLoading)
		{
			if (eLoading.UserState is string)
			{
				_lb_status.Text = eLoading.UserState.ToString();
			}
		};
		loading.RunWorkerAsync();
	}

	private void F_Main_Load_FormClosed(object sender, FormClosedEventArgs e)
	{
		FormClosedAction?.Invoke();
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
            this._lb_status = new Controls.Controls.LabelMB();
            this._lb_version = new Controls.Controls.LabelMB();
            this.SuspendLayout();
            // 
            // _lb_status
            // 
            this._lb_status.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lb_status.Location = new System.Drawing.Point(12, 63);
            this._lb_status.Name = "_lb_status";
            this._lb_status.Size = new System.Drawing.Size(365, 23);
            this._lb_status.TabIndex = 0;
            this._lb_status.Text = "Vui lòng chờ trong giây lát...";
            this._lb_status.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // _lb_version
            // 
            this._lb_version.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lb_version.Location = new System.Drawing.Point(12, 40);
            this._lb_version.Name = "_lb_version";
            this._lb_version.Size = new System.Drawing.Size(365, 23);
            this._lb_version.TabIndex = 0;
            this._lb_version.Text = "5491 - Mẫu biểu";
            this._lb_version.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // F_Main_Load
            // 
            // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.ClientSize = new System.Drawing.Size(389, 123);
            this.ControlBox = false;
            this.Controls.Add(this._lb_version);
            this.Controls.Add(this._lb_status);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "F_Main_Load";
            this.Text = "Đang khởi động";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 389, 123);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.F_Main_Load_FormClosed);
            this.Load += new System.EventHandler(this.F_Main_Load_Load);
            this.ResumeLayout(false);

	}
}
