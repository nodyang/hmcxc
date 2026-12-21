using System;
using ICSharpCode.Core;
using Mesnac.Gui.Workbench;
using Mesnac.PlugIn.View;

namespace Mesnac.Gui.Run.ViewContent;

public class ReleaseResourceCommand : AbstractCommand
{
	public override void Run()
	{
		string[] array = new string[WorkbenchSingleton.Workbench.ViewContentDic.Keys.Count];
		WorkbenchSingleton.Workbench.ViewContentDic.Keys.CopyTo(array, 0);
		string[] array2 = array;
		foreach (string key in array2)
		{
			IViewContent viewContent = WorkbenchSingleton.Workbench.ViewContentDic[key];
			WorkbenchSingleton.Workbench.ViewContentDic.Remove(key);
			IWorkbenchWindow workbenchWindow = viewContent.MyOwner as IWorkbenchWindow;
			workbenchWindow.CloseWindow(isRealClose: true);
		}
		GC.Collect();
		LoggingService<ReleaseResourceCommand>.Debug("垃圾回收执行...");
		LoggingService<ReleaseResourceCommand>.Debug("当前组态工程ViewContent数量：" + WorkbenchSingleton.Workbench.ViewContentDic.Count);
	}

	public void Release(object obj)
	{
		string[] array = new string[WorkbenchSingleton.Workbench.ViewContentDic.Keys.Count];
		WorkbenchSingleton.Workbench.ViewContentDic.Keys.CopyTo(array, 0);
		string[] array2 = array;
		foreach (string key in array2)
		{
			IViewContent viewContent = WorkbenchSingleton.Workbench.ViewContentDic[key];
			WorkbenchSingleton.Workbench.ViewContentDic.Remove(key);
			IWorkbenchWindow workbenchWindow = viewContent.MyOwner as IWorkbenchWindow;
			viewContent.IsRealClose = true;
			viewContent.Dispose();
			workbenchWindow.CloseWindow(isRealClose: true);
		}
		GC.Collect();
		LoggingService<ReleaseResourceCommand>.Debug("垃圾回收执行...");
		LoggingService<ReleaseResourceCommand>.Debug("当前组态工程ViewContent数量：" + WorkbenchSingleton.Workbench.ViewContentDic.Count);
	}
}
