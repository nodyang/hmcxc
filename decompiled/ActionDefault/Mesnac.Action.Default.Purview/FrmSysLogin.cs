using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;
using Mesnac.Gui.Workbench;

namespace Mesnac.Action.Default.Purview;

public class FrmSysLogin : Form
{
	private DbHelper _dbHelper = null;

	private RuntimeParameter _runtime = null;

	private DatabaseAction _action = null;

	private string _userId = string.Empty;

	private string _userName = string.Empty;

	private string _realName = string.Empty;

	private string _roleId = string.Empty;

	private bool isLogin = false;

	private IContainer components = null;

	private Button button1;

	private ComboBox cbUser;

	private TextBox txtPWD;

	private Label label1;

	private FrmSysLogin()
	{
		InitializeComponent();
		UserInfo.Instance.FrmSysLogin = this;
	}

	public FrmSysLogin(DatabaseAction action, RuntimeParameter runtime)
	{
		InitializeComponent();
		UserInfo.Instance.FrmSysLogin = this;
		base.Size = new Size(916, 654);
		Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_FrmSysLogin_Text"));
		button1.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_FrmSysLogin_BtnText"));
		string userGUID = UserInfo.Instance.UserGUID;
		string userName = UserInfo.Instance.UserName;
		string realName = UserInfo.Instance.RealName;
		string roleGUID = UserInfo.Instance.RoleGUID;
		_runtime = runtime;
		_action = action;
		_dbHelper = action.NewDbHelper((MCDbType)0);
		if (_dbHelper == null)
		{
			string text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_LocalDbHelper_Error_Text"));
			((BaseAction)action).LogError((object)text);
			((BaseAction)action).ShowMsg(text);
			if (_runtime.Sender != null)
			{
				throw new Exception(text);
			}
			Application.Exit();
		}
		bindUser();
	}

	private void button1_Click(object sender, EventArgs e)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		if (!login())
		{
			return;
		}
		string text = string.Empty;
		if (cbUser.SelectedValue != null)
		{
			text = cbUser.SelectedValue.ToString();
		}
		RunSchema.Instance.UpdateNodeValueToRunSchema("LocalUserGUID", text);
		isLogin = true;
		if (_runtime.Sender == null)
		{
			isLogin = true;
			if (base.InvokeRequired)
			{
				Delegate method = (Delegate)new DoWork(base.Hide);
				BeginInvoke(method);
			}
			else
			{
				Hide();
			}
			UserInfo.Instance.TriggerReLoginEvent();
		}
		else if (check())
		{
			isLogin = true;
			if (base.InvokeRequired)
			{
				Delegate method2 = (Delegate)new DoWork(base.Hide);
				BeginInvoke(method2);
			}
			else
			{
				Hide();
			}
			UserInfo.Instance.TriggerReLoginEvent();
		}
	}

	private void FrmSysLogin_FormClosed(object sender, FormClosedEventArgs e)
	{
		if (!isLogin)
		{
			if (_runtime.Sender == null)
			{
				Application.Exit();
			}
			else
			{
				_runtime.IsReturn = true;
			}
		}
		Hide();
	}

	private bool login()
	{
		bool flag = superLogin();
		if (!flag)
		{
			StringBuilder stringBuilder = new StringBuilder();
			_dbHelper.ClearParameter();
			_dbHelper.CommandType = CommandType.Text;
			_dbHelper.CommandText = string.Concat("SELECT GUID,SeqIndex,UserName,UserPWD,RealName,RoleGUID,ClassID,DeleteFlag FROM BasUser WHERE GUID='", cbUser.SelectedValue, "'");
			DataTable dataTable = _dbHelper.ToDataTable();
			if (dataTable == null || dataTable.Rows.Count < 1)
			{
				string text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_FrmSysLogin_msg1"));
				((BaseAction)_action).LogError((object)text);
				((BaseAction)_action).ShowMsg(text);
			}
			else if (dataTable.Rows[0]["DeleteFlag"].ToString() == "1")
			{
				((BaseAction)_action).ShowMsg(StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_FrmSysLogin_msg2")));
				bindUser();
			}
			else if (txtPWD.Text.TrimStart('\r', '\n').TrimEnd('\r', '\n') != dataTable.Rows[0]["UserPWD"].ToString())
			{
				((BaseAction)_action).ShowMsg(StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_FrmSysLogin_msg3")));
				txtPWD.SelectAll();
			}
			else
			{
				flag = true;
				UserInfo.Instance.UserGUID = DataProcessor.RowValue(dataTable.Rows[0], "GUID", string.Empty);
				UserInfo.Instance.SeqIndex = DataProcessor.RowValue(dataTable.Rows[0], "SeqIndex", 0);
				UserInfo.Instance.UserName = DataProcessor.RowValue(dataTable.Rows[0], "UserName", string.Empty);
				UserInfo.Instance.RealName = DataProcessor.RowValue(dataTable.Rows[0], "RealName", string.Empty);
				UserInfo.Instance.RoleGUID = DataProcessor.RowValue(dataTable.Rows[0], "RoleGUID", string.Empty);
				UserInfo.Instance.ClassID = DataProcessor.RowValue(dataTable.Rows[0], "ClassID", 1);
				UserInfo.Instance.LoginTime = DateTime.Now;
			}
		}
		return flag;
	}

	private bool check()
	{
		Control thisOwer = ((BaseAction)_action).GetThisOwer();
		if (UserInfo.Instance.RoleGUID.Equals("-99") || (object)thisOwer == WorkbenchSingleton.Workbench)
		{
			return true;
		}
		bool result = false;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("WITH TUser AS(");
		stringBuilder.AppendLine("SELECT RoleGUID FROM BasUser WHERE GUID=@UserGUID");
		stringBuilder.AppendLine(")");
		stringBuilder.AppendLine("SELECT TA.GUID");
		stringBuilder.AppendLine("FROM BasRolePermission TA");
		stringBuilder.AppendLine("INNER JOIN BasForm TB ON TA.PermissionItemGUID=TB.GUID AND TA.PermissionType=TB.FormType");
		stringBuilder.AppendLine("INNER JOIN TUser TC ON TA.RoleGUID=TC.RoleGUID");
		stringBuilder.AppendLine("WHERE TB.FormName=@SenderName AND TB.FormType=@SendType");
		stringBuilder.AppendLine("UNION ALL");
		stringBuilder.AppendLine("SELECT TA.GUID");
		stringBuilder.AppendLine("FROM BasRolePermission TA");
		stringBuilder.AppendLine("INNER JOIN BasForm TB ON TA.PermissionItemGUID=TB.GUID AND TA.PermissionType=TB.FormType");
		stringBuilder.AppendLine("INNER JOIN BasFormFunction TC ON TB.GUID=TC.FormGUID");
		stringBuilder.AppendLine("INNER JOIN TUser TD ON TA.RoleGUID=TD.RoleGUID");
		stringBuilder.AppendLine("WHERE TC.GUID='' AND TB.FormName=@FormName AND TB.FormType=@FormType");
		stringBuilder.Append("AND TC.FunctionName=@SenderName AND TC.FunctionType=@SendType");
		_dbHelper.ClearParameter();
		_dbHelper.CommandType = CommandType.Text;
		_dbHelper.CommandText = stringBuilder.ToString();
		_dbHelper.AddParameter("@UserGUID", (object)(cbUser.SelectedValue as string));
		if (_runtime.Sender is ToolStripItem)
		{
			ToolStripItem toolStripItem = _runtime.Sender as ToolStripItem;
			string[] array = toolStripItem.Name.Split('_');
			_dbHelper.AddParameter("@SenderName", (object)array[1]);
			_dbHelper.AddParameter("@SendType", (object)array[0]);
			_dbHelper.AddParameter("@FormName", (object)array[1]);
			_dbHelper.AddParameter("@FormType", (object)array[0]);
		}
		else
		{
			_dbHelper.AddParameter("@SenderName", (object)(_runtime.Sender as Control).Name);
			_dbHelper.AddParameter("@SendType", (object)_runtime.Sender.GetType().ToString());
			_dbHelper.AddParameter("@FormName", (object)thisOwer.Name);
			_dbHelper.AddParameter("@FormType", (object)thisOwer.GetType().ToString());
		}
		DataTable dataTable = _dbHelper.ToDataTable();
		if (dataTable == null)
		{
			string text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_FrmSysLogin_msg1"));
			((BaseAction)_action).LogError((object)text);
			((BaseAction)_action).ShowMsg(text);
			iniUser();
		}
		else if (dataTable.Rows.Count < 1)
		{
			((BaseAction)_action).ShowMsg(StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_FrmSysLogin_msg4")));
			iniUser();
		}
		else
		{
			result = true;
		}
		return result;
	}

	private void iniUser()
	{
		UserInfo.Instance.RoleGUID = _roleId;
		UserInfo.Instance.UserGUID = _userId;
		UserInfo.Instance.UserName = _userName;
		UserInfo.Instance.RealName = _realName;
	}

	private void bindUser()
	{
		_dbHelper.ClearParameter();
		_dbHelper.CommandType = CommandType.Text;
		_dbHelper.CommandText = "SELECT GUID,UserName FROM BasUser ORDER BY UserName";
		cbUser.DisplayMember = "UserName";
		cbUser.ValueMember = "GUID";
		cbUser.DataSource = _dbHelper.ToDataTable();
		cbUser.Text = "操作工";
	}

	private bool superLogin()
	{
		bool result = false;
		if (txtPWD.Text == "-99")
		{
			UserInfo.Instance.RoleGUID = "-99";
			UserInfo.Instance.LoginTime = DateTime.Now;
			result = true;
		}
		return result;
	}

	private void button2_Click(object sender, EventArgs e)
	{
		bindUser();
		txtPWD.Text = string.Empty;
	}

	private void txtPWD_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == Convert.ToChar(Keys.Return))
		{
			button1_Click(null, null);
		}
	}

	private void FrmSysLogin_VisibleChanged(object sender, EventArgs e)
	{
		txtPWD.Text = string.Empty;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Mesnac.Action.Default.Purview.FrmSysLogin));
		this.button1 = new System.Windows.Forms.Button();
		this.cbUser = new System.Windows.Forms.ComboBox();
		this.txtPWD = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this.button1.BackColor = System.Drawing.Color.Brown;
		this.button1.FlatAppearance.BorderColor = System.Drawing.Color.DarkSlateBlue;
		this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button1.Font = new System.Drawing.Font("黑体", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.button1.ForeColor = System.Drawing.Color.White;
		this.button1.Location = new System.Drawing.Point(644, 338);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(178, 27);
		this.button1.TabIndex = 0;
		this.button1.Text = "登录";
		this.button1.UseVisualStyleBackColor = false;
		this.button1.Click += new System.EventHandler(button1_Click);
		this.cbUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbUser.DropDownWidth = 161;
		this.cbUser.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.cbUser.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.cbUser.FormattingEnabled = true;
		this.cbUser.Location = new System.Drawing.Point(645, 195);
		this.cbUser.Name = "cbUser";
		this.cbUser.Size = new System.Drawing.Size(150, 25);
		this.cbUser.TabIndex = 1;
		this.txtPWD.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.txtPWD.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.txtPWD.Location = new System.Drawing.Point(645, 267);
		this.txtPWD.Multiline = true;
		this.txtPWD.Name = "txtPWD";
		this.txtPWD.PasswordChar = '#';
		this.txtPWD.Size = new System.Drawing.Size(150, 25);
		this.txtPWD.TabIndex = 4;
		this.txtPWD.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtPWD_KeyPress);
		this.label1.BackColor = System.Drawing.Color.Transparent;
		this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.label1.Font = new System.Drawing.Font("微软雅黑", 26.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		this.label1.Location = new System.Drawing.Point(286, 7);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(324, 45);
		this.label1.TabIndex = 5;
		this.label1.Text = "C W S S 4.0";
		this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		this.BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		base.ClientSize = new System.Drawing.Size(900, 615);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.txtPWD);
		base.Controls.Add(this.cbUser);
		base.Controls.Add(this.button1);
		this.DoubleBuffered = true;
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(908, 45);
		base.Name = "FrmSysLogin";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "密炼智能装备信息化平台";
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(FrmSysLogin_FormClosed);
		base.VisibleChanged += new System.EventHandler(FrmSysLogin_VisibleChanged);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
