using System.Data;
using System.Linq;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview;

public class InitPurview : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		LoggingService<LoadFunctionPurview>.Debug((object)"在树控件中初始化勾选已有权限");
		if (UserInfo.Instance.RoleGUID.Equals("-1") && false)
		{
			LoggingService<LoadFunctionPurview>.Warn((object)"权限树初始化勾选 用户未登录");
			return;
		}
		if (UserInfo.Instance.RoleGUID.Equals("-99"))
		{
			Control controlById = ((BaseAction)this).GetControlById("btnLoadPermission");
			Control controlById2 = ((BaseAction)this).GetControlById("btnSaveInitPermission");
			if (controlById != null)
			{
				controlById.Enabled = true;
				controlById.Visible = true;
			}
			if (controlById2 != null)
			{
				controlById2.Enabled = true;
				controlById2.Visible = true;
			}
		}
		DbMCControl val = ((DatabaseAction)this).GetDbMCControlByKey((MCDbType)0, "BasRole").FirstOrDefault();
		DbMCControl val2 = ((DatabaseAction)this).GetDbMCControlByKey((MCDbType)0, "BasRolePermission").FirstOrDefault();
		if (val == null || !((object)val.BaseControl).GetType().IsSubclassOf(typeof(ListControl)))
		{
			LoggingService<LoadFunctionPurview>.Warn((object)"权限树初始化勾选 缺少角色组合框控件...");
			return;
		}
		if (val2 == null || !((object)val2.BaseControl).GetType().IsSubclassOf(typeof(TreeView)))
		{
			LoggingService<LoadFunctionPurview>.Warn((object)"权限树初始化勾选 缺少权限树形控件...");
			return;
		}
		ListControl listControl = val.BaseControl as ListControl;
		TreeView treeView = val2.BaseControl as TreeView;
		string arg = ((listControl.SelectedValue == null) ? string.Empty : listControl.SelectedValue.ToString());
		DbHelper val3 = ((DatabaseAction)this).NewDbHelper(val2.DesignSource);
		if (val3 == null)
		{
			return;
		}
		val3.ClearParameter();
		val3.CommandType = CommandType.Text;
		val3.CommandText = $"SELECT * FROM BasRolePermission WHERE RoleGUID='{arg}';";
		DataTable dataTable = val3.ToDataTable();
		if (dataTable == null)
		{
			LoggingService<LoadFunctionPurview>.Warn((object)"权限树初始化勾选 角色的权限信息加载失败...");
			return;
		}
		ClearTreeNodes(treeView.Nodes);
		foreach (DataRow row in dataTable.Rows)
		{
			CheckTreeNode(treeView.Nodes, row["PermissionType"].ToString() + row["PermissionItemGUID"].ToString());
		}
	}

	private void ClearTreeNodes(TreeNodeCollection tnc)
	{
		foreach (TreeNode item in tnc)
		{
			item.Checked = false;
			if (item.Nodes != null)
			{
				ClearTreeNodes(item.Nodes);
			}
		}
	}

	private void CheckTreeNode(TreeNodeCollection tnc, string NodeName)
	{
		foreach (TreeNode item in tnc)
		{
			if (item.Nodes != null && item.Nodes.Count > 0)
			{
				foreach (TreeNode node in item.Nodes)
				{
					if (node.Name == NodeName && !node.Checked)
					{
						node.Checked = true;
					}
				}
			}
			else if (item.Name == NodeName && !item.Checked)
			{
				item.Checked = true;
			}
		}
	}
}
