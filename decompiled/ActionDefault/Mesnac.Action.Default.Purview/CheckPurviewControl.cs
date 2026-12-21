using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;
using Mesnac.Controls.Base;

namespace Mesnac.Action.Default.Purview;

public class CheckPurviewControl : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		LoggingService<CheckPurviewControl>.Debug((object)"通用方法——窗体中权限控件的处理");
		if (runtime.Sender == null || !runtime.Sender.GetType().IsSubclassOf(typeof(Form)))
		{
			return;
		}
		object sender = runtime.Sender;
		if (!((IPurviewControl)((sender is IPurviewControl) ? sender : null)).MCPurview || UserInfo.Instance.RoleGUID == "-99")
		{
			return;
		}
		DbHelper val = ((DatabaseAction)this).NewDbHelper((MCDbType)0);
		if (val == null)
		{
			return;
		}
		val.ClearParameter();
		val.CommandType = CommandType.Text;
		string commandText = "SELECT TA.GUID, TA.PermissionItemGUID, TA.PermissionType,tb.formname,formtext,tc.functionname FROM BasRolePermission TA INNER JOIN BasFormFunction TC ON TA.PermissionItemGUID=TC.GUID AND TA.PermissionType=TC.FunctionType left join BasForm TB on tc.FormGUID=tb.GUID WHERE TC.DeleteFlag='0' AND TC.DeleteFlag='0' AND TA.RoleGUID=@RoleGUID;";
		val.AddParameter("@RoleGUID", (object)UserInfo.Instance.RoleGUID);
		val.CommandText = commandText;
		DataTable dataTable = val.ToDataTable();
		string arg = string.Empty;
		if (((BaseAction)this).GetThisOwer() is Form)
		{
			arg = (((BaseAction)this).GetThisOwer() as Form).Name;
		}
		List<IPurviewControl> allMCPurviewControls = ((BaseAction)this).GetAllMCPurviewControls();
		foreach (IPurviewControl item in allMCPurviewControls)
		{
			if (item.MCPurview && !((object)item).GetType().IsSubclassOf(typeof(Form)))
			{
				((IBaseControl)item).MCEnabled = false;
				if (dataTable.Select($"formname='{arg}' AND functionname='{(item as Control).Name}'").Length != 0)
				{
					((IBaseControl)item).MCEnabled = true;
				}
			}
		}
		Control thisFormControlById = ((BaseAction)this).GetThisFormControlById("MCtoolStripMenu");
		if (thisFormControlById == null)
		{
			return;
		}
		ToolStrip toolStrip = thisFormControlById as ToolStrip;
		toolStrip.Enabled = true;
		if (toolStrip.Items == null || toolStrip.Items.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < toolStrip.Items.Count; i++)
		{
			toolStrip.Items[i].Enabled = false;
			if (dataTable.Select($"formname='{arg}' AND functionname='{toolStrip.Items[i].Name}'").Length != 0)
			{
				toolStrip.Items[i].Enabled = true;
			}
		}
	}
}
