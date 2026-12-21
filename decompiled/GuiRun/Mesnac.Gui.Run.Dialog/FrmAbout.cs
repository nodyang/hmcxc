using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using ICSharpCode.Core;
using Mesnac.Basic;
using ThoughtWorks.QRCode.Codec;

namespace Mesnac.Gui.Run.Dialog;

public class FrmAbout : Form
{
	private IContainer components = null;

	private Panel panel1;

	private PictureBox pictureBox1;

	private Label label1;

	private Label label2;

	private Label label8;

	private Label label3;

	private Label label9;

	private Panel panel2;

	private Label label5;

	private Label label7;

	private LinkLabel linkLabel1;

	private Label label4;

	private Panel panel3;

	private PictureBox pictureBox2;

	private RichTextBox richTextBox1;

	public FrmAbout()
	{
		InitializeComponent();
	}

	public void InitUIMethod()
	{
		Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmAbout_Text"));
	}

	private void FrmAbout_Load(object sender, EventArgs e)
	{
		InitUIMethod();
		string filename = Application.StartupPath + "\\Data\\SysConfig\\About.xml";
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(filename);
		XmlElement documentElement = xmlDocument.DocumentElement;
		string innerText = documentElement.SelectSingleNode("Product /Name").InnerText;
		string innerText2 = documentElement.SelectSingleNode("Product/Version").InnerText;
		string innerText3 = documentElement.SelectSingleNode("Product/PublishDate").InnerText;
		string innerText4 = documentElement.SelectSingleNode("Product/CopyRight").InnerText;
		string innerText5 = documentElement.SelectSingleNode("Product/SID").InnerText;
		string innerText6 = documentElement.SelectSingleNode("Product/URL").InnerText;
		string innerText7 = documentElement.SelectSingleNode("Product/Warning").InnerText;
		string innerText8 = documentElement.SelectSingleNode("Project/Name").InnerText;
		string innerText9 = documentElement.SelectSingleNode("Product/PLCVersion").InnerText;
		string innerText10 = documentElement.SelectSingleNode("Product/PlCVersionState").InnerText;
		string innerText11 = documentElement.SelectSingleNode("Product/UpdateContent").InnerText;
		if (!string.IsNullOrEmpty(innerText10))
		{
			int num = Convert.ToInt32(innerText10);
			if (num == 1)
			{
				label9.BackColor = SystemColors.Control;
			}
			else
			{
				label9.BackColor = Color.Red;
			}
		}
		label1.Text = innerText;
		label2.Text = innerText2;
		label3.Text = innerText3;
		label4.Text = innerText4;
		label5.Text = innerText5;
		label7.Text = innerText7;
		label8.Text = innerText8;
		label9.Text = innerText9;
		linkLabel1.Text = innerText6;
		richTextBox1.Text = innerText11;
		string innerText12 = documentElement.SelectSingleNode("Product/ProCode").InnerText;
		string configValue = RunSchema.Instance.GetConfigValue("EquipCode", "01");
		string innerText13 = documentElement.SelectSingleNode("Product/CustomName").InnerText;
		string text = innerText2.Split(':')[1];
		string content = innerText12 + "|" + text + "|" + configValue + "|" + innerText13;
		QRCodeEncoder qRCodeEncoder = new QRCodeEncoder();
		qRCodeEncoder.QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.BYTE;
		qRCodeEncoder.QRCodeScale = 6;
		qRCodeEncoder.QRCodeVersion = 0;
		qRCodeEncoder.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.M;
		qRCodeEncoder.QRCodeBackgroundColor = Color.White;
		qRCodeEncoder.QRCodeForegroundColor = Color.Black;
		Bitmap backgroundImage = qRCodeEncoder.Encode(content, Encoding.UTF8);
		pictureBox2.BackgroundImage = backgroundImage;
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.OK;
	}

	private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		linkLabel1.LinkVisited = true;
		Process.Start("http://www.mesnac.com/");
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
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.label9 = new System.Windows.Forms.Label();
		this.panel2 = new System.Windows.Forms.Panel();
		this.label5 = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.linkLabel1 = new System.Windows.Forms.LinkLabel();
		this.label4 = new System.Windows.Forms.Label();
		this.panel3 = new System.Windows.Forms.Panel();
		this.pictureBox2 = new System.Windows.Forms.PictureBox();
		this.richTextBox1 = new System.Windows.Forms.RichTextBox();
		this.panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		this.panel2.SuspendLayout();
		this.panel3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).BeginInit();
		base.SuspendLayout();
		this.panel1.BackColor = System.Drawing.Color.White;
		this.panel1.Controls.Add(this.pictureBox1);
		this.panel1.Controls.Add(this.label1);
		this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
		this.panel1.Location = new System.Drawing.Point(0, 0);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(784, 120);
		this.panel1.TabIndex = 13;
		this.pictureBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.pictureBox1.Image = Mesnac.Gui.Run.GuiRunResource.Aboutlogo;
		this.pictureBox1.Location = new System.Drawing.Point(601, 3);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(180, 30);
		this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.pictureBox1.TabIndex = 13;
		this.pictureBox1.TabStop = false;
		this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.label1.Font = new System.Drawing.Font("微软雅黑", 36f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.label1.Location = new System.Drawing.Point(0, 0);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(784, 120);
		this.label1.TabIndex = 12;
		this.label1.Text = "label1";
		this.label1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
		this.label2.Dock = System.Windows.Forms.DockStyle.Top;
		this.label2.Location = new System.Drawing.Point(0, 120);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(784, 30);
		this.label2.TabIndex = 18;
		this.label2.Text = "label2";
		this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label8.Dock = System.Windows.Forms.DockStyle.Top;
		this.label8.Location = new System.Drawing.Point(0, 150);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(784, 30);
		this.label8.TabIndex = 19;
		this.label8.Text = "label8";
		this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label3.Dock = System.Windows.Forms.DockStyle.Top;
		this.label3.Location = new System.Drawing.Point(0, 180);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(784, 30);
		this.label3.TabIndex = 20;
		this.label3.Text = "label3";
		this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label9.BackColor = System.Drawing.SystemColors.Control;
		this.label9.Dock = System.Windows.Forms.DockStyle.Top;
		this.label9.Location = new System.Drawing.Point(0, 210);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(784, 30);
		this.label9.TabIndex = 21;
		this.label9.Text = "label9";
		this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.panel2.Controls.Add(this.label5);
		this.panel2.Controls.Add(this.label7);
		this.panel2.Controls.Add(this.linkLabel1);
		this.panel2.Controls.Add(this.label4);
		this.panel2.Controls.Add(this.panel3);
		this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.panel2.Location = new System.Drawing.Point(0, 371);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(784, 190);
		this.panel2.TabIndex = 23;
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(12, 46);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(43, 17);
		this.label5.TabIndex = 25;
		this.label5.Text = "label5";
		this.label5.Visible = false;
		this.label7.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.label7.Location = new System.Drawing.Point(0, 63);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(584, 75);
		this.label7.TabIndex = 24;
		this.label7.Text = "label7";
		this.label7.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
		this.linkLabel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.linkLabel1.Location = new System.Drawing.Point(0, 138);
		this.linkLabel1.Name = "linkLabel1";
		this.linkLabel1.Size = new System.Drawing.Size(584, 26);
		this.linkLabel1.TabIndex = 23;
		this.linkLabel1.TabStop = true;
		this.linkLabel1.Text = "linkLabel1";
		this.label4.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.label4.Location = new System.Drawing.Point(0, 164);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(584, 26);
		this.label4.TabIndex = 20;
		this.label4.Text = "label4";
		this.label4.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
		this.panel3.Controls.Add(this.pictureBox2);
		this.panel3.Dock = System.Windows.Forms.DockStyle.Right;
		this.panel3.Location = new System.Drawing.Point(584, 0);
		this.panel3.Margin = new System.Windows.Forms.Padding(0);
		this.panel3.Name = "panel3";
		this.panel3.Size = new System.Drawing.Size(200, 190);
		this.panel3.TabIndex = 19;
		this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.pictureBox2.Location = new System.Drawing.Point(10, 5);
		this.pictureBox2.Name = "pictureBox2";
		this.pictureBox2.Size = new System.Drawing.Size(180, 180);
		this.pictureBox2.TabIndex = 19;
		this.pictureBox2.TabStop = false;
		this.richTextBox1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.richTextBox1.Location = new System.Drawing.Point(0, 240);
		this.richTextBox1.Name = "richTextBox1";
		this.richTextBox1.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
		this.richTextBox1.Size = new System.Drawing.Size(784, 131);
		this.richTextBox1.TabIndex = 24;
		this.richTextBox1.Text = "";
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 17f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Control;
		base.ClientSize = new System.Drawing.Size(784, 561);
		base.Controls.Add(this.richTextBox1);
		base.Controls.Add(this.label9);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.label8);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.panel1);
		base.Controls.Add(this.panel2);
		this.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "FrmAbout";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "关于";
		base.Load += new System.EventHandler(FrmAbout_Load);
		this.panel1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		this.panel2.ResumeLayout(false);
		this.panel2.PerformLayout();
		this.panel3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).EndInit();
		base.ResumeLayout(false);
	}
}
