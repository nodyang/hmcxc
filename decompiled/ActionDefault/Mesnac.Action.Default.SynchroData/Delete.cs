using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Codd.Session;
using Mesnac.Controls.Base;

namespace Mesnac.Action.Default.SynchroData;

public class Delete : DefaultAction, IAction
{
	private string caption = StringParser.Parse(ResourceService.GetString("Mesnac_Dialog_Caption"));

	public void Run(RuntimeParameter runtime)
	{
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		string text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_SynchroData_Delete_msg1"));
		if (MessageBox.Show(text, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
		{
			return;
		}
		((DatabaseAction)this).RunIni(runtime);
		string text2 = string.Empty;
		if (runtime.Sender is IBaseControl)
		{
			object sender = runtime.Sender;
			text2 = ((IBaseControl)((sender is IBaseControl) ? sender : null)).MCDataSourceID;
		}
		((BaseAction)this).ShowMsg(string.Empty);
		foreach (DbMCSource allDbMCSource in ((DatabaseAction)this).GetAllDbMCSources())
		{
			if (string.IsNullOrWhiteSpace(allDbMCSource.DesignSource) || string.IsNullOrWhiteSpace(allDbMCSource.DataTable.ToString()) || (!string.IsNullOrEmpty(text2) && ((Component)(object)allDbMCSource.MCDataSource).Site.Name != text2))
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
			val.ClearParameter();
			val.CommandType = CommandType.Text;
			DbMCControlDesignKeyConfig val2 = new DbMCControlDesignKeyConfig();
			List<DbMCControl> dbMCControlByKey = ((DatabaseAction)this).GetDbMCControlByKey(val2.ToString(new string[3] { designSource, dataTable, "GUID" }));
			foreach (DbMCControl item in dbMCControlByKey)
			{
				if (item.BaseControl.MCValue != null && !string.IsNullOrWhiteSpace(item.BaseControl.MCValue.ToString()) && ((BaseAction)this).DbOptionTypesIsModify(item.BaseControl))
				{
					string text3 = item.BaseControl.MCValue.ToString();
					string commandText = "DELETE FROM [" + dataTable + "] WHERE GUID='" + text3 + "'";
					if (val.DbSession.ProviderFactory.GetType().FullName.Contains("OracleClientFactory"))
					{
						commandText = "DELETE FROM " + dataTable + " WHERE GUID='" + text3 + "'";
					}
					val.ClearParameter();
					val.CommandText = commandText;
					val.ExecuteNonQuery();
					string text4 = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_SynchroData_Delete_msg2"));
					((BaseAction)this).ShowMsg(text4);
					DBLog(text4);
				}
			}
		}
	}
}
