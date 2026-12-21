using System.Data;
using System.Xml;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview;

internal class FunctionPurview : APurview
{
	public FunctionPurview(XmlNode node)
	{
		if (node == null)
		{
			return;
		}
		string text = string.Empty;
		string text2 = string.Empty;
		if (IsOwnerTabControl(node))
		{
			XmlNode tabControlOwner = GetTabControlOwner(node);
			int tabControlPages = GetTabControlPages(tabControlOwner);
			if (tabControlPages > 1)
			{
				XmlNode tabPageOwner = GetTabPageOwner(node);
				if (tabPageOwner != null)
				{
					XmlAttribute xmlAttribute = tabPageOwner.Attributes["name"];
					if (xmlAttribute != null)
					{
						text = xmlAttribute.Value;
					}
					XmlNode xmlNode = tabPageOwner.SelectSingleNode("Property[@name=\"Text\"]");
					if (xmlNode != null)
					{
						text2 = xmlNode.InnerText;
					}
				}
			}
		}
		XmlAttribute xmlAttribute2 = node.Attributes["name"];
		if (xmlAttribute2 != null)
		{
			if (string.IsNullOrEmpty(text))
			{
				base.PurviewName = xmlAttribute2.Value;
			}
			else
			{
				base.PurviewName = $"[{text}]{xmlAttribute2.Value}";
			}
		}
		XmlNode xmlNode2 = node.SelectSingleNode("Property[@name=\"Text\"]");
		if (xmlNode2 != null)
		{
			if (string.IsNullOrEmpty(text2))
			{
				base.PurviewText = xmlNode2.InnerText;
			}
			else
			{
				base.PurviewText = $"[{text2}]{xmlNode2.InnerText}";
			}
		}
		xmlAttribute2 = node.Attributes["type"];
		if (xmlAttribute2 != null)
		{
			base.PurviewType = xmlAttribute2.Value.Split(',')[0];
		}
	}

	public FunctionPurview(string objId, string functionName, string functionText, string functionType)
		: base(objId, functionName, functionText, functionType)
	{
	}

	public override DataTable GetPurviews(DbHelper dbhelper)
	{
		if (dbhelper == null)
		{
			return null;
		}
		dbhelper.ClearParameter();
		dbhelper.CommandType = CommandType.Text;
		dbhelper.CommandText = "SELECT GUID,FormGUID,FunctionName,FunctionText,FunctionType FROM BasFormFunction WHERE DeleteFlag='0'";
		return dbhelper.ToDataTable();
	}

	private bool IsOwnerTabControl(XmlNode node)
	{
		if (node != null && node.Attributes != null)
		{
			XmlAttribute xmlAttribute = node.Attributes["type"];
			if (xmlAttribute != null && xmlAttribute.Value != null && xmlAttribute.Value.StartsWith("System.Windows.Forms.TabControl"))
			{
				return true;
			}
			return IsOwnerTabControl(node.ParentNode);
		}
		return false;
	}

	private XmlNode GetTabControlOwner(XmlNode node)
	{
		if (node != null && node.Attributes != null)
		{
			XmlAttribute xmlAttribute = node.Attributes["type"];
			if (xmlAttribute != null && xmlAttribute.Value != null && xmlAttribute.Value.StartsWith("System.Windows.Forms.TabControl"))
			{
				return node;
			}
			return GetTabControlOwner(node.ParentNode);
		}
		return null;
	}

	private int GetTabControlPages(XmlNode node)
	{
		if (node != null)
		{
			int num = 0;
			XmlNodeList xmlNodeList = node.SelectNodes("Object");
			foreach (XmlNode item in xmlNodeList)
			{
				if (item.Attributes != null)
				{
					XmlAttribute xmlAttribute = item.Attributes["type"];
					if (xmlAttribute != null && xmlAttribute.Value.StartsWith("System.Windows.Forms.TabPage"))
					{
						num++;
					}
				}
			}
			return num;
		}
		return 0;
	}

	private XmlNode GetTabPageOwner(XmlNode node)
	{
		if (node != null)
		{
			if (node.Attributes != null)
			{
				XmlAttribute xmlAttribute = node.Attributes["type"];
				if (xmlAttribute != null && xmlAttribute.Value.StartsWith("System.Windows.Forms.TabPage"))
				{
					return node;
				}
				return GetTabPageOwner(node.ParentNode);
			}
			return null;
		}
		return null;
	}
}
