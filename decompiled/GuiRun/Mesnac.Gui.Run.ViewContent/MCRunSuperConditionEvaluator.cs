using ICSharpCode.Core;
using Mesnac.Basic;

namespace Mesnac.Gui.Run.ViewContent;

public class MCRunSuperConditionEvaluator : IConditionEvaluator
{
	public bool IsValid(object owner, Condition condition)
	{
		if (UserInfo.Instance.RoleGUID == "-99" || UserInfo.Instance.RoleGUID == "-1")
		{
			return true;
		}
		return false;
	}
}
