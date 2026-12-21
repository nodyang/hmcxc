using ICSharpCode.Core;
using Mesnac.Gui.Workbench;

namespace Mesnac.Gui.Run.ViewContent;

public class RefreshPlugInCommand : AbstractCommand
{
	public override void Run()
	{
		WorkbenchSingleton.Workbench.RefreshPlugIn();
	}
}
