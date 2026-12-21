using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Default.Entity;
using Mesnac.Basic;

namespace Mesnac.Action.Default.Purview.BasRole;

public class FrmInsert : Form
{
	private ActionType _actionType = ActionType.Add;

	private IContainer components = null;

	private GroupBox groupBox1;

	private Button btnCancel;

	private Button btnOk;

	private Label label1;

	private TextBox txtRoleName;

	private Label label4;

	public string RoleName => txtRoleName.Text;

	public FrmInsert()
	{
		InitializeComponent();
	}

	public FrmInsert(ActionType actionType)
	{
		InitializeComponent();
		_actionType = actionType;
	}

	public void InitUIMethod()
	{
		if (_actionType == ActionType.Add)
		{
			Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasRole_FrmInsert_Text"));
			groupBox1.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasRole_FrmInsert_groupBox1_Text"));
		}
		else
		{
			Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasRole_FrmInsert_Text_Query"));
			groupBox1.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasRole_FrmInsert_groupBox1_Text_Query"));
		}
		label1.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasRole_FrmInsert_label1_Text"));
		btnOk.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Dialog_btnOK"));
		btnCancel.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Dialog_btnCancel"));
	}

	public void InitData()
	{
	}

	private void FrmInsert_Load(object sender, EventArgs e)
	{
		InitUIMethod();
		InitData();
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		if (_actionType == ActionType.Add)
		{
			if (string.IsNullOrEmpty(txtRoleName.Text.Trim()))
			{
				LoggingService<FrmInsert>.Warn((object)"角色名称不能为空，请输入角色名称!");
				string text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasRole_FrmInsert_msg1"));
				MessageBox.Show(text, LanguageHelper.Caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				txtRoleName.Focus();
				return;
			}
			if (PurviewHelper.IsExistsRoleName(txtRoleName.Text.Trim()))
			{
				LoggingService<FrmInsert>.Warn((object)"已存在此角色名称，请输入新的角色名称!");
				string text2 = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasRole_FrmInsert_msg2"));
				MessageBox.Show(text2, LanguageHelper.Caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				txtRoleName.Focus();
				return;
			}
		}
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
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.label4 = new System.Windows.Forms.Label();
		this.txtRoleName = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnOk = new System.Windows.Forms.Button();
		this.groupBox1.SuspendLayout();
		base.SuspendLayout();
		this.groupBox1.Controls.Add(this.label4);
		this.groupBox1.Controls.Add(this.txtRoleName);
		this.groupBox1.Controls.Add(this.label1);
		this.groupBox1.Location = new System.Drawing.Point(13, 14);
		this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.groupBox1.Size = new System.Drawing.Size(337, 72);
		this.groupBox1.TabIndex = 0;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "角色信息";
		this.label4.AutoSize = true;
		this.label4.ForeColor = System.Drawing.Color.Red;
		this.label4.Location = new System.Drawing.Point(110, 34);
		this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(15, 20);
		this.label4.TabIndex = 3;
		this.label4.Text = "*";
		this.txtRoleName.Location = new System.Drawing.Point(132, 29);
		this.txtRoleName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.txtRoleName.Name = "txtRoleName";
		this.txtRoleName.Size = new System.Drawing.Size(179, 26);
		this.txtRoleName.TabIndex = 1;
		this.label1.Location = new System.Drawing.Point(8, 32);
		this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(100, 20);
		this.label1.TabIndex = 2;
		this.label1.Text = "角色名称";
		this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new System.Drawing.Point(263, 96);
		this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(100, 38);
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Text = "取消(&C)";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.btnOk.Location = new System.Drawing.Point(155, 96);
		this.btnOk.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnOk.Name = "btnOk";
		this.btnOk.Size = new System.Drawing.Size(100, 38);
		this.btnOk.TabIndex = 2;
		this.btnOk.Text = "确定(&O)";
		this.btnOk.UseVisualStyleBackColor = true;
		this.btnOk.Click += new System.EventHandler(btnOk_Click);
		base.AcceptButton = this.btnOk;
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 20f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new System.Drawing.Size(369, 142);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnOk);
		base.Controls.Add(this.groupBox1);
		this.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "FrmInsert";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "添加角色";
		base.Load += new System.EventHandler(FrmInsert_Load);
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		base.ResumeLayout(false);
	}
}
