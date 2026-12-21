using ICSharpCode.Core;
using Mesnac.Gui.Run.Dialog;

namespace Mesnac.Gui.Run.ViewContent;

public class AboutCommand : AbstractCommand
{
	public override void Run()
	{
		FrmAbout frmAbout = new FrmAbout();
		frmAbout.ShowDialog();
	}
}
