using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;
using Mesnac.Controls.Base;
using Mesnac.Gui.Common;
using Mesnac.PlugIn.View;

namespace Mesnac.Action.Default.Purview;

public class BindRole : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		LoggingService<BindRole>.Debug((object)"初始化绑定角色下拉列表");
		DbMCControl val = ((DatabaseAction)this).GetDbMCControlByKey((MCDbType)0, "BasRole").FirstOrDefault();
		if (val == null || !((object)val.BaseControl).GetType().IsSubclassOf(typeof(ListControl)))
		{
			LoggingService<BindRole>.Warn((object)"角色信息加载 缺少角色组合框控件...");
			return;
		}
		List<IBaseControl> allMCControls = ((BaseAction)this).GetAllMCControls();
		foreach (IBaseControl item in allMCControls)
		{
			if (((object)item).GetType().Name == "FrmRunTemplate")
			{
				FrmRunTemplate val2 = (FrmRunTemplate)(object)((item is FrmRunTemplate) ? item : null);
				if (((Control)(object)val2).Name == "FrmRolePurview")
				{
					((DefaultViewContent)val2).TitleName = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_PermissionAssignment"));
				}
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("RoleP_SaveIni".ToLower()))
			{
				Button button = item as Button;
				button.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_SaveIni"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("RoleP_SelectAll".ToLower()))
			{
				Button button2 = item as Button;
				button2.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_SelectAll"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("RoleP_CancleAll".ToLower()))
			{
				Button button3 = item as Button;
				button3.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_CancleAll"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("RoleP_Save".ToLower()))
			{
				Button button4 = item as Button;
				button4.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_Save"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("RoleP_Default".ToLower()))
			{
				Button button5 = item as Button;
				button5.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_Default"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("RoleP_SelectDefault".ToLower()))
			{
				Button button6 = item as Button;
				button6.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_SelectDefault"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("RoleP_Reset".ToLower()))
			{
				Button button7 = item as Button;
				button7.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_Reset"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("RoleP_Load".ToLower()))
			{
				Button button8 = item as Button;
				button8.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_Load"));
			}
			if (item.MCKey != null && item.MCKey.ToLower().Contains("RoleP_Role".ToLower()))
			{
				Label label = item as Label;
				label.Text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_BasUser_User_Role"));
			}
		}
		DbHelper val3 = ((DatabaseAction)this).NewDbHelper(val.DesignSource);
		if (val3 != null)
		{
			val3.ClearParameter();
			val3.CommandType = CommandType.Text;
			val3.CommandText = "SELECT * FROM BasRole WHERE DeleteFlag='0' ORDER BY SeqIndex;";
			val.BaseControl.BindDataSource = val3.ToDataTable();
		}
	}
}
