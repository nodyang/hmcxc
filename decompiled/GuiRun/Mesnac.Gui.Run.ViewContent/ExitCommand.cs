using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Gui.Workbench;

namespace Mesnac.Gui.Run.ViewContent;

public class ExitCommand : AbstractCommand
{
	public override void Run()
	{
		string caption = StringParser.Parse(ResourceService.GetString("Mesnac_Dialog_Caption"));
		string text = StringParser.Parse(ResourceService.GetString("Dialog_MessageBox_ExtAsk"));
		DialogResult dialogResult = MessageBox.Show(text, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
		if (dialogResult == DialogResult.Yes)
		{
			WorkbenchSingleton.Workbench.CloseFlag = false;
			(WorkbenchSingleton.Workbench as Form).Close();
			Application.ExitThread();
		}
	}
}
