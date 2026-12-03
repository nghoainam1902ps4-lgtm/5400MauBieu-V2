using System.Drawing;
using System.Windows.Forms;
using Controls.Interfaces;
using Models.ResourceFiles.Messages;
using Sunny.UI;


namespace Controls.Forms;

public class BaseForm : FormCore, IForm
{
    public bool IsClosed { get; set; }

    public BaseForm()
    {
        base.ShowIcon = false;
        base.ShowInTaskbar = false;
        base.Owner = (Form)FormCore.MainForm;
        base.FormClosing += BaseForm_FormClosing;
        // Thu nhỏ (không có nút taskbar) thành mẩu thanh ở góc màn hình: vẽ đúng nút Khôi phục / Phóng to / Đóng
        MinimizedTitleBar.Attach(this);
        // CỐ Ý gán thẳng field, KHÔNG dùng property TitleHeight:
        // - field: title bar vẽ cao 30px nhưng Padding.Top giữ 35 (mặc định) => chừa 5px dưới title.
        // - property: Padding.Top = 30 => control đặt ở Top < 30 (SunnyUI tự đẩy xuống Padding.Top)
        //   sẽ dính sát/bị title bar che, ví dụ form "Dữ liệu khách hàng", "Xuất file dữ liệu khách hàng".
        // Layout của toàn bộ form hiện tại được thiết kế dựa trên khoảng chừa 5px này.
        // Scale theo DPI: khi form tự scale, Padding.Top được scale (35 -> 44 ở 125%) còn title bar thì không,
        // nên phải scale chiều cao title tương ứng để giữ khoảng chừa. Ở 100% vẫn là 30.
        base.titleHeight = global::Controls.Helpers.DpiHelper.Scale(30);
        //base.Font = new System.Drawing.Font("Times New Roman", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        //base.BackColor = Color.Red;

    }

    protected void ShowMessage(string message, params object[] info)
    {
        string text = string.Format(message, info);
        InvokeOnUi(() => this.ShowInfoDialog(Text, text, UIStyle.Blue));
    }

    // Các hàm xác nhận giữ kiểu trả về DialogResult (Yes/No) để không phải sửa nơi gọi.
    // Xác nhận xóa mặc định chọn nút Hủy để tránh xóa nhầm khi nhấn Enter.
    protected DialogResult ShowDeleteConfirm(string theField)
    {
        return AskYesNo(Res_Warning.DeleteTitle, string.Format(Res_Warning.DeleteMessageTheField, theField), UIStyle.Red, UIMessageDialogButtons.Cancel);
    }

    protected DialogResult ShowDeleteConfirm(int count)
    {
        return AskYesNo(Res_Warning.DeleteTitle, string.Format(Res_Warning.DeleteMessageItems, count), UIStyle.Red, UIMessageDialogButtons.Cancel);
    }

    protected DialogResult ShowConfirm(string messages)
    {
        return AskYesNo(Res_Warning.ConfirmTitle, messages, UIStyle.Orange, UIMessageDialogButtons.Ok);
    }

    // SunnyUI 3.8.2 chỉ có dialog 2 nút, nên hộp thoại Có/Không/Hủy dùng UIYesNoCancelForm (giao diện SunnyUI).
    protected DialogResult ShowConfirmOrCancel(string messages)
    {
        return InvokeOnUi(() => UIYesNoCancelForm.Show(this, Res_Warning.ConfirmTitle, messages));
    }

    private DialogResult AskYesNo(string title, string message, UIStyle style, UIMessageDialogButtons defaultButton)
    {
        bool ok = InvokeOnUi(() => this.ShowAskDialog(title, message, style, false, defaultButton));
        return ok ? DialogResult.Yes : DialogResult.No;
    }

    protected void ShowSuccess()
    {
        ShowMessage(Res_Messages.UpdateSuccess);
    }

    private void BaseForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (this is IFormTracking)
        {
            IFormTracking formTracking = (IFormTracking)this;
            IsClosed = true;
            if (formTracking.HasChange)
            {
                formTracking.BringToFront();
                switch (ShowConfirmOrCancel(Res_Warning.ConfirmExit))
                {
                    case DialogResult.Yes:
                        break;
                    case DialogResult.Cancel:
                        e.Cancel = true;
                        IsClosed = false;
                        return;
                    default:
                        return;
                }
                //if (this.ShowAskDialog(Res_Warning.ConfirmTitle, Res_Warning.ConfirmExit, UIStyle.Orange, false))
                //{

                // }
                // else
                //{
                // e.Cancel = true;
                // IsClosed = false;
                // goto Exit_001;
                //return;
                //}


                formTracking.SaveData();
                e.Cancel = !formTracking.IsClose;
            }
        }
        //Exit_001:
        IsClosed = true;
    }

    void IForm.Show()
    {
        Show();
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();
        // 
        // BaseForm
        // 
        this.BackColor = System.Drawing.SystemColors.ActiveCaption;
        this.ClientSize = new System.Drawing.Size(284, 261);
        this.Name = "BaseForm";
        this.ResumeLayout(false);

    }
}