using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ICSharpCode.Core;

namespace Mesnac.Gui.Run.Dialog;

public class FrmMoveChild : Form
{
	private string caption = StringParser.Parse(ResourceService.GetString("Mesnac_Dialog_Caption"));

	private TreeNode[] _nodeList = null;

	private IContainer components = null;

	private Label label1;

	private ComboBox cmbNodeList;

	private Button btnOk;

	private Button btnCancel;

	public TreeNode CurrentNode => cmbNodeList.SelectedItem as TreeNode;

	public FrmMoveChild()
	{
		InitializeComponent();
		InitUI();
	}

	public FrmMoveChild(TreeNode[] nodeList)
	{
		InitializeComponent();
		_nodeList = nodeList;
		InitUI();
	}

	private void InitUI()
	{
		Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmMoveChild_Text"));
		btnOk.Text = StringParser.Parse(ResourceService.GetString("Dialog_Button_OK"));
		btnCancel.Text = StringParser.Parse(ResourceService.GetString("Dialog_Button_Cancel"));
		label1.Text = StringParser.Parse(ResourceService.GetString("Dialog_FrmMoveChild_label1_Text"));
	}

	private void FrmMoveChild_Load(object sender, EventArgs e)
	{
		if (_nodeList != null)
		{
			TreeNode[] nodeList = _nodeList;
			foreach (TreeNode item in nodeList)
			{
				cmbNodeList.Items.Add(item);
			}
		}
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		if (cmbNodeList.SelectedIndex == -1)
		{
			string text = StringParser.Parse(ResourceService.GetString("Dialog_FrmMoveChild_Msg_btnOk"));
			MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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
		this.label1 = new System.Windows.Forms.Label();
		this.cmbNodeList = new System.Windows.Forms.ComboBox();
		this.btnOk = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(25, 34);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(41, 12);
		this.label1.TabIndex = 0;
		this.label1.Text = "移至：";
		this.cmbNodeList.FormattingEnabled = true;
		this.cmbNodeList.Location = new System.Drawing.Point(72, 31);
		this.cmbNodeList.Name = "cmbNodeList";
		this.cmbNodeList.Size = new System.Drawing.Size(174, 20);
		this.cmbNodeList.TabIndex = 1;
		this.btnOk.Location = new System.Drawing.Point(90, 69);
		this.btnOk.Name = "btnOk";
		this.btnOk.Size = new System.Drawing.Size(75, 23);
		this.btnOk.TabIndex = 2;
		this.btnOk.Text = "确定";
		this.btnOk.UseVisualStyleBackColor = true;
		this.btnOk.Click += new System.EventHandler(btnOk_Click);
		this.btnCancel.Location = new System.Drawing.Point(171, 69);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(75, 23);
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Text = "取消";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(275, 117);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnOk);
		base.Controls.Add(this.cmbNodeList);
		base.Controls.Add(this.label1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "FrmMoveChild";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "节点变级操作";
		base.Load += new System.EventHandler(FrmMoveChild_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
