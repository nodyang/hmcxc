using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview;

public class SetDefaultPurviewAction : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		LoggingService<SetDefaultPurviewAction>.Debug((object)"设置默认权限");
		DbMCControl val = ((DatabaseAction)this).GetDbMCControlByKey((MCDbType)0, "BasRolePermission").FirstOrDefault();
		if (val == null || !((object)val.BaseControl).GetType().IsSubclassOf(typeof(TreeView)))
		{
			LoggingService<SetDefaultPurviewAction>.Warn((object)"权限树初始化勾选 缺少权限树形控件...");
		}
		else
		{
			if (!(val.BaseControl is TreeView treeView))
			{
				return;
			}
			try
			{
				DbHelper val2 = ((DatabaseAction)this).NewDbHelper(val.DesignSource);
				if (val2 == null)
				{
					return;
				}
				val2.ClearParameter();
				val2.CommandType = CommandType.Text;
				val2.CommandText = "SELECT * FROM BasDefaultPermission";
				DataTable dataTable = val2.ToDataTable();
				if (dataTable == null)
				{
					LoggingService<SetDefaultPurviewAction>.Warn((object)"默认权限为null...");
					return;
				}
				ClearTreeNodes(treeView.Nodes);
				foreach (DataRow row in dataTable.Rows)
				{
					CheckTreeNode(treeView.Nodes, row["PermissionType"].ToString() + row["PermissionItemGUID"].ToString());
				}
			}
			catch (Exception ex)
			{
				LoggingService<SetDefaultPurviewAction>.Error((object)("设置默认权限失败：" + ex.Message), ex);
				runtime.IsReturn = true;
			}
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
