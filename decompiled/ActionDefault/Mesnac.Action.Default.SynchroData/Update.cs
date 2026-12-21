using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Codd.Session;
using Mesnac.Controls.Base;

namespace Mesnac.Action.Default.SynchroData;

public class Update : DefaultAction, IAction
{
	private string caption = StringParser.Parse(ResourceService.GetString("Mesnac_Dialog_Caption"));

	public void Run(RuntimeParameter runtime)
	{
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected O, but got Unknown
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Invalid comparison between Unknown and I4
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Invalid comparison between Unknown and I4
		string text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_SynchroData_Update_msg1"));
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
		bool flag = true;
		foreach (DbMCControl allDbMCControl in ((DatabaseAction)this).GetAllDbMCControls())
		{
			if (string.IsNullOrEmpty(text2))
			{
				if (!allDbMCControl.BaseControl.IsValid)
				{
					flag = false;
					break;
				}
			}
			else if (allDbMCControl.BaseControl.MCDataSourceID == text2 && !allDbMCControl.BaseControl.IsValid)
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			string text3 = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_SynchroData_Insert_msg2"));
			MessageBox.Show(text3, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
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
			List<DbMCControl> allDbMCControls = ((DatabaseAction)this).GetAllDbMCControls();
			DbMCControlDesignKeyConfig val2 = new DbMCControlDesignKeyConfig();
			List<DbMCControl> dbMCControlByKey = ((DatabaseAction)this).GetDbMCControlByKey(val2.ToString(new string[3] { designSource, dataTable, "GUID" }));
			foreach (DbMCControl item in dbMCControlByKey)
			{
				if (((int)item.BaseControl.DbOptionType != 2 && (int)item.BaseControl.DbOptionType != 3) || item.BaseControl.MCValue == null || string.IsNullOrWhiteSpace(item.BaseControl.MCValue.ToString()))
				{
					continue;
				}
				string value = item.BaseControl.MCValue.ToString();
				val.ClearParameter();
				val.CommandType = CommandType.Text;
				StringBuilder stringBuilder = new StringBuilder();
				if (val.DbSession.ProviderFactory.GetType().FullName.Contains("OracleClientFactory"))
				{
					stringBuilder.Append("UPDATE ").Append(dataTable).Append(" SET ");
				}
				else
				{
					stringBuilder.Append("UPDATE [").Append(dataTable).Append("] SET ");
				}
				int num = 0;
				foreach (DbMCControl item2 in allDbMCControls)
				{
					if (item2.DbMCSource != null && !(item2.DbMCSource.DbMCKey != allDbMCSource.DbMCKey) && !string.IsNullOrWhiteSpace(item2.DataField) && !item2.DataField.Equals("GUID", StringComparison.CurrentCultureIgnoreCase) && ((BaseAction)this).DbOptionTypesIsModify(item.BaseControl))
					{
						num++;
						string text4 = "@" + item2.DataField + "_Para" + num;
						if (val.DbSession.ProviderFactory.GetType().FullName.Contains("OracleClientFactory"))
						{
							text4 = ":" + item2.DataField + "_Para" + num;
						}
						stringBuilder.Append(item2.DataField).Append("=").Append(text4)
							.Append(",");
						val.AddParameter(text4, item2.BaseControl.MCValue);
					}
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				stringBuilder.Append(" WHERE GUID=").Append("'").Append(value)
					.Append("'");
				if (num != 0)
				{
					val.CommandText = stringBuilder.ToString();
					val.ExecuteNonQuery();
				}
			}
			new LastActionRow(runtime, allDbMCSource);
		}
		string text5 = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_SynchroData_Update_msg3"));
		((BaseAction)this).ShowMsg(text5);
		DBLog(text5);
	}
}
