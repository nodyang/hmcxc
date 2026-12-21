using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ICSharpCode.Core;

namespace Mesnac.Gui.Run.Dialog;

public class FrmNewMessage : Form
{
	private string caption = StringParser.Parse(ResourceService.GetString("Mesnac_Dialog_Caption"));

	private IContainer components = null;

	private GroupBox groupBox1;

	private TextBox txtMsgId;

	private Label label1;

	private Button btnOK;

	private Button btnCancel;

	public string MsgId => txtMsgId.Text;

	public FrmNewMessage()
	{
		InitializeComponent();
		InitUIMethod();
	}

	public void InitUIMethod()
	{
		Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmNewMessage_Text"));
		groupBox1.Text = Text;
		label1.Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmNewMessage_label1_Text"));
		btnOK.Text = StringParser.Parse(ResourceService.GetString("Dialog_Button_OK"));
		btnCancel.Text = StringParser.Parse(ResourceService.GetString("Dialog_Button_Cancel"));
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(txtMsgId.Text))
		{
			string text = StringParser.Parse(ResourceService.GetString("Dialog_FrmNewMessage_Msg_btnOK1"));
			MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
		this.txtMsgId = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.btnOK = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.groupBox1.SuspendLayout();
		base.SuspendLayout();
		this.groupBox1.Controls.Add(this.txtMsgId);
		this.groupBox1.Controls.Add(this.label1);
		this.groupBox1.Location = new System.Drawing.Point(12, 12);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(295, 73);
		this.groupBox1.TabIndex = 4;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "添加资源项";
		this.txtMsgId.Location = new System.Drawing.Point(92, 29);
		this.txtMsgId.Name = "txtMsgId";
		this.txtMsgId.Size = new System.Drawing.Size(182, 21);
		this.txtMsgId.TabIndex = 3;
		this.txtMsgId.Text = "Cus_Msg_";
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(16, 32);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(41, 12);
		this.label1.TabIndex = 2;
		this.label1.Text = "资源ID";
		this.btnOK.Location = new System.Drawing.Point(150, 100);
		this.btnOK.Name = "btnOK";
		this.btnOK.Size = new System.Drawing.Size(75, 23);
		this.btnOK.TabIndex = 2;
		this.btnOK.Text = "确定(&O)";
		this.btnOK.UseVisualStyleBackColor = true;
		this.btnOK.Click += new System.EventHandler(btnOK_Click);
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new System.Drawing.Point(232, 99);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(75, 23);
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Text = "取消(&C)";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		base.AcceptButton = this.btnOK;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new System.Drawing.Size(334, 142);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnOK);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "FrmNewMessage";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "添加资源项";
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		base.ResumeLayout(false);
	}
}
