using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Basic;
using Mesnac.Core;
using Mesnac.Gui.Run.Global;

namespace Mesnac.Gui.Run.Dialog;

public class FrmRunConfigMenuItem : Form
{
	private int _type = 0;

	private string _parentText = string.Empty;

	private string caption = StringParser.Parse(ResourceService.GetString("Mesnac_Dialog_Caption"));

	private IContainer components = null;

	private Label label2;

	private Label label3;

	private Label label4;

	private Label lblParent;

	private TextBox txtNodeText;

	private TextBox txtImg;

	private Button btnDialog;

	private Button btnOK;

	private Button btnCancel;

	private Label label1;

	private ComboBox cbShowType;

	private Label label5;

	private TextBox txtShortCut;

	private Label label6;

	private CheckBox cbIsAutoLoad;

	private Label label7;

	private ComboBox cbMessages;

	private Button btnSelectMessage;

	public string MsgId
	{
		get
		{
			string text = cbMessages.SelectedItem as string;
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			return text;
		}
	}

	public string NodeText => txtNodeText.Text;

	public string NodeImg => txtImg.Text;

	public string ShortCut => txtShortCut.Text;

	public int ShowType => cbShowType.SelectedIndex + 1;

	public bool IsAutoLoad => cbIsAutoLoad.Checked;

	public FrmRunConfigMenuItem()
	{
		InitializeComponent();
		InitUIMethod();
	}

	public FrmRunConfigMenuItem(int type, string parentText, string nodeText)
	{
		InitializeComponent();
		_type = type;
		_parentText = parentText;
		txtNodeText.Text = nodeText;
		InitUIMethod();
	}

	public FrmRunConfigMenuItem(int type, string parentText, string nodeText, string shortCut)
	{
		InitializeComponent();
		_type = type;
		_parentText = parentText;
		txtNodeText.Text = nodeText;
		txtShortCut.Text = shortCut;
		InitUIMethod();
	}

	public FrmRunConfigMenuItem(int type, string parentText, string nodeText, string shortCut, FormShowType showType)
	{
		InitializeComponent();
		_type = type;
		_parentText = parentText;
		txtNodeText.Text = nodeText;
		txtShortCut.Text = shortCut;
		cbShowType.SelectedIndex = (int)(showType - 1);
		InitUIMethod();
	}

	public FrmRunConfigMenuItem(int type, string parentText, string nodeText, string shortCut, FormShowType showType, string formFile, bool isAutoLoad)
	{
		InitializeComponent();
		_type = type;
		_parentText = parentText;
		txtNodeText.Text = nodeText;
		txtShortCut.Text = shortCut;
		cbShowType.SelectedIndex = (int)(showType - 1);
		cbIsAutoLoad.Checked = isAutoLoad;
		if (string.IsNullOrEmpty(formFile))
		{
			cbIsAutoLoad.Enabled = false;
		}
		InitUIMethod();
	}

	public FrmRunConfigMenuItem(int type, string parentText, string msgId, string nodeText, string shortCut, FormShowType showType, string formFile, bool isAutoLoad)
	{
		InitializeComponent();
		_type = type;
		_parentText = parentText;
		txtNodeText.Text = nodeText;
		txtShortCut.Text = shortCut;
		cbShowType.SelectedIndex = (int)(showType - 1);
		cbIsAutoLoad.Checked = isAutoLoad;
		if (string.IsNullOrEmpty(formFile))
		{
			cbIsAutoLoad.Enabled = false;
		}
		InitUIMethod();
		msgId = ((msgId == null) ? string.Empty : msgId);
		if (cbMessages.Items.Contains(msgId))
		{
			cbMessages.SelectedItem = msgId;
		}
	}

	private void InitUIMethod()
	{
		if (_type == 0)
		{
			Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmRunConfigMenuItem_Text_Add"));
		}
		else
		{
			Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmRunConfigMenuItem_Text_Modify"));
		}
		btnOK.Text = StringParser.Parse(ResourceService.GetString("Dialog_Button_OK"));
		btnCancel.Text = StringParser.Parse(ResourceService.GetString("Dialog_Button_Cancel"));
		label1.Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmRunConfigMenuItem_label1_Text"));
		label2.Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmRunConfigMenuItem_label2_Text"));
		label3.Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmRunConfigMenuItem_label3_Text"));
		label4.Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmRunConfigMenuItem_label4_Text"));
		label5.Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmRunConfigMenuItem_label5_Text"));
		label6.Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmRunConfigMenuItem_label6_Text"));
		label7.Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmRunConfigMenuItem_label7_Text"));
		string text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_parentText"));
		lblParent.Text = (string.IsNullOrEmpty(_parentText) ? text : _parentText);
		cbShowType.SelectedIndex = ((cbShowType.SelectedIndex != -1) ? cbShowType.SelectedIndex : 0);
		cbIsAutoLoad.Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmRunConfigMenuItem_cbIsAutoLoad_Text"));
		RefreshMessages();
	}

	private void RefreshMessages()
	{
		cbMessages.Items.Clear();
		foreach (string key in AppConfigHandler.Instance.SysMessages.Messages.Keys)
		{
			cbMessages.Items.Add(key);
		}
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(txtNodeText.Text))
		{
			string text = StringParser.Parse(ResourceService.GetString("Dialog_FrmRunConfigMenuItem_Msg_btnOK1"));
			MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else if (!string.IsNullOrEmpty(txtShortCut.Text) && MenuCommand.ParseShortcut(txtShortCut.Text) == Keys.None)
		{
			string text2 = StringParser.Parse(ResourceService.GetString("Dialog_FrmRunConfigMenuItem_Msg_btnOK2"));
			MessageBox.Show(text2, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else
		{
			base.DialogResult = DialogResult.OK;
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
	}

	private void btnDialog_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "(*.png)|*.png|(*.jpg)|*.jpg|(*.jpeg)|*.jpeg|(*.bmp)|*.bmp";
		DialogResult dialogResult = openFileDialog.ShowDialog();
		if (dialogResult == DialogResult.OK)
		{
			txtImg.Text = openFileDialog.FileName;
		}
	}

	private void btnSelectMessage_Click(object sender, EventArgs e)
	{
		FrmSelectMessage frmSelectMessage = new FrmSelectMessage();
		frmSelectMessage.ShowDialog(this);
		if (frmSelectMessage.DialogResult == DialogResult.OK && !string.IsNullOrEmpty(frmSelectMessage.CurrMsgId))
		{
			cbMessages.SelectedItem = frmSelectMessage.CurrMsgId;
		}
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
		this.label2 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.label4 = new System.Windows.Forms.Label();
		this.lblParent = new System.Windows.Forms.Label();
		this.txtNodeText = new System.Windows.Forms.TextBox();
		this.txtImg = new System.Windows.Forms.TextBox();
		this.btnDialog = new System.Windows.Forms.Button();
		this.btnOK = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.label1 = new System.Windows.Forms.Label();
		this.cbShowType = new System.Windows.Forms.ComboBox();
		this.label5 = new System.Windows.Forms.Label();
		this.txtShortCut = new System.Windows.Forms.TextBox();
		this.label6 = new System.Windows.Forms.Label();
		this.cbIsAutoLoad = new System.Windows.Forms.CheckBox();
		this.label7 = new System.Windows.Forms.Label();
		this.cbMessages = new System.Windows.Forms.ComboBox();
		this.btnSelectMessage = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(28, 80);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(29, 12);
		this.label2.TabIndex = 1;
		this.label2.Text = "文本";
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(28, 112);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(29, 12);
		this.label3.TabIndex = 2;
		this.label3.Text = "图标";
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(28, 18);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(29, 12);
		this.label4.TabIndex = 3;
		this.label4.Text = "父级";
		this.lblParent.AutoSize = true;
		this.lblParent.Location = new System.Drawing.Point(88, 18);
		this.lblParent.Name = "lblParent";
		this.lblParent.Size = new System.Drawing.Size(0, 12);
		this.lblParent.TabIndex = 4;
		this.txtNodeText.Location = new System.Drawing.Point(88, 77);
		this.txtNodeText.Name = "txtNodeText";
		this.txtNodeText.Size = new System.Drawing.Size(242, 21);
		this.txtNodeText.TabIndex = 5;
		this.txtImg.Location = new System.Drawing.Point(88, 106);
		this.txtImg.Name = "txtImg";
		this.txtImg.Size = new System.Drawing.Size(242, 21);
		this.txtImg.TabIndex = 6;
		this.btnDialog.Location = new System.Drawing.Point(336, 106);
		this.btnDialog.Name = "btnDialog";
		this.btnDialog.Size = new System.Drawing.Size(43, 23);
		this.btnDialog.TabIndex = 7;
		this.btnDialog.Text = "...";
		this.btnDialog.UseVisualStyleBackColor = true;
		this.btnDialog.Click += new System.EventHandler(btnDialog_Click);
		this.btnOK.Location = new System.Drawing.Point(257, 195);
		this.btnOK.Name = "btnOK";
		this.btnOK.Size = new System.Drawing.Size(75, 23);
		this.btnOK.TabIndex = 8;
		this.btnOK.Text = "确定(&O)";
		this.btnOK.UseVisualStyleBackColor = true;
		this.btnOK.Click += new System.EventHandler(btnOK_Click);
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new System.Drawing.Point(338, 195);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(75, 23);
		this.btnCancel.TabIndex = 9;
		this.btnCancel.Text = "取消(&C)";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(28, 172);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(53, 12);
		this.label1.TabIndex = 10;
		this.label1.Text = "打开方式";
		this.cbShowType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbShowType.FormattingEnabled = true;
		this.cbShowType.Items.AddRange(new object[5] { "文档", "窗体", "对话框", "多屏显示", "浮动窗口" });
		this.cbShowType.Location = new System.Drawing.Point(89, 167);
		this.cbShowType.Name = "cbShowType";
		this.cbShowType.Size = new System.Drawing.Size(242, 20);
		this.cbShowType.TabIndex = 11;
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(28, 141);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(41, 12);
		this.label5.TabIndex = 12;
		this.label5.Text = "快捷键";
		this.txtShortCut.Location = new System.Drawing.Point(88, 135);
		this.txtShortCut.Name = "txtShortCut";
		this.txtShortCut.Size = new System.Drawing.Size(242, 21);
		this.txtShortCut.TabIndex = 13;
		this.label6.AutoSize = true;
		this.label6.Location = new System.Drawing.Point(336, 141);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(95, 12);
		this.label6.TabIndex = 14;
		this.label6.Text = "示例：Control|O";
		this.cbIsAutoLoad.AutoSize = true;
		this.cbIsAutoLoad.Location = new System.Drawing.Point(338, 169);
		this.cbIsAutoLoad.Name = "cbIsAutoLoad";
		this.cbIsAutoLoad.Size = new System.Drawing.Size(72, 16);
		this.cbIsAutoLoad.TabIndex = 15;
		this.cbIsAutoLoad.Text = "自动加载";
		this.cbIsAutoLoad.UseVisualStyleBackColor = true;
		this.label7.AutoSize = true;
		this.label7.Location = new System.Drawing.Point(28, 49);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(41, 12);
		this.label7.TabIndex = 16;
		this.label7.Text = "国际化";
		this.cbMessages.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbMessages.FormattingEnabled = true;
		this.cbMessages.Location = new System.Drawing.Point(88, 46);
		this.cbMessages.Name = "cbMessages";
		this.cbMessages.Size = new System.Drawing.Size(242, 20);
		this.cbMessages.TabIndex = 17;
		this.btnSelectMessage.Location = new System.Drawing.Point(335, 46);
		this.btnSelectMessage.Name = "btnSelectMessage";
		this.btnSelectMessage.Size = new System.Drawing.Size(44, 23);
		this.btnSelectMessage.TabIndex = 18;
		this.btnSelectMessage.Text = "...";
		this.btnSelectMessage.UseVisualStyleBackColor = true;
		this.btnSelectMessage.Click += new System.EventHandler(btnSelectMessage_Click);
		base.AcceptButton = this.btnOK;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new System.Drawing.Size(439, 249);
		base.Controls.Add(this.btnSelectMessage);
		base.Controls.Add(this.cbMessages);
		base.Controls.Add(this.label7);
		base.Controls.Add(this.cbIsAutoLoad);
		base.Controls.Add(this.label6);
		base.Controls.Add(this.txtShortCut);
		base.Controls.Add(this.label5);
		base.Controls.Add(this.cbShowType);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnOK);
		base.Controls.Add(this.btnDialog);
		base.Controls.Add(this.txtImg);
		base.Controls.Add(this.txtNodeText);
		base.Controls.Add(this.lblParent);
		base.Controls.Add(this.label4);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.label2);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "FrmRunConfigMenuItem";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
