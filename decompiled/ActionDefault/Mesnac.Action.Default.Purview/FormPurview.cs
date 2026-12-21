using System.Collections.Generic;
using System.Data;
using System.Xml;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview;

internal class FormPurview : APurview
{
	private List<FunctionPurview> listFunction = null;

	public List<FunctionPurview> FunctionList => listFunction;

	public FormPurview(XmlNode node)
	{
		if (node == null)
		{
			return;
		}
		XmlAttribute xmlAttribute = node.OwnerDocument.DocumentElement.Attributes["FILE_NAME"];
		if (xmlAttribute != null)
		{
			base.PurviewName = xmlAttribute.Value;
		}
		XmlNode xmlNode = node.SelectSingleNode("Property[@name=\"Text\"]");
		if (xmlNode != null)
		{
			base.PurviewText = xmlNode.InnerText;
		}
		xmlAttribute = node.Attributes["type"];
		if (xmlAttribute != null)
		{
			base.PurviewType = xmlAttribute.Value.Split(',')[0];
		}
		listFunction = new List<FunctionPurview>();
		XmlNodeList xmlNodeList = node.SelectNodes("//Property[@name=\"MCPurview\"]");
		foreach (XmlNode item in xmlNodeList)
		{
			if (!(item.ParentNode.Attributes["name"].Value == base.PurviewName) && !(item.InnerText.ToLower() != "true"))
			{
				FunctionPurview functionPurview = new FunctionPurview(item.ParentNode);
				if (!string.IsNullOrEmpty(functionPurview.PurviewName) && !string.IsNullOrEmpty(functionPurview.PurviewText) && !string.IsNullOrEmpty(functionPurview.PurviewType))
				{
					listFunction.Add(functionPurview);
				}
			}
		}
	}

	public FormPurview(string objId, string formName, string formText, string formType)
		: base(objId, formName, formText, formType)
	{
		listFunction = new List<FunctionPurview>();
	}

	public override DataTable GetPurviews(DbHelper dbhelper)
	{
		if (dbhelper == null)
		{
			return null;
		}
		dbhelper.ClearParameter();
		dbhelper.CommandType = CommandType.Text;
		dbhelper.CommandText = "SELECT GUID,FormName,FormText,FormType FROM BasForm WHERE DeleteFlag='0'";
		return dbhelper.ToDataTable();
	}
}
