using System;
using System.Data;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default;

public class DefaultAction : DatabaseAction
{
	public void DBLog(int shiftId, string shiftName, string userGUId, string userName, string formGUID, string formText, string functionGUID, string functionText, string performResult, string worktype, string operdest, string remark)
	{
		try
		{
			DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
			if (dbHelper == null)
			{
				LoggingService<DefaultAction>.Error((object)"获取本地数据连接失败...");
				return;
			}
			dbHelper.ClearParameter();
			dbHelper.CommandType = CommandType.Text;
			string commandText = "INSERT INTO SysLog(GUID,ShiftID,ShiftName,UserGUID,UserName,FormGUID,FormText,FunctionGUID,FunctionText,PerformResult,WorkType,OperDest,Remark,RecordTime,IsUpFlag) \r\n                              VALUES(@GUID,@ShiftID,@ShiftName,@UserGUID,@UserName,@FormGUID,@FormText,@FunctionGUID,@FunctionText,@PerformResult,@WorkType,@OperDest,@Remark,@RecordTime,@IsUpFlag)";
			dbHelper.CommandText = commandText;
			dbHelper.AddParameter("@GUID", (object)Guid.NewGuid().ToString().ToUpper());
			dbHelper.AddParameter("@ShiftName", (object)shiftName);
			dbHelper.AddParameter("@ShiftID", (object)shiftId);
			dbHelper.AddParameter("@UserGUID", (object)userGUId);
			dbHelper.AddParameter("@UserName", (object)userName);
			dbHelper.AddParameter("@FormGUID", (object)formGUID);
			dbHelper.AddParameter("@FormText", (object)formText);
			dbHelper.AddParameter("@FunctionGUID", (object)functionGUID);
			dbHelper.AddParameter("@FunctionText", (object)functionText);
			dbHelper.AddParameter("@PerformResult", (object)performResult);
			dbHelper.AddParameter("@WorkType", (object)worktype);
			dbHelper.AddParameter("@OperDest", (object)operdest);
			dbHelper.AddParameter("@Remark", (object)remark);
			dbHelper.AddParameter("@RecordTime", (object)DateTime.Now);
			dbHelper.AddParameter("@IsUpFlag", (object)0);
			dbHelper.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			LoggingService<DefaultAction>.Error((object)("数据库日志记录异常：" + ex.Message), ex);
		}
	}

	public void DBLog(int shiftId, string shiftName, string formGUID, string formText, string functionGUID, string functionText, string performResult, string worktype, string operdest, string remark)
	{
		DBLog(shiftId, shiftName, UserInfo.Instance.UserGUID, UserInfo.Instance.UserName, formGUID, formText, functionGUID, functionText, performResult, worktype, operdest, remark);
	}

	public void DBLog(int shiftId, string shiftName, string formGUID, string formText, string functionGUID, string functionText, string performResult)
	{
		DBLog(shiftId, shiftName, UserInfo.Instance.UserGUID, UserInfo.Instance.UserName, formGUID, formText, functionGUID, functionText, performResult, formText, functionText, string.Empty);
	}

	public void DBLog(string formGUID, string formText, string functionGUID, string functionText, string performResult, string worktype, string operdest, string remark)
	{
		int shiftID = GetShiftID();
		string shiftNameByID = GetShiftNameByID(shiftID);
		DBLog(shiftID, shiftNameByID, UserInfo.Instance.UserGUID, UserInfo.Instance.UserName, formGUID, formText, functionGUID, functionText, performResult, worktype, operdest, remark);
	}

	public void DBLog(string formGUID, string formText, string functionGUID, string functionText, string performResult, string worktype)
	{
		DBLog(formGUID, formText, functionGUID, functionText, performResult, worktype, formText, functionText);
	}

	public void DBLog(string formGUID, string formText, string functionGUID, string functionText)
	{
		DBLog(formGUID, formText, functionGUID, functionText, formText, functionText);
	}

	public void DBLog(string operateType, string caption, string content)
	{
		DBLog(((BaseAction)this).FormGUID, ((BaseAction)this).FormText, ((BaseAction)this).FunctionGUID, ((BaseAction)this).FunctionText, string.Empty, operateType, caption, content);
	}

	public void DBLog(string content)
	{
		DBLog(((BaseAction)this).FormGUID, ((BaseAction)this).FormText, ((BaseAction)this).FunctionGUID, ((BaseAction)this).FunctionText, string.Empty, ((BaseAction)this).FormText, ((BaseAction)this).FunctionText, content);
	}

	public bool ExistsKey(string key)
	{
		try
		{
			DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
			if (dbHelper == null)
			{
				LoggingService<DefaultAction>.Error((object)"获取SysKeyValue表中对应键的值失败：获取本地数据连接失败！");
				return false;
			}
			dbHelper.CommandType = CommandType.Text;
			dbHelper.ClearParameter();
			string commandText = "select count(1) from SysKeyValue where ssKey = @ssKey";
			dbHelper.CommandText = commandText;
			dbHelper.AddParameter("@ssKey", (object)key);
			object obj = dbHelper.ToScalar();
			if (obj == null || obj == DBNull.Value || Convert.ToInt32(obj) <= 0)
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			LoggingService<DefaultAction>.Error((object)("获取SysKeyValue表中对应键的值失败：" + ex.Message), ex);
			return false;
		}
	}

	public string GetSysValue(string key)
	{
		try
		{
			DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
			if (dbHelper == null)
			{
				LoggingService<DefaultAction>.Error((object)"获取SysKeyValue表中对应键的值失败：获取本地数据连接失败！");
				return string.Empty;
			}
			dbHelper.CommandType = CommandType.Text;
			dbHelper.ClearParameter();
			string commandText = "select top 1 ssValue from SysKeyValue where ssKey = @ssKey";
			dbHelper.CommandText = commandText;
			dbHelper.AddParameter("@ssKey", (object)key);
			object obj = dbHelper.ToScalar();
			if (obj == null || obj == DBNull.Value)
			{
				return string.Empty;
			}
			return obj.ToString();
		}
		catch (Exception ex)
		{
			LoggingService<DefaultAction>.Error((object)("获取SysKeyValue表中对应键的值失败：" + ex.Message), ex);
			return string.Empty;
		}
	}

	public string GetSysValue(string key, string defaultValue)
	{
		if (ExistsKey(key))
		{
			string sysValue = GetSysValue(key);
			if (string.IsNullOrEmpty(sysValue))
			{
				return defaultValue;
			}
			return sysValue;
		}
		return defaultValue;
	}

	public int GetSysValue(string key, int defaultValue)
	{
		if (ExistsKey(key))
		{
			string sysValue = GetSysValue(key);
			int result = defaultValue;
			if (int.TryParse(sysValue, out result))
			{
				return result;
			}
			return defaultValue;
		}
		return defaultValue;
	}

	public bool GetSysValue(string key, bool defaultValue)
	{
		if (ExistsKey(key))
		{
			string sysValue = GetSysValue(key);
			bool result = defaultValue;
			if (bool.TryParse(sysValue, out result))
			{
				return result;
			}
			return defaultValue;
		}
		return defaultValue;
	}

	public float GetSysValue(string key, float defaultValue)
	{
		if (ExistsKey(key))
		{
			string sysValue = GetSysValue(key);
			float result = defaultValue;
			if (float.TryParse(sysValue, out result))
			{
				return result;
			}
			return defaultValue;
		}
		return defaultValue;
	}

	public double GetSysValue(string key, double defaultValue)
	{
		if (ExistsKey(key))
		{
			string sysValue = GetSysValue(key);
			double result = defaultValue;
			if (double.TryParse(sysValue, out result))
			{
				return result;
			}
			return defaultValue;
		}
		return defaultValue;
	}

	public static DataTable GetShiftData()
	{
		DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
		if (dbHelper == null)
		{
			throw new Exception(LanguageHelper.DataBaseConnectError);
		}
		string text = "SELECT * FROM Pmt_Shiftime order by Shift_id";
		return dbHelper.GetDataTableBySql(text);
	}

	public static int GetShiftID()
	{
		string text = "";
		string text2 = "";
		int result = 0;
		string text3 = DateTime.Now.ToString("HHmm");
		DataTable shiftData = GetShiftData();
		if (shiftData != null)
		{
			for (int i = 0; i < shiftData.Rows.Count; i++)
			{
				text = shiftData.Rows[i]["Shift_st"].ToString();
				text2 = shiftData.Rows[i]["Shift_et"].ToString();
				result = int.Parse(shiftData.Rows[i]["Shift_id"].ToString());
				if (text.CompareTo(text2) < 0)
				{
					if (text3.CompareTo(text) == 1 && text3.CompareTo(text2) == -1)
					{
						return result;
					}
				}
				else if (text3.CompareTo(text) == 1 || text3.CompareTo(text2) == -1)
				{
					return result;
				}
			}
		}
		return result;
	}

	public static string GetShiftNameByID(int shiftID)
	{
		DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
		if (dbHelper == null)
		{
			throw new Exception(LanguageHelper.DataBaseConnectError);
		}
		string commandText = "SELECT Shift_name FROM Pmt_Shiftime WHERE Shift_id = @ShiftID";
		dbHelper.ClearParameter();
		dbHelper.CommandType = CommandType.Text;
		dbHelper.CommandText = commandText;
		dbHelper.AddParameter("@ShiftID", (object)shiftID);
		object obj = dbHelper.ToScalar();
		if (obj != null)
		{
			return Convert.ToString(obj);
		}
		return null;
	}
}
