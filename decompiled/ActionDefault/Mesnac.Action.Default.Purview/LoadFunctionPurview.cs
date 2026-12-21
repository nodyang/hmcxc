using System.Data;
using System.Linq;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview;

public class LoadFunctionPurview : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		LoggingService<LoadFunctionPurview>.Debug((object)"向树控件初始化加载控件级权限");
		DbMCControl val = ((DatabaseAction)this).GetDbMCControlByKey((MCDbType)0, "BasRolePermission").FirstOrDefault();
		if (val == null || !((object)val.BaseControl).GetType().IsSubclassOf(typeof(TreeView)))
		{
			LoggingService<LoadFunctionPurview>.Warn((object)"控件级权限加载 缺少权限树形控件...");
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
			val2.CommandText = "SELECT * FROM BasFormFunction WHERE DeleteFlag='0' ORDER BY FunctionText";
		}
		else
		{
			val2.CommandText = "select TA.* from BasFormFunction TA\r\n                                        inner join BasInitPermission TB on TA.GUID = TB.PermissionItemGUID\r\n                                        where TA.DeleteFlag='0'\r\n                                        order by TA.FunctionText";
			val2.AddParameter("@RoleGUID", (object)UserInfo.Instance.RoleGUID);
		}
		DataTable dataTable = val2.ToDataTable();
		if (dataTable == null)
		{
			LoggingService<LoadFunctionPurview>.Warn((object)"控件级权限加载 信息加载失败...");
			return;
		}
		TreeView treeView = val.BaseControl as TreeView;
		foreach (TreeNode node in treeView.Nodes)
		{
			node.Nodes.Clear();
			APurview aPurview = node.Tag as FormPurview;
			DataRow[] array = dataTable.Select("FormGUID='" + aPurview.GUID + "'");
			foreach (DataRow dataRow in array)
			{
				APurview aPurview2 = new FunctionPurview(dataRow["GUID"].ToString(), dataRow["FunctionName"].ToString(), dataRow["FunctionText"].ToString(), dataRow["FunctionType"].ToString());
				TreeNode treeNode2 = new TreeNode(aPurview2.PurviewText);
				treeNode2.Tag = aPurview2;
				treeNode2.Name = aPurview2.PurviewType + aPurview2.GUID;
				node.Nodes.Add(treeNode2);
			}
		}
	}
}
