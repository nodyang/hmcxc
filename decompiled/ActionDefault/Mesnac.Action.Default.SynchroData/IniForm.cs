using System.Data;
using System.Windows.Forms;
using Mesnac.Action.Base;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.SynchroData;

public class IniForm : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		((DatabaseAction)this).SynchroTable();
		((DatabaseAction)this).SynchroField();
		foreach (DbMCSource allDbMCSource in ((DatabaseAction)this).GetAllDbMCSources())
		{
			if (string.IsNullOrWhiteSpace(allDbMCSource.DesignSource) || string.IsNullOrWhiteSpace(allDbMCSource.DataTable.ToString()))
			{
				continue;
			}
			string designSource = allDbMCSource.DesignSource;
			string dataTable = allDbMCSource.DataTable;
			DbHelper val = ((DatabaseAction)this).NewDbHelper(designSource);
			if (val == null)
			{
				continue;
			}
			foreach (DbMCControl allDbMCControl in ((DatabaseAction)this).GetAllDbMCControls())
			{
				if (allDbMCControl.DbMCSource != null && !(allDbMCControl.DbMCSource.DbMCKey != allDbMCSource.DbMCKey) && !string.IsNullOrWhiteSpace(allDbMCControl.BaseControl.InitDataSource) && !(allDbMCControl.BaseControl is DataGridView))
				{
					string text = allDbMCControl.BaseControl.InitDataSource;
					if (!text.ToLower().Trim().StartsWith("select"))
					{
						text = ((!val.DbSession.ProviderFactory.GetType().FullName.Contains("OracleClientFactory")) ? ("SELECT * FROM [" + text + "]") : ("SELECT * FROM " + text));
					}
					val.ClearParameter();
					val.CommandType = CommandType.Text;
					val.CommandText = text;
					DataTable bindDataSource = val.ToDataTable();
					allDbMCControl.BaseControl.BindDataSource = bindDataSource;
				}
			}
			foreach (DbMCControl allDbMCControl2 in ((DatabaseAction)this).GetAllDbMCControls())
			{
				if (allDbMCControl2.DbMCSource != null && !(allDbMCControl2.DbMCSource.DbMCKey != allDbMCSource.DbMCKey) && !string.IsNullOrWhiteSpace(allDbMCControl2.BaseControl.InitDataSource) && allDbMCControl2.BaseControl is DataGridView)
				{
					string text2 = allDbMCControl2.BaseControl.InitDataSource;
					if (!text2.ToLower().Trim().StartsWith("select"))
					{
						text2 = ((!val.DbSession.ProviderFactory.GetType().FullName.Contains("OracleClientFactory")) ? ("SELECT * FROM [" + text2 + "]") : ("SELECT * FROM " + text2));
					}
					val.ClearParameter();
					val.CommandType = CommandType.Text;
					val.CommandText = text2;
					DataTable bindDataSource2 = val.ToDataTable();
					allDbMCControl2.BaseControl.BindDataSource = bindDataSource2;
				}
			}
		}
	}
}
