using System.Threading;
using ICSharpCode.Core;
using Mesnac.Basic;
using Mesnac.Gui.Common;
using Mesnac.Gui.Run.Global;
using Mesnac.Gui.Workbench;

namespace Mesnac.Gui.Run.ViewContent;

public class EnglishCommand : AbstractCommand
{
	public override void Run()
	{
		if (Thread.CurrentThread.CurrentUICulture == null || Thread.CurrentThread.CurrentUICulture.Name != "en-US")
		{
			LanguageHelper.SetCurrentCultureInfo("en-US");
			RunEngine.Instance.CloseAllForms();
			WorkbenchSingleton.Workbench.CloseAllViews();
			AppConfigHandler.Instance.InitCustomerMenuAndToolStrip(WorkbenchSingleton.Workbench.TopMenu, WorkbenchSingleton.Workbench.ToolStrip);
		}
	}
}
