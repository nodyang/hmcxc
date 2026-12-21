using System;
using System.Linq;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview;

public class SaveInitPurview : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		LoggingService<LoadFunctionPurview>.Debug((object)"保存初始化权限");
		if (!UserInfo.Instance.RoleGUID.Equals("-99"))
		{
			LoggingService<LoadFunctionPurview>.Warn((object)"保存初始化权限 不是开发者账号!");
			return;
		}
		DbMCControl val = ((DatabaseAction)this).GetDbMCControlByKey((MCDbType)0, "BasRole").FirstOrDefault();
		DbMCControl val2 = ((DatabaseAction)this).GetDbMCControlByKey((MCDbType)0, "BasRolePermission").FirstOrDefault();
		if (val == null || !((object)val.BaseControl).GetType().IsSubclassOf(typeof(ListControl)))
		{
			LoggingService<LoadFunctionPurview>.Warn((object)"保存角色权限 缺少角色组合框控件...");
			return;
		}
		if (val2 == null || !((object)val2.BaseControl).GetType().IsSubclassOf(typeof(TreeView)))
		{
			LoggingService<LoadFunctionPurview>.Warn((object)"保存角色权限 缺少权限树形控件...");
			return;
		}
		ListControl listControl = val.BaseControl as ListControl;
		TreeView treeView = val2.BaseControl as TreeView;
		string text = ((listControl.SelectedValue == null) ? string.Empty : listControl.SelectedValue.ToString());
		DbHelper val3 = ((DatabaseAction)this).NewDbHelper(val2.DesignSource);
		if (val3 != null)
		{
			ClearInitPermission(val3);
			SaveInitPermission(val3, treeView.Nodes);
			string text2 = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_SavePurview_msg1"));
			((BaseAction)this).ShowMsg(text2);
		}
	}

	private void ClearInitPermission(DbHelper dbHelper)
	{
		string commandText = "truncate table BasInitPermission";
		dbHelper.CommandText = commandText;
		dbHelper.ClearParameter();
		dbHelper.ExecuteNonQuery();
	}

	private void SaveInitPermission(DbHelper dbHelper, TreeNodeCollection tnc)
	{
		foreach (TreeNode item in tnc)
		{
			if (item.Checked)
			{
				string commandText = "insert into BasInitPermission(GUID,PermissionItemGUID,PermissionType) values(@GUID,@PermissionItemGUID,@PermissionType)";
				dbHelper.CommandText = commandText;
				dbHelper.ClearParameter();
				APurview aPurview = item.Tag as APurview;
				dbHelper.AddParameter("@GUID", (object)Guid.NewGuid().ToString().ToUpper());
				dbHelper.AddParameter("@PermissionItemGUID", (object)aPurview.GUID);
				dbHelper.AddParameter("@PermissionType", (object)aPurview.PurviewType);
				dbHelper.ExecuteNonQuery();
			}
			if (item.Nodes != null)
			{
				SaveInitPermission(dbHelper, item.Nodes);
			}
		}
	}
}
