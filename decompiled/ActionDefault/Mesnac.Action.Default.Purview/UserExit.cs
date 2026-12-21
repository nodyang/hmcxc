using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;
using Mesnac.Gui.Run.Global;
using Mesnac.Gui.Workbench;
using Mesnac.PlugIn.View;

namespace Mesnac.Action.Default.Purview;

public class UserExit : DatabaseAction, IAction
{
	private static bool _isFirstRun = true;

	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		UserExitRefresh();
	}

	private static void UserExitRefresh()
	{
		DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
		if (dbHelper == null)
		{
			LoggingService<UserExit>.Error((object)"获取数据连接失败，请检查数据库连接字符串是否正确!");
			throw new Exception(LanguageHelper.DataBaseConnectError);
		}
		StringBuilder stringBuilder = new StringBuilder();
		dbHelper.ClearParameter();
		dbHelper.CommandType = CommandType.Text;
		dbHelper.CommandText = "SELECT GUID,SeqIndex,UserName,RealName,RoleGUID FROM BasUser WHERE UserName = '游客'";
		DataTable dataTable = dbHelper.ToDataTable();
		if (dataTable == null || dataTable.Rows.Count < 1)
		{
			string text = "无游客账户,请添加.";
			MessageBox.Show(text);
		}
		else
		{
			UserInfo.Instance.UserGUID = DataProcessor.RowValue(dataTable.Rows[0], "GUID", string.Empty);
			UserInfo.Instance.SeqIndex = DataProcessor.RowValue(dataTable.Rows[0], "SeqIndex", 0);
			UserInfo.Instance.UserName = DataProcessor.RowValue(dataTable.Rows[0], "UserName", string.Empty);
			UserInfo.Instance.RealName = DataProcessor.RowValue(dataTable.Rows[0], "RealName", string.Empty);
			UserInfo.Instance.RoleGUID = DataProcessor.RowValue(dataTable.Rows[0], "RoleGUID", string.Empty);
			UserInfo.Instance.LoginTime = DateTime.Now;
		}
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
		foreach (string text2 in array3)
		{
			IViewContent val = WorkbenchSingleton.Workbench.ViewContentDic[text2];
			PropertyInfo property = ((object)val).GetType().GetProperty("MCPurview");
			bool result = false;
			if (bool.TryParse(property.GetValue(val, null).ToString(), out result) && result)
			{
				WorkbenchSingleton.Workbench.CloseViewByKey(text2, true);
			}
		}
		string text3 = StringParser.Parse(ResourceService.GetString("Mesnac_Basic_UserInfo_CurrUserMsg"));
		text3 += UserInfo.Instance.UserName;
		WorkbenchSingleton.Workbench.SetStatusText(0, $"    {text3}    ");
		WorkbenchSingleton.Workbench.SetStatusBackColor(0, 0, 255, 0);
		AppConfigHandler.Instance.InitCustomerMenuAndToolStrip(WorkbenchSingleton.Workbench.TopMenu, WorkbenchSingleton.Workbench.ToolStrip);
	}
}
