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
        base.titleHeight = 30;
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