using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview.BasUser;

public class InsertAction : DefaultAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		LoggingService<InsertAction>.Debug((object)"用户信息-添加...");
		FrmInsert frmInsert = new FrmInsert();
		DialogResult dialogResult = frmInsert.ShowDialog();
		if (dialogResult == DialogResult.OK)
		{
			string text = Guid.NewGuid().ToString().ToUpper();
			int nextSeqIndex = GetNextSeqIndex();
			string userName = frmInsert.UserName;
			string userPWD = frmInsert.UserPWD;
			string roleGUID = frmInsert.RoleGUID;
			string realName = frmInsert.RealName;
			string commandText = "insert into BasUser(GUID, SeqIndex, UserName, UserPWD, RealName, RoleGUID, DeleteFlag)\r\n                                values(@GUID, @SeqIndex, @UserName, @UserPWD, @RealName, @RoleGUID, @DeleteFlag)";
			DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
			dbHelper.ClearParameter();
			dbHelper.CommandType = CommandType.Text;
			dbHelper.CommandText = commandText;
			dbHelper.AddParameter("@GUID", (object)text);
			dbHelper.AddParameter("@SeqIndex", (object)nextSeqIndex);
			dbHelper.AddParameter("@UserName", (object)userName);
			dbHelper.AddParameter("@UserPWD", (object)userPWD);
			dbHelper.AddParameter("@RealName", (object)realName);
			dbHelper.AddParameter("@RoleGUID", (object)roleGUID);
			dbHelper.AddParameter("@DeleteFlag", (object)"0");
			dbHelper.ExecuteNonQuery();
			DbMCControl val = ((DatabaseAction)this).GetDbMCControlByKey((MCDbType)0, "BasUser").FirstOrDefault();
			if (val == null || !(val.BaseControl is DataGridView))
			{
				LoggingService<InsertAction>.Warn((object)"{用户信息-添加} 缺少用户DataGridView控件...");
				runtime.IsReturn = false;
				return;
			}
			DataTable dataTableBySql = dbHelper.GetDataTableBySql(val.BaseControl.ActionDataSource);
			val.BaseControl.BindDataSource = dataTableBySql;
			string content = $"SeqIndex={nextSeqIndex}, UserName={userName}, RealName={realName}";
			DBLog(content);
		}
	}

	public int GetNextSeqIndex()
	{
		string commandText = "select MAX(SeqIndex) from BasUser";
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
