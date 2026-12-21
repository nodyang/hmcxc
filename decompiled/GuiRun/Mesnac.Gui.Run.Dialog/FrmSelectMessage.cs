using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Basic;
using Mesnac.Gui.Run.Global;

namespace Mesnac.Gui.Run.Dialog;

public class FrmSelectMessage : Form
{
	private IContainer components = null;

	private Panel panel1;

	private GroupBox groupBox1;

	private GroupBox groupBox2;

	private Button btnOK;

	private Button btnCancel;

	private DataGridView dgvLocales;

	private ListBox lstMessages;

	private TextBox txtMessageId;

	private DataGridViewTextBoxColumn colLanguage;

	private DataGridViewTextBoxColumn colValue;

	private DataGridViewTextBoxColumn colCode;

	private DataGridViewTextBoxColumn colCountry;

	public string CurrMsgId
	{
		get
		{
			if (lstMessages.SelectedIndex != -1)
			{
				return lstMessages.SelectedItem as string;
			}
			return string.Empty;
		}
	}

	public FrmSelectMessage()
	{
		InitializeComponent();
		InitUIMethod();
		refreshListData();
	}

	private void InitUIMethod()
	{
		Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmSelectMessage_Text"));
		groupBox1.Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmSelectMessage_groupBox1_Text"));
		groupBox2.Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmSelectMessage_groupBox2_Text"));
		btnOK.Text = StringParser.Parse(ResourceService.GetString("Dialog_Button_OK"));
		btnCancel.Text = StringParser.Parse(ResourceService.GetString("Dialog_Button_Cancel"));
	}

	private void refreshListData()
	{
		lstMessages.Items.Clear();
		if (string.IsNullOrEmpty(txtMessageId.Text))
		{
			foreach (string key in AppConfigHandler.Instance.SysMessages.Messages.Keys)
			{
				lstMessages.Items.Add(key);
			}
			return;
		}
		foreach (string item in AppConfigHandler.Instance.SysMessages.Messages.Keys.Where((string p) => p.StartsWith(txtMessageId.Text, StringComparison.OrdinalIgnoreCase)))
		{
			lstMessages.Items.Add(item);
		}
	}

	private void txtMessageId_TextChanged(object sender, EventArgs e)
	{
		refreshListData();
	}

	private void lstMessages_SelectedIndexChanged(object sender, EventArgs e)
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("code");
		dataTable.Columns.Add("country");
		dataTable.Columns.Add("language");
		dataTable.Columns.Add("value");
		if (!string.IsNullOrEmpty(CurrMsgId))
		{
			foreach (LocaleItem value in AppConfigHandler.Instance.SysMessages.Messages[CurrMsgId].Values)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["code"] = value.Code;
				dataRow["country"] = value.Country;
				dataRow["language"] = value.Language;
				dataRow["value"] = value.Value;
				dataTable.Rows.Add(dataRow);
			}
		}
		dgvLocales.Columns["colCode"].DataPropertyName = "code";
		dgvLocales.Columns["colCountry"].DataPropertyName = "country";
		dgvLocales.Columns["colLanguage"].DataPropertyName = "language";
		dgvLocales.Columns["colValue"].DataPropertyName = "value";
		dgvLocales.DataSource = dataTable;
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.OK;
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
		this.panel1 = new System.Windows.Forms.Panel();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.btnOK = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.dgvLocales = new System.Windows.Forms.DataGridView();
		this.txtMessageId = new System.Windows.Forms.TextBox();
		this.lstMessages = new System.Windows.Forms.ListBox();
		this.colLanguage = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.colCountry = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.panel1.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvLocales).BeginInit();
		base.SuspendLayout();
		this.panel1.Controls.Add(this.groupBox1);
		this.panel1.Controls.Add(this.groupBox2);
		this.panel1.Location = new System.Drawing.Point(13, 12);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(259, 495);
		this.panel1.TabIndex = 0;
		this.groupBox2.Controls.Add(this.dgvLocales);
		this.groupBox2.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.groupBox2.Location = new System.Drawing.Point(0, 367);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(259, 128);
		this.groupBox2.TabIndex = 1;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "区域信息";
		this.groupBox1.Controls.Add(this.lstMessages);
		this.groupBox1.Controls.Add(this.txtMessageId);
		this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.groupBox1.Location = new System.Drawing.Point(0, 0);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(259, 367);
		this.groupBox1.TabIndex = 2;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "资源项信息";
		this.btnOK.Location = new System.Drawing.Point(116, 513);
		this.btnOK.Name = "btnOK";
		this.btnOK.Size = new System.Drawing.Size(75, 23);
		this.btnOK.TabIndex = 1;
		this.btnOK.Text = "确定(&O)";
		this.btnOK.UseVisualStyleBackColor = true;
		this.btnOK.Click += new System.EventHandler(btnOK_Click);
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new System.Drawing.Point(197, 513);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(75, 23);
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Text = "取消(&C)";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.dgvLocales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgvLocales.Columns.AddRange(this.colLanguage, this.colValue, this.colCode, this.colCountry);
		this.dgvLocales.Dock = System.Windows.Forms.DockStyle.Fill;
		this.dgvLocales.Location = new System.Drawing.Point(3, 17);
		this.dgvLocales.MultiSelect = false;
		this.dgvLocales.Name = "dgvLocales";
		this.dgvLocales.ReadOnly = true;
		this.dgvLocales.RowTemplate.Height = 23;
		this.dgvLocales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvLocales.Size = new System.Drawing.Size(253, 108);
		this.dgvLocales.TabIndex = 0;
		this.txtMessageId.Dock = System.Windows.Forms.DockStyle.Top;
		this.txtMessageId.Location = new System.Drawing.Point(3, 17);
		this.txtMessageId.Name = "txtMessageId";
		this.txtMessageId.Size = new System.Drawing.Size(253, 21);
		this.txtMessageId.TabIndex = 1;
		this.txtMessageId.TextChanged += new System.EventHandler(txtMessageId_TextChanged);
		this.lstMessages.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lstMessages.FormattingEnabled = true;
		this.lstMessages.ItemHeight = 12;
		this.lstMessages.Location = new System.Drawing.Point(3, 38);
		this.lstMessages.Name = "lstMessages";
		this.lstMessages.Size = new System.Drawing.Size(253, 326);
		this.lstMessages.TabIndex = 2;
		this.lstMessages.SelectedIndexChanged += new System.EventHandler(lstMessages_SelectedIndexChanged);
		this.colLanguage.HeaderText = "区域";
		this.colLanguage.Name = "colLanguage";
		this.colLanguage.ReadOnly = true;
		this.colValue.HeaderText = "值";
		this.colValue.Name = "colValue";
		this.colValue.ReadOnly = true;
		this.colCode.HeaderText = "区域代号";
		this.colCode.Name = "colCode";
		this.colCode.ReadOnly = true;
		this.colCountry.HeaderText = "国家";
		this.colCountry.Name = "colCountry";
		this.colCountry.ReadOnly = true;
		base.AcceptButton = this.btnOK;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new System.Drawing.Size(284, 547);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnOK);
		base.Controls.Add(this.panel1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "FrmSelectMessage";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "筛选资源";
		this.panel1.ResumeLayout(false);
		this.groupBox2.ResumeLayout(false);
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvLocales).EndInit();
		base.ResumeLayout(false);
	}
}
