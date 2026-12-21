using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview;

public class SaveDefaultPurviewAction : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		LoggingService<SaveDefaultPurviewAction>.Debug((object)"把当前选中的权限保存为默认权限");
		DbMCControl val = ((DatabaseAction)this).GetDbMCControlByKey((MCDbType)0, "BasRolePermission").FirstOrDefault();
		if (val == null || !((object)val.BaseControl).GetType().IsSubclassOf(typeof(TreeView)))
		{
			LoggingService<SaveDefaultPurviewAction>.Warn((object)"保存角色权限 缺少权限树形控件...");
		}
		else if (val.BaseControl is TreeView treeView)
		{
			DbHelper val2 = ((DatabaseAction)this).NewDbHelper(val.DesignSource);
			if (val2 != null)
			{
				save(val2, treeView.Nodes);
				string text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_SavePurview_msg1"));
				((BaseAction)this).ShowMsg(text);
			}
		}
	}

	private void save(DbHelper dbhelper, TreeNodeCollection tnc)
	{
		foreach (TreeNode item in tnc)
		{
			if (item.Checked)
			{
				insert(dbhelper, item.Tag as APurview);
			}
			else
			{
				delete(dbhelper, item.Tag as APurview);
			}
			if (item.Nodes != null)
			{
				save(dbhelper, item.Nodes);
			}
		}
	}

	private void insert(DbHelper dbhelper, APurview aPurview)
	{
		if (aPurview == null)
		{
			return;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("IF NOT EXISTS(SELECT * FROM BasDefaultPermission WHERE PermissionItemGUID=@PermissionItemGUID AND PermissionType=@PermissionType)");
			stringBuilder.AppendLine("INSERT INTO BasDefaultPermission(GUID,PermissionItemGUID,PermissionType)");
			stringBuilder.AppendLine("VALUES(NEWID(),@PermissionItemGUID,@PermissionType)");
			dbhelper.ClearParameter();
			dbhelper.CommandType = CommandType.Text;
			dbhelper.CommandText = stringBuilder.ToString();
			dbhelper.AddParameter("@PermissionItemGUID", (object)aPurview.GUID);
			dbhelper.AddParameter("@PermissionType", (object)aPurview.PurviewType);
			dbhelper.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			LoggingService<SaveDefaultPurviewAction>.Error((object)("保存默认权限失败-insert:" + ex.Message), ex);
		}
	}

	private void delete(DbHelper dbhelper, APurview aPurview)
	{
		if (aPurview == null)
		{
			return;
		}
		try
		{
			dbhelper.ClearParameter();
			dbhelper.CommandType = CommandType.Text;
			dbhelper.CommandText = "DELETE FROM BasDefaultPermission WHERE PermissionItemGUID=@PermissionItemGUID AND PermissionType=@PermissionType";
			dbhelper.AddParameter("@PermissionItemGUID", (object)aPurview.GUID);
			dbhelper.AddParameter("@PermissionType", (object)aPurview.PurviewType);
			dbhelper.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			LoggingService<SaveDefaultPurviewAction>.Error((object)("保存默认权限失败-delete:" + ex.Message), ex);
		}
	}
}
