using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;
using Mesnac.Controls.Base;
using Mesnac.Controls.Default;
using Mesnac.Gui.Common;
using Mesnac.PlugIn.View;

namespace Mesnac.Action.Default.Purview.BasUser;

public class InitFormAction : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		LoggingService<InitFormAction>.Debug((object)"用户信息-窗体初始化...");
		DbMCControl val = ((DatabaseAction)this).GetDbMCControlByKey((MCDbType)0, "BasUser").FirstOrDefault();
		if (val == null || !(val.BaseControl is DataGridView))
		{
			LoggingService<InitFormAction>.Warn((object)"{用户信息-窗体初始化} 缺少datagridview控件...");
			runtime.IsReturn = false;
			return;
		}
		List<IBaseControl> allMCControls = ((BaseAction)this).GetAllMCControls();
		foreach (IBaseControl item in allMCControls)
		{
			if (((object)item).GetType().Name == "FrmRunTemplate")
			{
				FrmRunTemplate val2 = (FrmRunTemplate)(object)((item is FrmRunTemplate) ? item : null);
				if (((Control)(object)val2).Name == "FrmBasUser")
				{
					((DefaultViewContent)val2).TitleName = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_FrmBasUser"));
				}
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("User_Select".ToLower()))
			{
				Button button = item as Button;
				button.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Select"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("User_Add".ToLower()))
			{
				Button button2 = item as Button;
				button2.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Add"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("User_M".ToLower()))
			{
				Button button3 = item as Button;
				button3.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_M"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("User_Last".ToLower()))
			{
				Button button4 = item as Button;
				button4.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Last"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("User_Next".ToLower()))
			{
				Button button5 = item as Button;
				button5.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Next"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("User_First".ToLower()))
			{
				Button button6 = item as Button;
				button6.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_First"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("User_Final".ToLower()))
			{
				Button button7 = item as Button;
				button7.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Final"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("User_Fresh".ToLower()))
			{
				Button button8 = item as Button;
				button8.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Fresh"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("User_Del".ToLower()))
			{
				Button button9 = item as Button;
				button9.Text = StringParser.Parse(ResourceService.GetString("Frm_DeleteBtn"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("User_Serial".ToLower()))
			{
				Label label = item as Label;
				label.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Serial"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("User_Account".ToLower()))
			{
				Label label2 = item as Label;
				label2.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_User_Account"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("User_Role".ToLower()))
			{
				Label label3 = item as Label;
				label3.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_User_Role"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("User_Name".ToLower()))
			{
				Label label4 = item as Label;
				label4.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_User_Name"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("User_Password".ToLower()))
			{
				Label label5 = item as Label;
				label5.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_User_Password"));
			}
		}
		IBaseControl baseControl = val.BaseControl;
		MCDataGridView val3 = (MCDataGridView)(object)((baseControl is MCDataGridView) ? baseControl : null);
		((DataGridView)(object)val3).ColumnHeadersDefaultCellStyle.Font = new Font("微软雅黑", 10f, FontStyle.Bold);
		((DataGridView)(object)val3).ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
		((DataGridView)(object)val3).RowTemplate.Height = 26;
		for (int i = 0; i < val3.DgvColumn.Count; i++)
		{
			DataGridViewColumns val4 = val3.DgvColumn[i];
			if (val4.FiledData == "SeqIndex")
			{
				val4.DisplayName = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Serial"));
			}
			else if (val4.FiledData == "UserName")
			{
				val4.DisplayName = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_User_Account"));
			}
			else if (val4.FiledData == "RoleName")
			{
				val4.DisplayName = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_User_Role"));
			}
			else if (val4.FiledData == "RealName")
			{
				val4.DisplayName = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_User_Name"));
			}
		}
		DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
		dbHelper.ClearParameter();
		StringBuilder stringBuilder = new StringBuilder("SELECT TA.*,TB.RoleName FROM BasUser TA LEFT JOIN BasRole TB ON TA.RoleGUID=TB.GUID ORDER BY TA.SeqIndex");
		dbHelper.CommandText = stringBuilder.ToString();
		dbHelper.CommandType = CommandType.Text;
		DataTable bindDataSource = dbHelper.ToDataTable();
		val.BaseControl.BindDataSource = bindDataSource;
	}
}
