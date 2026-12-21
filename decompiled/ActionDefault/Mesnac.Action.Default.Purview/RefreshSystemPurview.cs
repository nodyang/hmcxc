using System;
using System.Collections.Generic;
using System.Reflection;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Gui.Run.Global;
using Mesnac.Gui.Workbench;
using Mesnac.PlugIn.View;

namespace Mesnac.Action.Default.Purview;

public class RefreshSystemPurview : DatabaseAction, IAction
{
	private static bool _isFirstRun = true;

	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		if (_isFirstRun)
		{
			UserInfo.Instance.OnReLogin += Instance_OnReLogin;
			_isFirstRun = false;
		}
		DoRefresh();
	}

	private void Instance_OnReLogin(object sender, EventArgs e)
	{
		DoRefresh();
	}

	private static void DoRefresh()
	{
		IViewContent[] array = WorkbenchSingleton.Workbench.ViewContentCollection.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				array[i].IsRealClose = false;
				WorkbenchSingleton.Workbench.CloseView(array[i]);
			}
		}
		List<string> purviewList = UserInfo.Instance.PurviewList;
		string[] array2 = new string[WorkbenchSingleton.Workbench.ViewContentDic.Keys.Count];
		WorkbenchSingleton.Workbench.ViewContentDic.Keys.CopyTo(array2, 0);
		string[] array3 = array2;
		foreach (string text in array3)
		{
			IViewContent val = WorkbenchSingleton.Workbench.ViewContentDic[text];
			PropertyInfo property = ((object)val).GetType().GetProperty("MCPurview");
			bool result = false;
			if (bool.TryParse(property.GetValue(val, null).ToString(), out result) && result)
			{
				WorkbenchSingleton.Workbench.CloseViewByKey(text, true);
			}
		}
		AppConfigHandler.Instance.InitCustomerMenuAndToolStrip(WorkbenchSingleton.Workbench.TopMenu, WorkbenchSingleton.Workbench.ToolStrip);
	}
}
