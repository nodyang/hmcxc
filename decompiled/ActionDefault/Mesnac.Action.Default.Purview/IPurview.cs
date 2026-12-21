using System.Data;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview;

internal interface IPurview
{
	DataTable GetPurviews(DbHelper dbhelper);
}
