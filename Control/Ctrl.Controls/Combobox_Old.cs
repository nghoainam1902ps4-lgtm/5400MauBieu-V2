using System.Collections.Generic;
using System.Windows.Forms;
using Controls.Helpers;
using Sunny.UI;

namespace Controls.Controls;

public class Combobox_Old : ComboBox
//public class Combobox_Old : UIComboBox
{
    public bool IsUserChange { get; set; }

    public string Optional { get; set; }

    public Combobox_Old()
    {
        base.FormattingEnabled = true;
        Font = FontHelper.GetFont(FontType.ComboBox);
    }

    public T GetSelected<T>()
    {
        if (SelectedIndex >= 0 && base.SelectedItem is T)
        {
            return (T)base.SelectedItem;
        }
        return default(T);
    }

    public void SetDataSource<T>(List<T> list, string displayMember)
    {
        IsUserChange = false;
        base.DataSource = list;
        base.DisplayMember = displayMember;
        IsUserChange = true;
    }

    public void SetItems<T>(List<T> list, string displayMember)
    {
        base.DisplayMember = displayMember;
        if (list != null && list.Count > 0)
        {
            list.ForEach(delegate (T item)
            {
                base.Items.Add(item);
            });
        }
    }

    public void TriggerChanged()
    {
        OnSelectedIndexChanged(null);
    }

    public void ClearDataSource()
    {
        base.DataSource = null;
    }

    public void ClearItems()
    {
        base.Items.Clear();
    }

    public void AddOptional()
    {
        base.Items.Add(Optional);
    }
}
