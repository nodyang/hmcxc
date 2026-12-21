using System.Linq;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;

namespace Mesnac.Action.Default.Purview;

public class ClearSelectAction : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		LoggingService<ClearSelectAction>.Debug((object)"在树控件中取消勾选所有权限");
		DbMCControl val = ((DatabaseAction)this).GetDbMCControlByKey((MCDbType)0, "BasRolePermission").FirstOrDefault();
		if (val == null || !((object)val.BaseControl).GetType().IsSubclassOf(typeof(TreeView)))
		{
			LoggingService<ClearSelectAction>.Warn((object)"权限树初始化勾选 缺少权限树形控件...");
		}
		else
		{
			if (!(val.BaseControl is TreeView treeView))
			{
				return;
			}
			foreach (TreeNode node in treeView.Nodes)
			{
				node.Checked = false;
			}
		}
	}
}
