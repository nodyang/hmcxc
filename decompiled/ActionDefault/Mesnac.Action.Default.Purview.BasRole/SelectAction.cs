using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Action.Default.Entity;
using Mesnac.Basic;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview.BasRole;

public class SelectAction : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		LoggingService<SelectAction>.Debug((object)"角色信息-查询...");
		FrmInsert frmInsert = new FrmInsert(ActionType.Query);
		DialogResult dialogResult = frmInsert.ShowDialog();
		if (dialogResult == DialogResult.OK)
		{
			DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
			dbHelper.ClearParameter();
			StringBuilder stringBuilder = new StringBuilder("select * from BasRole where 1=1");
			if (!string.IsNullOrEmpty(frmInsert.RoleName))
			{
				stringBuilder.Append(" and RoleName like @RoleName");
				dbHelper.AddParameter("@RoleName", (object)("%" + frmInsert.RoleName + "%"));
			}
			stringBuilder.Append(" ORDER BY CAST(SeqIndex AS INT)");
			dbHelper.CommandText = stringBuilder.ToString();
			dbHelper.CommandType = CommandType.Text;
			DataTable bindDataSource = dbHelper.ToDataTable();
			DbMCControl val = ((DatabaseAction)this).GetDbMCControlByKey((MCDbType)0, "BasRole").FirstOrDefault();
			if (val == null || !(val.BaseControl is DataGridView))
			{
				LoggingService<SelectAction>.Warn((object)"{角色信息-查询} 缺少角色DataGridView控件...");
				runtime.IsReturn = false;
			}
			else
			{
				val.BaseControl.BindDataSource = bindDataSource;
			}
		}
	}
}
