using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Default.Entity;
using Mesnac.Basic;

namespace Mesnac.Action.Default.Purview.BasUser;

public class FrmInsert : Form
{
	private ActionType _actionType = ActionType.Add;

	private IContainer components = null;

	private GroupBox groupBox1;

	private Label label3;

	private Label label5;

	private Label label2;

	private Label label1;

	private Button btnCancel;

	private Button btnOk;

	private ComboBox cmbRole;

	private TextBox txtRealName;

	private TextBox txtUserPWD;

	private TextBox txtUserName;

	private Label label12;

	private Label label10;

	private Label label9;

	private Label label8;

	public string UserName => txtUserName.Text;

	public string UserPWD => txtUserPWD.Text;

	public string RoleGUID => cmbRole.SelectedValue as string;

	public string RealName => txtRealName.Text;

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
			Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_FrmInsert_Text"));
			groupBox1.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_FrmInsert_groupBox1_Text"));
		}
		else
		{
			txtUserPWD.Enabled = false;
			Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_FrmInsert_Text_Query"));
			groupBox1.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_FrmInsert_groupBox1_Text_Query"));
		}
		label1.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_FrmInsert_label1_Text"));
		label2.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_FrmInsert_label2_Text"));
		label3.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_FrmInsert_label3_Text"));
		label5.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_FrmInsert_label5_Text"));
		btnOk.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Dialog_btnOK"));
		btnCancel.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Dialog_btnCancel"));
	}

	public void InitData()
	{
		cmbRole.DataSource = PurviewHelper.GetRoleListForSelect();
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
			if (string.IsNullOrEmpty(txtUserName.Text.Trim()))
			{
				LoggingService<FrmInsert>.Warn((object)"用户账号不能为空，请输入用户账号!");
				string text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_FrmInsert_msg1"));
				MessageBox.Show(text, LanguageHelper.Caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				txtUserName.Focus();
				return;
			}
			if (PurviewHelper.IsExistsUserName(txtUserName.Text.Trim()))
			{
				LoggingService<FrmInsert>.Warn((object)"已存在此用户账号，请输入新的用户账号!");
				string text2 = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_FrmInsert_msg2"));
				MessageBox.Show(text2, LanguageHelper.Caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				txtUserName.Focus();
				return;
			}
			if (string.IsNullOrEmpty(txtUserPWD.Text.Trim()))
			{
				LoggingService<FrmInsert>.Warn((object)"密码不能为空，请输入密码!");
				string text3 = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_FrmInsert_msg3"));
				MessageBox.Show(text3, LanguageHelper.Caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				txtUserPWD.Focus();
				return;
			}
			if (string.IsNullOrEmpty(RoleGUID))
			{
				LoggingService<FrmInsert>.Warn((object)"所属角色不能为空，请选择角色!");
				string text4 = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_FrmInsert_msg4"));
				MessageBox.Show(text4, LanguageHelper.Caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				cmbRole.Focus();
				return;
			}
			if (string.IsNullOrEmpty(txtRealName.Text.Trim()))
			{
				LoggingService<FrmInsert>.Warn((object)"人员姓名不能为空，请输入人员姓名!");
				string text5 = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_FrmInsert_msg6"));
				MessageBox.Show(text5, LanguageHelper.Caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				txtRealName.Focus();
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
		this.label12 = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.label9 = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.cmbRole = new System.Windows.Forms.ComboBox();
		this.txtRealName = new System.Windows.Forms.TextBox();
		this.txtUserPWD = new System.Windows.Forms.TextBox();
		this.txtUserName = new System.Windows.Forms.TextBox();
		this.label3 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnOk = new System.Windows.Forms.Button();
		this.groupBox1.SuspendLayout();
		base.SuspendLayout();
		this.groupBox1.Controls.Add(this.label12);
		this.groupBox1.Controls.Add(this.label10);
		this.groupBox1.Controls.Add(this.label9);
		this.groupBox1.Controls.Add(this.label8);
		this.groupBox1.Controls.Add(this.cmbRole);
		this.groupBox1.Controls.Add(this.txtRealName);
		this.groupBox1.Controls.Add(this.txtUserPWD);
		this.groupBox1.Controls.Add(this.txtUserName);
		this.groupBox1.Controls.Add(this.label3);
		this.groupBox1.Controls.Add(this.label5);
		this.groupBox1.Controls.Add(this.label2);
		this.groupBox1.Controls.Add(this.label1);
		this.groupBox1.Location = new System.Drawing.Point(16, 20);
		this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.groupBox1.Size = new System.Drawing.Size(340, 252);
		this.groupBox1.TabIndex = 0;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "用户信息";
		this.label12.AutoSize = true;
		this.label12.ForeColor = System.Drawing.Color.Red;
		this.label12.Location = new System.Drawing.Point(106, 197);
		this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(15, 20);
		this.label12.TabIndex = 15;
		this.label12.Text = "*";
		this.label10.AutoSize = true;
		this.label10.ForeColor = System.Drawing.Color.Red;
		this.label10.Location = new System.Drawing.Point(106, 145);
		this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(15, 20);
		this.label10.TabIndex = 13;
		this.label10.Text = "*";
		this.label9.AutoSize = true;
		this.label9.ForeColor = System.Drawing.Color.Red;
		this.label9.Location = new System.Drawing.Point(106, 93);
		this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(15, 20);
		this.label9.TabIndex = 12;
		this.label9.Text = "*";
		this.label8.AutoSize = true;
		this.label8.ForeColor = System.Drawing.Color.Red;
		this.label8.Location = new System.Drawing.Point(106, 42);
		this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(15, 20);
		this.label8.TabIndex = 11;
		this.label8.Text = "*";
		this.cmbRole.DisplayMember = "RoleName";
		this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbRole.FormattingEnabled = true;
		this.cmbRole.Location = new System.Drawing.Point(124, 140);
		this.cmbRole.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.cmbRole.Name = "cmbRole";
		this.cmbRole.Size = new System.Drawing.Size(187, 28);
		this.cmbRole.TabIndex = 3;
		this.cmbRole.ValueMember = "GUID";
		this.txtRealName.Location = new System.Drawing.Point(124, 192);
		this.txtRealName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.txtRealName.Name = "txtRealName";
		this.txtRealName.Size = new System.Drawing.Size(187, 26);
		this.txtRealName.TabIndex = 5;
		this.txtUserPWD.Location = new System.Drawing.Point(124, 88);
		this.txtUserPWD.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.txtUserPWD.Name = "txtUserPWD";
		this.txtUserPWD.PasswordChar = '*';
		this.txtUserPWD.Size = new System.Drawing.Size(187, 26);
		this.txtUserPWD.TabIndex = 2;
		this.txtUserName.Location = new System.Drawing.Point(124, 37);
		this.txtUserName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.txtUserName.Name = "txtUserName";
		this.txtUserName.Size = new System.Drawing.Size(187, 26);
		this.txtUserName.TabIndex = 1;
		this.label3.Location = new System.Drawing.Point(8, 143);
		this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(100, 20);
		this.label3.TabIndex = 8;
		this.label3.Text = "角色";
		this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.label5.Location = new System.Drawing.Point(8, 195);
		this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(100, 20);
		this.label5.TabIndex = 10;
		this.label5.Text = "人员姓名";
		this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.label2.Location = new System.Drawing.Point(8, 91);
		this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(100, 20);
		this.label2.TabIndex = 7;
		this.label2.Text = "密码";
		this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.label1.Location = new System.Drawing.Point(8, 40);
		this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(100, 20);
		this.label1.TabIndex = 6;
		this.label1.Text = "用户账号";
		this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new System.Drawing.Point(261, 282);
		this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(100, 38);
		this.btnCancel.TabIndex = 17;
		this.btnCancel.Text = "取消(&C)";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.btnOk.Location = new System.Drawing.Point(153, 282);
		this.btnOk.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnOk.Name = "btnOk";
		this.btnOk.Size = new System.Drawing.Size(100, 38);
		this.btnOk.TabIndex = 16;
		this.btnOk.Text = "确定(&O)";
		this.btnOk.UseVisualStyleBackColor = true;
		this.btnOk.Click += new System.EventHandler(btnOk_Click);
		base.AcceptButton = this.btnOk;
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 20f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new System.Drawing.Size(372, 328);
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
		this.Text = "添加用户";
		base.Load += new System.EventHandler(FrmInsert_Load);
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		base.ResumeLayout(false);
	}
}
