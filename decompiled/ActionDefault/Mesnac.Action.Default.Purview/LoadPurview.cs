using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview;

public class LoadPurview : DatabaseAction, IAction
{
	private string caption = StringParser.Parse(ResourceService.GetString("Mesnac_Dialog_Caption"));

	private string _projectPath = Path.Combine(Application.StartupPath, "Data", "MCProject", "nodeForm");

	private List<FormPurview> listPurview = null;

	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		string text = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_LoadPurview_msg1"));
		string text2 = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_LoadPurview_msg2"));
		if (MessageBox.Show(text, text2, MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
		{
			return;
		}
		LoggingService<LoadPurview>.Debug((object)"通用方法——将权限窗体加载至数据库");
		DbHelper val = ((DatabaseAction)this).NewDbHelper((MCDbType)0);
		if (val == null)
		{
			return;
		}
		val.ClearParameter();
		val.CommandType = CommandType.Text;
		val.CommandText = "UPDATE BasForm SET DeleteFlag='1';UPDATE BasFormFunction SET DeleteFlag='1';";
		val.ExecuteNonQuery();
		listPurview = new List<FormPurview>();
		Dictionary<string, List<string>> projectCommands = XmlHandler.GetProjectCommands(Path.Combine(Application.StartupPath, "Data", "MCProject"));
		foreach (string key in projectCommands.Keys)
		{
			listPurview.Add(new FormPurview(string.Empty, key, key, "Command"));
		}
		if (Directory.Exists(_projectPath))
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(_projectPath);
			FileInfo[] files = directoryInfo.GetFiles("*.xml", SearchOption.AllDirectories);
			if (files.Length != 0)
			{
				FileInfo[] array = files;
				foreach (FileInfo fileInfo in array)
				{
					try
					{
						StreamReader streamReader = new StreamReader(fileInfo.FullName);
						string text3 = streamReader.ReadToEnd();
						streamReader.Close();
						text3 = "<DOCUMENT_ELEMENT FILE_NAME=\"" + Path.GetFileNameWithoutExtension(fileInfo.Name) + "\">" + text3 + "</DOCUMENT_ELEMENT>";
						XmlDocument xmlDocument = new XmlDocument();
						xmlDocument.LoadXml(text3);
						loadPurview(xmlDocument);
					}
					catch (Exception ex)
					{
						Console.Write(ex.Message);
					}
				}
			}
		}
		freshPurview(val);
		string text4 = StringParser.Parse(ResourceService.GetString("Mesnac_Action_Default_Purview_LoadPurview_msg3"));
		((BaseAction)this).ShowMsg(text4);
	}

	private void loadPurview(XmlDocument doc)
	{
		if (doc == null)
		{
			return;
		}
		XmlNode firstChild = doc.DocumentElement.FirstChild;
		if (firstChild != null)
		{
			FormPurview formPurview = new FormPurview(firstChild);
			if (!string.IsNullOrEmpty(formPurview.PurviewName) && !string.IsNullOrEmpty(formPurview.PurviewText) && !string.IsNullOrEmpty(formPurview.PurviewType))
			{
				listPurview.Add(formPurview);
			}
		}
	}

	private void freshPurview(DbHelper helper)
	{
		if (listPurview == null)
		{
			return;
		}
		helper.CommandType = CommandType.Text;
		foreach (FormPurview item in listPurview)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("IF EXISTS(SELECT * FROM BasForm WHERE FormName=@FormName)");
			stringBuilder.AppendLine("UPDATE BasForm SET FormText=@FormText, FormType=@FormType, DeleteFlag='0' OUTPUT inserted.GUID WHERE FormName=@FormName;");
			stringBuilder.AppendLine("ELSE");
			stringBuilder.AppendLine("INSERT INTO BasForm(GUID,FormName,FormText,FormType,DeleteFlag) OUTPUT inserted.GUID");
			stringBuilder.Append("VALUES(NEWID(),@FormName,@FormText,@FormType,'0');");
			helper.ClearParameter();
			helper.AddParameter("@FormName", (object)item.PurviewName);
			helper.AddParameter("@FormText", (object)item.PurviewText);
			helper.AddParameter("@FormType", (object)item.PurviewType);
			helper.CommandText = stringBuilder.ToString();
			string text = helper.ToScalar() as string;
			if (string.IsNullOrEmpty(text) || item.FunctionList == null || item.FunctionList.Count < 1)
			{
				continue;
			}
			foreach (FunctionPurview function in item.FunctionList)
			{
				freshFunction(function, helper, text);
			}
		}
	}

	private void freshFunction(FunctionPurview func, DbHelper helper, string formGUID)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("IF EXISTS(SELECT * FROM BasFormFunction WHERE FormGUID=@FormGUID AND FunctionName=@FunctionName)");
		stringBuilder.AppendLine("UPDATE BasFormFunction SET FunctionText=@FunctionText, FunctionType=@FunctionType, DeleteFlag='0' WHERE FormGUID=@FormGUID AND FunctionName=@FunctionName;");
		stringBuilder.AppendLine("ELSE");
		stringBuilder.AppendLine("INSERT INTO BasFormFunction(GUID,FormGUID,FunctionName,FunctionText,FunctionType,DeleteFlag)");
		stringBuilder.Append("VALUES(NEWID(),@FormGUID,@FunctionName,@FunctionText,@FunctionType,'0');");
		helper.ClearParameter();
		helper.AddParameter("@FormGUID", (object)formGUID);
		helper.AddParameter("@FunctionName", (object)func.PurviewName);
		helper.AddParameter("@FunctionText", (object)func.PurviewText);
		helper.AddParameter("@FunctionType", (object)func.PurviewType);
		helper.CommandText = stringBuilder.ToString();
		helper.ExecuteNonQuery();
	}
}
