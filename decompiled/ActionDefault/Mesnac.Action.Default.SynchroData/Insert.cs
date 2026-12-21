using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.SynchroData;

public class Insert : DefaultAction, IAction
{
	private string caption = StringParser.Parse(ResourceService.GetString("Mesnac_Dialog_Caption"));

	public void Run(RuntimeParameter runtime)
	{
		string text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_SynchroData_Insert_msg1"));
		if (MessageBox.Show(text, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
		{
			runtime.IsReturn = true;
			return;
		}
		((DatabaseAction)this).RunIni(runtime);
		bool flag = true;
		foreach (DbMCControl allDbMCControl in ((DatabaseAction)this).GetAllDbMCControls())
		{
			if (!allDbMCControl.BaseControl.IsValid)
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			string text2 = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_SynchroData_Insert_msg2"));
			MessageBox.Show(text2, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			runtime.IsReturn = true;
			return;
		}
		((BaseAction)this).ShowMsg(string.Empty);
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
			val.ClearParameter();
			val.CommandType = CommandType.Text;
			List<DbMCControl> allDbMCControls = ((DatabaseAction)this).GetAllDbMCControls();
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			if (val.DbSession.ProviderFactory.GetType().FullName.Contains("OracleClientFactory"))
			{
				stringBuilder.Append("INSERT INTO ").Append(dataTable).Append(" (");
			}
			else
			{
				stringBuilder.Append("INSERT INTO [").Append(dataTable).Append("] (");
			}
			stringBuilder2.Append(") values (");
			int num = 0;
			foreach (DbMCControl item in allDbMCControls)
			{
				if (item.DbMCSource == null || item.DbMCSource.DbMCKey != allDbMCSource.DbMCKey || string.IsNullOrWhiteSpace(item.DataField))
				{
					continue;
				}
				if (item.DataField.Equals("GUID", StringComparison.CurrentCultureIgnoreCase))
				{
					num++;
					string text3 = "@GUID_Para" + num;
					if (val.DbSession.ProviderFactory.GetType().FullName.Contains("OracleClientFactory"))
					{
						text3 = ":GUID_Para" + num;
					}
					stringBuilder.Append(item.DataField).Append(",");
					stringBuilder2.Append(text3).Append(",");
					val.AddParameter(text3, (object)Guid.NewGuid().ToString().ToUpper());
				}
				else if (((BaseAction)this).DbOptionTypesIsModify(item.BaseControl))
				{
					num++;
					string text4 = "@" + item.DataField + "_Para" + num;
					if (val.DbSession.ProviderFactory.GetType().FullName.Contains("OracleClientFactory"))
					{
						text4 = ":" + item.DataField + "_Para" + num;
					}
					stringBuilder.Append(item.DataField).Append(",");
					stringBuilder2.Append(text4).Append(",");
					val.AddParameter(text4, item.BaseControl.MCValue);
				}
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder2.Remove(stringBuilder2.Length - 1, 1).Append(")");
			if (num != 0)
			{
				val.CommandText = stringBuilder.ToString() + stringBuilder2.ToString();
				val.ExecuteNonQuery();
			}
		}
		string text5 = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_SynchroData_Insert_msg3"));
		((BaseAction)this).ShowMsg(text5);
		DBLog(text5);
	}
}
