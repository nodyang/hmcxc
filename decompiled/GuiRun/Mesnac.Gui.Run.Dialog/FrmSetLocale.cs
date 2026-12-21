using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Basic;
using Mesnac.Gui.Run.Global;

namespace Mesnac.Gui.Run.Dialog;

public class FrmSetLocale : Form
{
	private string caption = StringParser.Parse(ResourceService.GetString("Mesnac_Dialog_Caption"));

	private IContainer components = null;

	private GroupBox groupBox1;

	private Button btnOK;

	private Button btnCancel;

	private CheckedListBox clbLocales;

	public List<LocaleItem> SelectedLocales
	{
		get
		{
			List<LocaleItem> list = new List<LocaleItem>();
			foreach (object checkedItem in clbLocales.CheckedItems)
			{
				list.Add(checkedItem as LocaleItem);
			}
			return list;
		}
	}

	public FrmSetLocale()
	{
		InitializeComponent();
		InitUIMethod();
		InitData();
	}

	private void InitUIMethod()
	{
		Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmSetLocale_Text"));
		groupBox1.Text = Text;
		btnOK.Text = StringParser.Parse(ResourceService.GetString("Dialog_Button_OK"));
		btnCancel.Text = StringParser.Parse(ResourceService.GetString("Dialog_Button_Cancel"));
	}

	private void InitData()
	{
		foreach (LocaleItem value in LocaleHelper.AllLocales.Values)
		{
			clbLocales.Items.Add(value);
			if (AppConfigHandler.Instance.SysMessages.LocaleCodes.Contains(value.Code))
			{
				clbLocales.SetItemChecked(clbLocales.Items.Count - 1, value: true);
			}
		}
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		string text = StringParser.Parse(ResourceService.GetString("Dialog_FrmSetLocale_Msg_btnOK1"));
		switch (MessageBox.Show(text, caption, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
		{
		case DialogResult.Yes:
			base.DialogResult = DialogResult.OK;
			break;
		case DialogResult.No:
			base.DialogResult = DialogResult.Cancel;
			break;
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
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
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.clbLocales = new System.Windows.Forms.CheckedListBox();
		this.btnOK = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.groupBox1.SuspendLayout();
		base.SuspendLayout();
		this.groupBox1.Controls.Add(this.clbLocales);
		this.groupBox1.Location = new System.Drawing.Point(8, 11);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(250, 422);
		this.groupBox1.TabIndex = 0;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "设置区域";
		this.clbLocales.FormattingEnabled = true;
		this.clbLocales.Location = new System.Drawing.Point(16, 20);
		this.clbLocales.Name = "clbLocales";
		this.clbLocales.Size = new System.Drawing.Size(219, 388);
		this.clbLocales.TabIndex = 0;
		this.btnOK.Location = new System.Drawing.Point(102, 439);
		this.btnOK.Name = "btnOK";
		this.btnOK.Size = new System.Drawing.Size(75, 23);
		this.btnOK.TabIndex = 1;
		this.btnOK.Text = "确定(&O)";
		this.btnOK.UseVisualStyleBackColor = true;
		this.btnOK.Click += new System.EventHandler(btnOK_Click);
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new System.Drawing.Point(183, 439);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(75, 23);
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Text = "取消(&C)";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		base.AcceptButton = this.btnOK;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new System.Drawing.Size(270, 471);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnOK);
		base.Controls.Add(this.groupBox1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "FrmSetLocale";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "设置区域";
		this.groupBox1.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
