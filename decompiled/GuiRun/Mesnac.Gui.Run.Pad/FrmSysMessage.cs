using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Mesnac.PlugIn.Pad;

namespace Mesnac.Gui.Run.Pad;

public class FrmSysMessage : DefaultPadContent
{
	private IContainer components = null;

	public FrmSysMessage()
	{
		InitializeComponent();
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
		base.SuspendLayout();
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(1067, 610);
		base.Name = "FrmSysMessage";
		this.Text = "FrmSysMessage";
		base.ResumeLayout(false);
	}
}
