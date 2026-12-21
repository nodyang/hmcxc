using System.Data;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview;

internal abstract class APurview : IPurview
{
	public string GUID { get; set; }

	public string PurviewName { get; set; }

	public string PurviewText { get; set; }

	public string PurviewType { get; set; }

	protected APurview()
	{
	}

	public APurview(string GUID, string purviewName, string purviewText, string purviewType)
	{
		this.GUID = GUID;
		PurviewName = purviewName;
		PurviewText = purviewText;
		PurviewType = purviewType;
	}

	public abstract DataTable GetPurviews(DbHelper dbhelper);
}
