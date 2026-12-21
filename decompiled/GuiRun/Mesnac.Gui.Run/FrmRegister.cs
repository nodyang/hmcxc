using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;
using Mesnac.Basic;

namespace Mesnac.Gui.Run;

public class FrmRegister : Form
{
	private IContainer components = null;

	private GroupBox groupBox1;

	private Button btnReg;

	private TextBox txtSerial;

	private Label label1;

	private LinkLabel linkLabel1;

	private Label label2;

	private Label label3;

	private Button btnCancel;

	private TextBox txtMachineNum;

	private Label label4;

	private TextBox txtCumName;

	private Label label6;

	private TextBox txtProCode;

	private Label label5;

	private TextBox txtEquipCode;

	private Label label7;

	public string SerialID => txtSerial.Text;

	public FrmRegister()
	{
		InitializeComponent();
	}

	private void btnReg_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(txtProCode.Text))
		{
			MessageBox.Show("项目编号不能为空!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (string.IsNullOrEmpty(txtCumName.Text))
		{
			MessageBox.Show("客户名称不能为空!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (string.IsNullOrEmpty(txtEquipCode.Text))
		{
			MessageBox.Show("机台号不能为空!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (string.IsNullOrEmpty(txtSerial.Text))
		{
			MessageBox.Show("授权号不能为空!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		string regCode = Register.GetRegCode();
		string[] array = txtSerial.Text.Trim().Split('-');
		string text = null;
		string strValue = null;
		if (array != null && array.Length > 1)
		{
			text = array[0];
			strValue = array[1];
		}
		else
		{
			if (array == null || array.Length != 1)
			{
				MessageBox.Show("您的授权号不正确，请联系技术支持服务商获取正确的授权号!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			text = array[0];
		}
		if (regCode != text)
		{
			MessageBox.Show("您的授权号不正确，请联系技术支持服务商获取正确的授权号!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		bool flag = Register.SetRegEditData("MCRun", text);
		bool flag2 = Register.SetRegEditData("RegistrationTime", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss"));
		bool flag3 = Register.SetRegEditData("LimitDays", strValue);
		ProInfoW();
		RunSchema.Instance.UpdateNodeValueToRunSchema("EquipCode", txtEquipCode.Text);
		if (flag)
		{
			MessageBox.Show("恭喜,软件成功授权!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			base.DialogResult = DialogResult.OK;
		}
		else
		{
			MessageBox.Show("软件授权失败,请联系技术支持服务商!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			base.DialogResult = DialogResult.Cancel;
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
	}

	private void FrmRegister_Load(object sender, EventArgs e)
	{
		txtMachineNum.Text = Register.GetCpuId() + Register.GetMainHardDiskId();
	}

	public void ProInfoW()
	{
		string filename = Application.StartupPath + "\\Data\\SysConfig\\About.xml";
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(filename);
		if (xmlDocument.SelectSingleNode("Config/Product/ProCode") is XmlElement xmlElement)
		{
			xmlElement.InnerText = txtProCode.Text;
		}
		if (xmlDocument.SelectSingleNode("Config/Product/CustomName") is XmlElement xmlElement2)
		{
			xmlElement2.InnerText = txtCumName.Text;
		}
		xmlDocument.Save(filename);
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
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnReg = new System.Windows.Forms.Button();
		this.txtMachineNum = new System.Windows.Forms.TextBox();
		this.label4 = new System.Windows.Forms.Label();
		this.txtCumName = new System.Windows.Forms.TextBox();
		this.label6 = new System.Windows.Forms.Label();
		this.txtProCode = new System.Windows.Forms.TextBox();
		this.label5 = new System.Windows.Forms.Label();
		this.txtSerial = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.linkLabel1 = new System.Windows.Forms.LinkLabel();
		this.label2 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.txtEquipCode = new System.Windows.Forms.TextBox();
		this.groupBox1.SuspendLayout();
		base.SuspendLayout();
		this.groupBox1.Controls.Add(this.btnCancel);
		this.groupBox1.Controls.Add(this.btnReg);
		this.groupBox1.Controls.Add(this.txtMachineNum);
		this.groupBox1.Controls.Add(this.label4);
		this.groupBox1.Controls.Add(this.txtEquipCode);
		this.groupBox1.Controls.Add(this.label7);
		this.groupBox1.Controls.Add(this.txtCumName);
		this.groupBox1.Controls.Add(this.label6);
		this.groupBox1.Controls.Add(this.txtProCode);
		this.groupBox1.Controls.Add(this.label5);
		this.groupBox1.Controls.Add(this.txtSerial);
		this.groupBox1.Controls.Add(this.label1);
		this.groupBox1.Location = new System.Drawing.Point(14, 17);
		this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.groupBox1.Size = new System.Drawing.Size(475, 314);
		this.groupBox1.TabIndex = 0;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "请输入软件授权号";
		this.btnCancel.Location = new System.Drawing.Point(373, 273);
		this.btnCancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(87, 33);
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Text = "取消(&C)";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.btnReg.Location = new System.Drawing.Point(283, 273);
		this.btnReg.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.btnReg.Name = "btnReg";
		this.btnReg.Size = new System.Drawing.Size(87, 33);
		this.btnReg.TabIndex = 2;
		this.btnReg.Text = "注册(&R)";
		this.btnReg.UseVisualStyleBackColor = true;
		this.btnReg.Click += new System.EventHandler(btnReg_Click);
		this.txtMachineNum.Location = new System.Drawing.Point(117, 49);
		this.txtMachineNum.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtMachineNum.Name = "txtMachineNum";
		this.txtMachineNum.ReadOnly = true;
		this.txtMachineNum.Size = new System.Drawing.Size(340, 23);
		this.txtMachineNum.TabIndex = 1;
		this.label4.Location = new System.Drawing.Point(10, 45);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(100, 28);
		this.label4.TabIndex = 0;
		this.label4.Text = "机器码：";
		this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.txtCumName.Location = new System.Drawing.Point(117, 178);
		this.txtCumName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtCumName.Name = "txtCumName";
		this.txtCumName.Size = new System.Drawing.Size(340, 23);
		this.txtCumName.TabIndex = 1;
		this.label6.Location = new System.Drawing.Point(10, 174);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(100, 28);
		this.label6.TabIndex = 0;
		this.label6.Text = "客户名称：";
		this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.txtProCode.Location = new System.Drawing.Point(117, 135);
		this.txtProCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtProCode.Name = "txtProCode";
		this.txtProCode.Size = new System.Drawing.Size(340, 23);
		this.txtProCode.TabIndex = 1;
		this.label5.Location = new System.Drawing.Point(10, 131);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(100, 28);
		this.label5.TabIndex = 0;
		this.label5.Text = "项目编号：";
		this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.txtSerial.Location = new System.Drawing.Point(117, 92);
		this.txtSerial.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSerial.Name = "txtSerial";
		this.txtSerial.Size = new System.Drawing.Size(340, 23);
		this.txtSerial.TabIndex = 1;
		this.label1.Location = new System.Drawing.Point(10, 88);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(100, 28);
		this.label1.TabIndex = 0;
		this.label1.Text = "授权号：";
		this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.linkLabel1.AutoSize = true;
		this.linkLabel1.Location = new System.Drawing.Point(357, 335);
		this.linkLabel1.Name = "linkLabel1";
		this.linkLabel1.Size = new System.Drawing.Size(146, 17);
		this.linkLabel1.TabIndex = 1;
		this.linkLabel1.TabStop = true;
		this.linkLabel1.Text = "http://www.mesnac.com";
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(12, 335);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(68, 17);
		this.label2.TabIndex = 2;
		this.label2.Text = "技术支持：";
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(81, 335);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(104, 17);
		this.label3.TabIndex = 3;
		this.label3.Text = "软控股份有限公司";
		this.label7.Location = new System.Drawing.Point(10, 217);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(100, 28);
		this.label7.TabIndex = 0;
		this.label7.Text = "机台号：";
		this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.txtEquipCode.Location = new System.Drawing.Point(117, 221);
		this.txtEquipCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtEquipCode.Name = "txtEquipCode";
		this.txtEquipCode.Size = new System.Drawing.Size(100, 23);
		this.txtEquipCode.TabIndex = 1;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 17f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(507, 361);
		base.ControlBox = false;
		base.Controls.Add(this.label3);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.linkLabel1);
		base.Controls.Add(this.groupBox1);
		this.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "FrmRegister";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "软件授权";
		base.Load += new System.EventHandler(FrmRegister_Load);
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
