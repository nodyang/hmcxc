using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview;

public class SavePurview : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		LoggingService<LoadFunctionPurview>.Debug((object)"执行给某角色分配保存权限");
		if (UserInfo.Instance.RoleGUID.Equals("-1") && false)
		{
			LoggingService<LoadFunctionPurview>.Warn((object)"保存角色权限 用户未登录");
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
		string roleGUID = ((listControl.SelectedValue == null) ? string.Empty : listControl.SelectedValue.ToString());
		DbHelper val3 = ((DatabaseAction)this).NewDbHelper(val2.DesignSource);
		if (val3 != null)
		{
			save(val3, treeView.Nodes, roleGUID);
			string text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_SavePurview_msg1"));
			((BaseAction)this).ShowMsg(text);
		}
	}

	private void save(DbHelper dbhelper, TreeNodeCollection tnc, string roleGUID)
	{
		foreach (TreeNode item in tnc)
		{
			if (item.Checked)
			{
				insert(dbhelper, item.Tag as APurview, roleGUID);
			}
			else
			{
				delete(dbhelper, item.Tag as APurview, roleGUID);
			}
			if (item.Nodes != null)
			{
				save(dbhelper, item.Nodes, roleGUID);
			}
		}
	}

	private void insert(DbHelper dbhelper, APurview aPurview, string roleGUID)
	{
		if (aPurview != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("IF NOT EXISTS(SELECT * FROM BasRolePermission WHERE RoleGUID=@RoleGUID AND PermissionItemGUID=@PermissionItemGUID AND PermissionType=@PermissionType)");
			stringBuilder.AppendLine("INSERT INTO BasRolePermission(GUID,RoleGUID,PermissionItemGUID,PermissionType)");
			stringBuilder.AppendLine("VALUES(NEWID(),@RoleGUID,@PermissionItemGUID,@PermissionType)");
			dbhelper.ClearParameter();
			dbhelper.CommandType = CommandType.Text;
			dbhelper.CommandText = stringBuilder.ToString();
			dbhelper.AddParameter("@RoleGUID", (object)roleGUID);
			dbhelper.AddParameter("@PermissionItemGUID", (object)aPurview.GUID);
			dbhelper.AddParameter("@PermissionType", (object)aPurview.PurviewType);
			dbhelper.ExecuteNonQuery();
		}
	}

	private void delete(DbHelper dbhelper, APurview aPurview, string roleGUID)
	{
		if (aPurview != null)
		{
			dbhelper.ClearParameter();
			dbhelper.CommandType = CommandType.Text;
			dbhelper.CommandText = "DELETE FROM BasRolePermission WHERE RoleGUID=@RoleGUID AND PermissionItemGUID=@PermissionItemGUID AND PermissionType=@PermissionType";
			dbhelper.AddParameter("@RoleGUID", (object)roleGUID);
			dbhelper.AddParameter("@PermissionItemGUID", (object)aPurview.GUID);
			dbhelper.AddParameter("@PermissionType", (object)aPurview.PurviewType);
			dbhelper.ExecuteNonQuery();
		}
	}
}
