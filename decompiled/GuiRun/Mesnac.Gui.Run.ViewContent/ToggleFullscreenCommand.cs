using ICSharpCode.Core;
using Mesnac.Gui.Workbench;

namespace Mesnac.Gui.Run.ViewContent;

public class ToggleFullscreenCommand : AbstractCommand
{
	public override void Run()
	{
		WorkbenchSingleton.Workbench.FullScreen = !WorkbenchSingleton.Workbench.FullScreen;
	}
}
