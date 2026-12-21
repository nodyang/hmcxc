using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview.BasRole;

public class InsertAction : DefaultAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		LoggingService<InsertAction>.Debug((object)"角色信息-添加...");
		FrmInsert frmInsert = new FrmInsert();
		DialogResult dialogResult = frmInsert.ShowDialog();
		if (dialogResult == DialogResult.OK)
		{
			string text = Guid.NewGuid().ToString().ToUpper();
			int nextSeqIndex = GetNextSeqIndex();
			string roleName = frmInsert.RoleName;
			string commandText = "insert into BasRole(GUID, SeqIndex, RoleName, DeleteFlag)\r\n                                values(@GUID, @SeqIndex, @RoleName, @DeleteFlag)";
			DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
			dbHelper.ClearParameter();
			dbHelper.CommandType = CommandType.Text;
			dbHelper.CommandText = commandText;
			dbHelper.AddParameter("@GUID", (object)text);
			dbHelper.AddParameter("@SeqIndex", (object)nextSeqIndex);
			dbHelper.AddParameter("@RoleName", (object)roleName);
			dbHelper.AddParameter("@DeleteFlag", (object)"0");
			dbHelper.ExecuteNonQuery();
			DbMCControl val = ((DatabaseAction)this).GetDbMCControlByKey((MCDbType)0, "BasRole").FirstOrDefault();
			if (val == null || !(val.BaseControl is DataGridView))
			{
				LoggingService<InsertAction>.Warn((object)"{角色信息-添加} 缺少角色DataGridView控件...");
				runtime.IsReturn = false;
				return;
			}
			DataTable dataTableBySql = dbHelper.GetDataTableBySql(val.BaseControl.ActionDataSource);
			val.BaseControl.BindDataSource = dataTableBySql;
			string content = $"SeqIndex={nextSeqIndex}, RoleName={roleName}";
			DBLog(content);
		}
	}

	public int GetNextSeqIndex()
	{
		string commandText = "select MAX(SeqIndex) from BasRole";
		DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
		dbHelper.ClearParameter();
		dbHelper.CommandText = commandText;
		dbHelper.CommandType = CommandType.Text;
		object obj = dbHelper.ToScalar();
		if (obj != null && obj != DBNull.Value)
		{
			string s = obj.ToString();
			int result = 1;
			if (int.TryParse(s, out result))
			{
				return result + 1;
			}
			return 1;
		}
		return 1;
	}
}
