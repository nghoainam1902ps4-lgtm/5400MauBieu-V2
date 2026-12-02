using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Models.Components;

public class AutoCompleteTextbox : TextBox
{
	private ListBox listBox;

	private string oldText;

	private Panel panel;

	public List<string> AutoCompleteList { get; set; }

	public bool CaseSensitive { get; set; }

	public int MinTypedCharacters { get; set; }

	public int SelectedIndex
	{
		get
		{
			return listBox.SelectedIndex;
		}
		set
		{
			if (listBox.Items.Count != 0)
			{
				listBox.SelectedIndex = value;
			}
		}
	}

	private List<string> CurrentAutoCompleteList { get; set; }

	private Form ParentForm => base.Parent.FindForm();

	public AutoCompleteTextbox()
	{
		MinTypedCharacters = 2;
		CaseSensitive = false;
		AutoCompleteList = new List<string>();
		listBox = new ListBox();
		listBox.Name = "SuggestionListBox";
		listBox.Font = Font;
		listBox.Visible = true;
		panel = new Panel();
		panel.Visible = false;
		panel.Font = Font;
		panel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
		panel.ClientSize = new Size(1, 1);
		panel.Name = "SuggestionPanel";
		panel.Padding = new Padding(0, 0, 0, 0);
		panel.Margin = new Padding(0, 0, 0, 0);
		panel.BackColor = Color.Transparent;
		panel.ForeColor = Color.Transparent;
		panel.Text = "";
		panel.PerformLayout();
		if (!panel.Controls.Contains(listBox))
		{
			panel.Controls.Add(listBox);
		}
		listBox.Dock = DockStyle.Fill;
		listBox.SelectionMode = SelectionMode.One;
		listBox.KeyDown += listBox_KeyDown;
		listBox.MouseClick += listBox_MouseClick;
		listBox.MouseDoubleClick += listBox_MouseDoubleClick;
		CurrentAutoCompleteList = new List<string>();
		listBox.DataSource = CurrentAutoCompleteList;
		oldText = Text;
	}

	public void HideSuggestionListBox()
	{
		if (ParentForm != null)
		{
			panel.Hide();
			if (ParentForm.Controls.Contains(panel))
			{
				ParentForm.Controls.Remove(panel);
			}
		}
	}

	protected override void OnKeyDown(KeyEventArgs args)
	{
		if (args.KeyCode == Keys.Up)
		{
			MoveSelectionInListBox(SelectedIndex - 1);
			args.Handled = true;
		}
		else if (args.KeyCode == Keys.Down)
		{
			MoveSelectionInListBox(SelectedIndex + 1);
			args.Handled = true;
		}
		else if (args.KeyCode == Keys.Prior)
		{
			MoveSelectionInListBox(SelectedIndex - 10);
			args.Handled = true;
		}
		else if (args.KeyCode == Keys.Next)
		{
			MoveSelectionInListBox(SelectedIndex + 10);
			args.Handled = true;
		}
		else if (args.KeyCode == Keys.Return)
		{
			SelectItem();
			args.Handled = true;
		}
		else
		{
			base.OnKeyDown(args);
		}
	}

	protected override void OnLostFocus(EventArgs e)
	{
		if (!panel.ContainsFocus)
		{
			base.OnLostFocus(e);
			HideSuggestionListBox();
		}
	}

	protected override void OnTextChanged(EventArgs args)
	{
		if (!base.DesignMode)
		{
			ShowSuggests();
		}
		base.OnTextChanged(args);
		oldText = Text;
	}

	private void listBox_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			SelectItem();
			e.Handled = true;
		}
	}

	private void listBox_MouseClick(object sender, MouseEventArgs e)
	{
		SelectItem();
	}

	private void listBox_MouseDoubleClick(object sender, MouseEventArgs e)
	{
		SelectItem();
	}

	private void MoveSelectionInListBox(int Index)
	{
		if (Index <= -1)
		{
			SelectedIndex = 0;
		}
		else if (Index > listBox.Items.Count - 1)
		{
			SelectedIndex = listBox.Items.Count - 1;
		}
		else
		{
			SelectedIndex = Index;
		}
	}

	private bool SelectItem()
	{
		if (listBox.Items.Count > 0 && SelectedIndex > -1)
		{
			Text = listBox.SelectedItem.ToString();
			HideSuggestionListBox();
		}
		return true;
	}

	private void ShowSuggests()
	{
		if (Text.Length >= MinTypedCharacters)
		{
			panel.SuspendLayout();
			if (Text.Length > 0 && oldText == Text.Substring(0, Text.Length - 1))
			{
				UpdateCurrentAutoCompleteList();
			}
			else if (oldText.Length > 0 && Text == oldText.Substring(0, oldText.Length - 1))
			{
				UpdateCurrentAutoCompleteList();
			}
			else
			{
				UpdateCurrentAutoCompleteList();
			}
			if (CurrentAutoCompleteList != null && CurrentAutoCompleteList.Count > 0)
			{
				panel.Show();
				panel.BringToFront();
				Focus();
			}
			else
			{
				HideSuggestionListBox();
			}
			panel.ResumeLayout(performLayout: true);
		}
		else
		{
			HideSuggestionListBox();
		}
	}

	private void UpdateCurrentAutoCompleteList()
	{
		CurrentAutoCompleteList.Clear();
		foreach (string autoComplete in AutoCompleteList)
		{
			if (CaseSensitive)
			{
				if (autoComplete.IndexOf(Text) > -1)
				{
					CurrentAutoCompleteList.Add(autoComplete);
				}
			}
			else if (autoComplete.ToLower().IndexOf(Text.ToLower()) > -1)
			{
				CurrentAutoCompleteList.Add(autoComplete);
			}
		}
		UpdateListBoxItems();
	}

	private void UpdateListBoxItems()
	{
		if (ParentForm != null)
		{
			panel.Width = base.Width;
			panel.Height = ParentForm.ClientSize.Height - base.Height - base.Location.Y;
			panel.Location = base.Location + new Size(0, base.Height);
			if (!ParentForm.Controls.Contains(panel))
			{
				ParentForm.Controls.Add(panel);
			}
			((CurrencyManager)listBox.BindingContext[CurrentAutoCompleteList]).Refresh();
		}
	}
}
