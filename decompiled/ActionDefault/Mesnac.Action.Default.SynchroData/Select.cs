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

public class Select : DatabaseAction, IAction
{
	private string caption = StringParser.Parse(ResourceService.GetString("Mesnac_Dialog_Caption"));

	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		string text = string.Empty;
		if (runtime.Sender is IBaseControl)
		{
			object sender = runtime.Sender;
			text = ((IBaseControl)((sender is IBaseControl) ? sender : null)).MCDataSourceID;
		}
		((BaseAction)this).ShowMsg(string.Empty);
		int result = 0;
		if (!string.IsNullOrWhiteSpace(runtime.Parameters))
		{
			int.TryParse(runtime.Parameters, out result);
		}
		foreach (DbMCSource allDbMCSource in ((DatabaseAction)this).GetAllDbMCSources())
		{
			if (string.IsNullOrWhiteSpace(allDbMCSource.DesignSource) || string.IsNullOrWhiteSpace(allDbMCSource.DataTable.ToString()) || (!string.IsNullOrEmpty(text) && ((Component)(object)allDbMCSource.MCDataSource).Site.Name != text))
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
			foreach (DbMCControl item in allDbMCControls)
			{
				if (item.DbMCSource == null || item.DbMCSource.DbMCKey != allDbMCSource.DbMCKey || string.IsNullOrWhiteSpace(item.BaseControl.ActionDataSource) || item.BaseControl is DataGridView)
				{
					continue;
				}
				string text2 = item.BaseControl.ActionDataSource;
				if (!text2.ToLower().Trim().StartsWith("select "))
				{
					text2 = ((!val.DbSession.ProviderFactory.GetType().FullName.Contains("OracleClientFactory")) ? ("SELECT * FROM [" + text2 + "] WHERE 1=1 {0} ") : ("SELECT * FROM " + text2 + " WHERE 1=1 {0} "));
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(" ");
				val.ClearParameter();
				val.CommandType = CommandType.Text;
				int num = 0;
				foreach (DbMCControl item2 in allDbMCControls)
				{
					if (item2.DbMCSource != null && !(item2.DbMCSource.DbMCKey != allDbMCSource.DbMCKey) && !string.IsNullOrWhiteSpace(item2.DataField) && item2.BaseControl.MCValue != null && !string.IsNullOrWhiteSpace(item2.BaseControl.MCValue.ToString()) && ((BaseAction)this).DbOptionTypesIsQuery(item2.BaseControl))
					{
						num++;
						string text3 = "@" + item2.DataField + "_Para" + num;
						string value = "[" + item2.DataTable + "].[" + item2.DataField + "]";
						if (val.DbSession.ProviderFactory.GetType().FullName.Contains("OracleClientFactory"))
						{
							text3 = ":" + item2.DataField + "_Para" + num;
							value = item2.DataTable + "." + item2.DataField;
						}
						stringBuilder.Append(" AND ").Append(value).Append("=")
							.Append(text3);
						val.AddParameter(text3, item2.BaseControl.MCValue);
					}
				}
				if (num > 0 && text2.ToLower().Trim().IndexOf(" where ") < 0)
				{
					text2 += " WHERE 1=1";
				}
				string text4 = string.Format(text2, stringBuilder.ToString());
				if (text4.Length == text2.Length)
				{
					text4 = text2 + stringBuilder.ToString();
				}
				val.CommandText = text4;
				DataTable bindDataSource = val.ToDataTable();
				item.BaseControl.BindDataSource = bindDataSource;
			}
		}
		foreach (DbMCSource allDbMCSource2 in ((DatabaseAction)this).GetAllDbMCSources())
		{
			if (string.IsNullOrWhiteSpace(allDbMCSource2.DesignSource) || string.IsNullOrWhiteSpace(allDbMCSource2.DataTable.ToString()) || (!string.IsNullOrEmpty(text) && ((Component)(object)allDbMCSource2.MCDataSource).Site.Name != text))
			{
				continue;
			}
			string designSource2 = allDbMCSource2.DesignSource;
			string dataTable2 = allDbMCSource2.DataTable;
			DbHelper val2 = ((DatabaseAction)this).NewDbHelper(designSource2);
			if (val2 == null)
			{
				continue;
			}
			List<DbMCControl> allDbMCControls2 = ((DatabaseAction)this).GetAllDbMCControls();
			foreach (DbMCControl item3 in allDbMCControls2)
			{
				if (item3.DbMCSource == null || item3.DbMCSource.DbMCKey != allDbMCSource2.DbMCKey || string.IsNullOrWhiteSpace(item3.BaseControl.ActionDataSource) || !(item3.BaseControl is DataGridView))
				{
					continue;
				}
				string text5 = item3.BaseControl.ActionDataSource;
				if (!text5.ToLower().Trim().StartsWith("select "))
				{
					text5 = ((!val2.DbSession.ProviderFactory.GetType().FullName.Contains("OracleClientFactory")) ? ("SELECT * FROM [" + text5 + "] WHERE 1=1 {0} ") : ("SELECT * FROM " + text5 + " WHERE 1=1 {0} "));
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(" ");
				val2.ClearParameter();
				val2.CommandType = CommandType.Text;
				int num2 = 0;
				foreach (DbMCControl item4 in allDbMCControls2)
				{
					if (item4.DbMCSource != null && !(item4.DbMCSource.DbMCKey != allDbMCSource2.DbMCKey) && !string.IsNullOrWhiteSpace(item4.DataField) && item4.BaseControl.MCValue != null && !string.IsNullOrWhiteSpace(item4.BaseControl.MCValue.ToString()) && ((BaseAction)this).DbOptionTypesIsQuery(item4.BaseControl))
					{
						num2++;
						string text6 = "@" + item4.DataField + "_Para" + num2;
						string value2 = "[" + item4.DataTable + "].[" + item4.DataField + "]";
						if (val2.DbSession.ProviderFactory.GetType().FullName.Contains("OracleClientFactory"))
						{
							text6 = ":" + item4.DataField + "_Para" + num2;
							value2 = item4.DataTable + "." + item4.DataField;
						}
						stringBuilder2.Append(" AND ").Append(value2).Append("=")
							.Append(text6);
						val2.AddParameter(text6, item4.BaseControl.MCValue);
					}
				}
				if (num2 > 0 && text5.ToLower().Trim().IndexOf("where") < 0)
				{
					text5 += " WHERE 1=1";
				}
				string text7 = string.Format(text5, stringBuilder2.ToString());
				if (text7.Length == text5.Length)
				{
					text7 = text5 + stringBuilder2.ToString();
				}
				val2.CommandText = text7;
				DataTable dataTable3 = val2.ToDataTable();
				int num3 = 0;
				DataGridView dataGridView = item3.BaseControl as DataGridView;
				if (dataGridView != null)
				{
					foreach (DataGridViewRow selectedRow in dataGridView.SelectedRows)
					{
						selectedRow.Selected = false;
						num3 = selectedRow.Index;
					}
				}
				item3.BaseControl.BindDataSource = dataTable3;
				if (dataGridView != null)
				{
					if (dataGridView.Rows.Count > 0 && num3 < dataGridView.Rows.Count)
					{
						dataGridView.Rows[num3].Selected = true;
					}
					else if (dataGridView.Rows.Count > 0)
					{
						dataGridView.Rows[dataGridView.Rows.Count - 1].Selected = true;
					}
				}
				string format = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_SynchroData_Select_msg1"));
				LoggingService<Select>.Info((object)string.Format(format, dataTable3.Rows.Count - result));
			}
		}
	}
}
