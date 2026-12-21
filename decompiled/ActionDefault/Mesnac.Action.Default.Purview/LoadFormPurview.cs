using System.Data;
using System.Linq;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview;

public class LoadFormPurview : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		LoggingService<LoadFormPurview>.Debug((object)"向树控件初始化加载窗体级权限...");
		DbMCControl val = ((DatabaseAction)this).GetDbMCControlByKey((MCDbType)0, "BasRolePermission").FirstOrDefault();
		if (val == null || !((object)val.BaseControl).GetType().IsSubclassOf(typeof(TreeView)))
		{
			LoggingService<LoadFormPurview>.Warn((object)"窗体级权限加载 缺少权限树形控件...");
			return;
		}
		DbHelper val2 = ((DatabaseAction)this).NewDbHelper(val.DesignSource);
		if (val2 == null)
		{
			return;
		}
		val2.ClearParameter();
		val2.CommandType = CommandType.Text;
		if (UserInfo.Instance.RoleGUID == "-99")
		{
			val2.CommandText = "SELECT * FROM BasForm WHERE DeleteFlag='0' ORDER BY FormText;";
		}
		else
		{
			val2.CommandText = "select TA.* from BasForm TA\r\n                                        inner join BasInitPermission TB on TA.GUID = TB.PermissionItemGUID\r\n                                        where TA.DeleteFlag='0'\r\n                                        order by TA.FormText";
			val2.AddParameter("@RoleGUID", (object)UserInfo.Instance.RoleGUID);
		}
		DataTable dataTable = val2.ToDataTable();
		if (dataTable == null)
		{
			LoggingService<LoadFormPurview>.Warn((object)"窗体级权限加载 信息加载失败...");
			return;
		}
		TreeView treeView = val.BaseControl as TreeView;
		treeView.Nodes.Clear();
		foreach (DataRow row in dataTable.Rows)
		{
			APurview aPurview = new FormPurview(row["GUID"].ToString(), row["FormName"].ToString(), row["FormText"].ToString(), row["FormType"].ToString());
			TreeNode treeNode = new TreeNode(aPurview.PurviewText);
			treeNode.Name = aPurview.PurviewType + aPurview.GUID;
			treeNode.Tag = aPurview;
			treeView.Nodes.Add(treeNode);
		}
	}
}
