using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;
using Mesnac.Equips;
using Mesnac.Equips.BaseInfo;

namespace Mesnac.Action.Default.SynchroData;

public class EquipAutoSaveData : DatabaseAction, IAction
{
	private class RunningData
	{
		public DateTime RecordTime { get; private set; }

		public string Data { get; private set; }

		public RunningData(string data)
		{
			RecordTime = DateTime.Now;
			Data = data;
		}
	}

	private DbHelper dbHelper = null;

	private DateTime dt_lastSave = DateTime.Now;

	private int KeyMaxIndex = 0;

	private Dictionary<string, int> KeyIndex = new Dictionary<string, int>();

	private List<RunningData> SaveRunningDataList = new List<RunningData>();

	private static bool OnlyRun = false;

	private void RefreshKeyIndex(int ideep)
	{
		if (KeyIndex.Count == 0)
		{
			foreach (BaseEquip value in Factory.Instance.AllEquips.Values)
			{
				foreach (Group value2 in value.Group.Values)
				{
					foreach (Data value3 in value2.Data.Values)
					{
						if (value3.IsSave)
						{
							KeyIndex.Add(value3.KeyName, 0);
						}
					}
				}
			}
		}
		string commandText = "SELECT * FROM PptVariable";
		dbHelper.CommandType = CommandType.Text;
		dbHelper.CommandText = commandText;
		DataTable dataTable = dbHelper.ToDataTable();
		foreach (DataRow row in dataTable.Rows)
		{
			string key = row["VariableName"].ToString();
			int num = Convert.ToInt32(row["Seq"].ToString());
			if (KeyIndex.ContainsKey(key))
			{
				KeyIndex[key] = num;
				if (num > KeyMaxIndex)
				{
					KeyMaxIndex = num;
				}
			}
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, int> item in KeyIndex)
		{
			if (item.Value == 0)
			{
				list.Add(item.Key);
			}
		}
		if (ideep >= 1 || list.Count <= 0)
		{
			return;
		}
		foreach (string item2 in list)
		{
			dbHelper.ClearParameter();
			dbHelper.CommandText = "INSERT INTO PptVariable (VariableName) VALUES (@VariableName)";
			dbHelper.AddParameter("@VariableName", (object)item2);
			if (dbHelper.DbSession.ProviderFactory.GetType().FullName.Contains("OracleClientFactory"))
			{
				dbHelper.CommandText = "INSERT INTO PptVariable (VariableName) VALUES (:VariableName)";
				dbHelper.AddParameter("VariableName", (object)item2);
			}
			dbHelper.ExecuteNonQuery();
		}
		ideep++;
		RefreshKeyIndex(ideep);
	}

	private string DataValue(Dictionary<string, object> data)
	{
		string[] array = new string[KeyMaxIndex + 1];
		foreach (KeyValuePair<string, object> datum in data)
		{
			int value = 0;
			if (datum.Value != null && datum.Value != DBNull.Value && KeyIndex.TryGetValue(datum.Key, out value) && value > 0)
			{
				if (datum.Value is DataTable)
				{
					array[value] = (datum.Value as DataTable).TableName;
				}
				else
				{
					array[value] = datum.Value.ToString();
				}
			}
		}
		string text = ":";
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			if (string.IsNullOrWhiteSpace(array[i]))
			{
				stringBuilder.Append(string.Empty).Append(text);
			}
			else
			{
				stringBuilder.Append(array[i].Replace(text, string.Empty)).Append(text);
			}
		}
		return stringBuilder.ToString();
	}

	private void ReadData(object sender, ReadEventArgs e)
	{
		dt_lastSave = DateTime.Now;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<string, object> datum in e.Data)
		{
			dictionary.Add(datum.Key, datum.Value);
		}
		string data = DataValue(dictionary);
		SaveRunningDataList.Add(new RunningData(data));
		if (SaveRunningDataList.Count < 20)
		{
			return;
		}
		List<RunningData> list = new List<RunningData>();
		foreach (RunningData saveRunningData in SaveRunningDataList)
		{
			list.Add(saveRunningData);
		}
		SaveRunningDataList.Clear();
		StringBuilder stringBuilder = new StringBuilder("INSERT INTO PptRunningData(RecordTime,Data) VALUES ");
		dbHelper.ClearParameter();
		for (int i = 0; i < list.Count; i++)
		{
			RunningData runningData = list[i];
			if (i <= 0 || !($"{list[i - 1].RecordTime:yyyyMMddHHmmss}" == $"{runningData.RecordTime:yyyyMMddHHmmss}"))
			{
				string text = "@RecordTime" + i;
				string text2 = "@Data" + i;
				if (dbHelper.DbSession.ProviderFactory.GetType().FullName.Contains("OracleClientFactory"))
				{
					text = ":RecordTime" + i;
					text2 = ":Data" + i;
				}
				stringBuilder.Append(" (").Append(text).Append(",")
					.Append(text2)
					.Append(")");
				if (i < list.Count - 1)
				{
					stringBuilder.AppendLine(",");
				}
				dbHelper.AddParameter(text, (object)runningData.RecordTime);
				dbHelper.AddParameter(text2, (object)runningData.Data);
			}
		}
		dbHelper.CommandText = stringBuilder.ToString();
		dbHelper.ExecuteNonQuery();
	}

	public void Run(RuntimeParameter runtime)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		if (OnlyRun)
		{
			return;
		}
		OnlyRun = true;
		dbHelper = ((DatabaseAction)this).NewDbHelper((MCDbType)0);
		dbHelper.OpenConnection(false);
		RefreshKeyIndex(0);
		BaseEquip val = null;
		foreach (BaseEquip value in Factory.Instance.AllEquips.Values)
		{
			if (val == null)
			{
				val = value;
			}
			else if (value.Main.ReadHz < val.Main.ReadHz)
			{
				val = value;
			}
		}
		if (val != null)
		{
			val.EquipReadData += new ReadDataHandler(ReadData);
		}
	}
}
