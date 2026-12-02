using System.Drawing;
using System.Windows.Forms;
using Controls.Interfaces;
using Models.ResourceFiles.Messages;


namespace Controls.Forms;

public class BaseForm1 : FormCore1, IForm
{
    public bool IsClosed { get; set; }

    public BaseForm1()
    {
        base.ShowIcon = false;
        base.ShowInTaskbar = false;
        //base.Owner = (Form)FormCore.MainForm;
        base.Owner = (Form)FormCore.GetMainForm();
        base.FormClosing += BaseForm_FormClosing;
        //base.titleHeight = 30;
        //base.Font = new System.Drawing.Font("Times New Roman", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        //base.BackColor = Color.Red;

    }

    protected void ShowMessage(string message, params object[] info)
    {
        MessageBox.Show(string.Format(message, info), Text, MessageBoxButtons.OK);
    }

    protected DialogResult ShowDeleteConfirm(string theField)
    {
        return MessageBox.Show(string.Format(Res_Warning.DeleteMessageTheField, theField), Res_Warning.DeleteTitle, MessageBoxButtons.YesNo);
    }

    protected DialogResult ShowDeleteConfirm(int count)
    {
        return MessageBox.Show(string.Format(Res_Warning.DeleteMessageItems, count), Res_Warning.DeleteTitle, MessageBoxButtons.YesNo);
    }

    protected DialogResult ShowConfirm(string messages)
    {
        return MessageBox.Show(messages, Res_Warning.ConfirmTitle, MessageBoxButtons.YesNo);
    }

    protected DialogResult ShowConfirmOrCancel(string messages)
    {
        return MessageBox.Show(messages, Res_Warning.ConfirmTitle, MessageBoxButtons.YesNoCancel);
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
                switch (MessageBox.Show(Res_Warning.ConfirmExit, Res_Warning.ConfirmTitle, MessageBoxButtons.YesNoCancel))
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
                formTracking.SaveData();
                e.Cancel = !formTracking.IsClose;
            }
        }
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
        this.Name = "BaseForm1";
        this.ResumeLayout(false);

    }
}
