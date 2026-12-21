using ICSharpCode.Core;
using Mesnac.Gui.Workbench;
using Mesnac.PlugIn.View;

namespace Mesnac.Gui.Run.ViewContent;

public class SysConfigCommand : AbstractCommand
{
	public override void Run()
	{
		IViewContent viewContent = null;
		IWorkbenchWindow viewByType = WorkbenchSingleton.Workbench.GetViewByType(typeof(FrmSysConfig));
		viewContent = ((viewByType == null) ? new FrmSysConfig() : viewByType.ViewContent);
		WorkbenchSingleton.Workbench.ShowView(viewContent);
	}
}
