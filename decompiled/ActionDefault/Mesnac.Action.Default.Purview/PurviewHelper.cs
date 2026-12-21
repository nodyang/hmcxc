using System;
using System.Data;
using ICSharpCode.Core;
using Mesnac.Basic;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview;

public class PurviewHelper
{
	public static bool IsExistsSeqIndex(string seqIndex)
	{
		DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
		if (dbHelper == null)
		{
			throw new Exception(LanguageHelper.DataBaseConnectError);
		}
		string commandText = "SELECT COUNT(GUID) FROM BasRole WHERE SeqIndex = @SeqIndex";
		dbHelper.ClearParameter();
		dbHelper.CommandType = CommandType.Text;
		dbHelper.CommandText = commandText;
		dbHelper.AddParameter("@SeqIndex", (object)seqIndex);
		object obj = dbHelper.ToScalar();
		if (obj != null && obj != DBNull.Value)
		{
			int result = 0;
			if (int.TryParse(obj.ToString(), out result) && result > 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsExistsRoleName(string roleName)
	{
		DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
		if (dbHelper == null)
		{
			throw new Exception(LanguageHelper.DataBaseConnectError);
		}
		string commandText = "SELECT COUNT(GUID) FROM BasRole WHERE RoleName = @RoleName";
		dbHelper.ClearParameter();
		dbHelper.CommandType = CommandType.Text;
		dbHelper.CommandText = commandText;
		dbHelper.AddParameter("@RoleName", (object)roleName);
		object obj = dbHelper.ToScalar();
		if (obj != null && obj != DBNull.Value)
		{
			int result = 0;
			if (int.TryParse(obj.ToString(), out result) && result > 0)
			{
				return true;
			}
		}
		return false;
	}

	public static DataTable GetRoleListForSelect()
	{
		DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
		if (dbHelper == null)
		{
			LoggingService<PurviewHelper>.Error((object)"获取数据连接失败，请检查数据库连接字符串是否正确!");
			throw new Exception(LanguageHelper.DataBaseConnectError);
		}
		string format = "SELECT '' AS GUID, '0' AS SeqIndex, '{0}' AS RoleName\r\n                              UNION ALL\r\n                             SELECT GUID, SeqIndex, RoleName FROM BasRole WHERE DeleteFlag = '0' ORDER BY SeqIndex";
		format = string.Format(format, LanguageHelper.PleaseSelect);
		return dbHelper.GetDataTableBySql(format);
	}

	public static DataTable GetClassListForSelect()
	{
		DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
		if (dbHelper == null)
		{
			LoggingService<PurviewHelper>.Error((object)"获取数据连接失败，请检查数据库连接字符串是否正确!");
			throw new Exception(LanguageHelper.DataBaseConnectError);
		}
		string format = "SELECT '' AS GUID, 0 AS ClassID, '{0}' AS ClassName\r\n                              UNION ALL\r\n                              SELECT GUID, ClassID, ClassName FROM PptClass WHERE UseFlag = '1' ORDER BY ClassID";
		format = string.Format(format, LanguageHelper.PleaseSelect);
		return dbHelper.GetDataTableBySql(format);
	}

	public static bool IsExistsSeqIndex2(string seqIndex)
	{
		DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
		if (dbHelper == null)
		{
			throw new Exception(LanguageHelper.DataBaseConnectError);
		}
		string commandText = "SELECT COUNT(GUID) FROM BasUser WHERE SeqIndex = @SeqIndex";
		dbHelper.ClearParameter();
		dbHelper.CommandType = CommandType.Text;
		dbHelper.CommandText = commandText;
		dbHelper.AddParameter("@SeqIndex", (object)seqIndex);
		object obj = dbHelper.ToScalar();
		if (obj != null && obj != DBNull.Value)
		{
			int result = 0;
			if (int.TryParse(obj.ToString(), out result) && result > 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsExistsUserName(string userName)
	{
		DbHelper dbHelper = DataSourceFactory.Instance.GetDbHelper((MCDbType)0);
		if (dbHelper == null)
		{
			throw new Exception(LanguageHelper.DataBaseConnectError);
		}
		string commandText = "SELECT COUNT(GUID) FROM BasUser WHERE UserName = @UserName";
		dbHelper.ClearParameter();
		dbHelper.CommandType = CommandType.Text;
		dbHelper.CommandText = commandText;
		dbHelper.AddParameter("@UserName", (object)userName);
		object obj = dbHelper.ToScalar();
		if (obj != null && obj != DBNull.Value)
		{
			int result = 0;
			if (int.TryParse(obj.ToString(), out result) && result > 0)
			{
				return true;
			}
		}
		return false;
	}
}
