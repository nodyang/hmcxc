using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Action.Default.Entity;
using Mesnac.Basic;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview.BasUser;

public class SelectAction : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		LoggingService<SelectAction>.Debug((object)"用户信息-查询...");
		FrmInsert frmInsert = new FrmInsert(ActionType.Query);
		DialogResult dialogResult = frmInsert.ShowDialog();
		if (dialogResult == DialogResult.OK)
		{
			DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
			dbHelper.ClearParameter();
			StringBuilder stringBuilder = new StringBuilder("SELECT TA.*,TB.RoleName FROM BasUser TA LEFT JOIN BasRole TB ON TA.RoleGUID=TB.GUID WHERE 1=1 ");
			if (!string.IsNullOrEmpty(frmInsert.UserName))
			{
				stringBuilder.Append(" and TA.UserName like @UserName");
				dbHelper.AddParameter("@UserName", (object)("%" + frmInsert.UserName + "%"));
			}
			if (!string.IsNullOrEmpty(frmInsert.RoleGUID))
			{
				stringBuilder.Append(" and TA.RoleGUID = @RoleGUID");
				dbHelper.AddParameter("@RoleGUID", (object)frmInsert.RoleGUID);
			}
			if (!string.IsNullOrEmpty(frmInsert.RealName))
			{
				stringBuilder.Append(" and TA.RealName like @RealName");
				dbHelper.AddParameter("@RealName", (object)("%" + frmInsert.RealName + "%"));
			}
			stringBuilder.Append(" ORDER BY CAST(TA.SeqIndex AS INT)");
			dbHelper.CommandText = stringBuilder.ToString();
			dbHelper.CommandType = CommandType.Text;
			DataTable bindDataSource = dbHelper.ToDataTable();
			DbMCControl val = ((DatabaseAction)this).GetDbMCControlByKey((MCDbType)0, "BasUser").FirstOrDefault();
			if (val == null || !(val.BaseControl is DataGridView))
			{
				LoggingService<InsertAction>.Warn((object)"{用户信息-查询} 缺少用户DataGridView控件...");
				runtime.IsReturn = false;
			}
			else
			{
				val.BaseControl.BindDataSource = bindDataSource;
			}
		}
	}
}
