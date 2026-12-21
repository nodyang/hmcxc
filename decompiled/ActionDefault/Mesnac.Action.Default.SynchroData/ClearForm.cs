using Mesnac.Action.Base;

namespace Mesnac.Action.Default.SynchroData;

public class ClearForm : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		((DatabaseAction)this).RunIni(runtime);
		foreach (DbMCControl allDbMCControl in ((DatabaseAction)this).GetAllDbMCControls())
		{
			if (!string.IsNullOrWhiteSpace(allDbMCControl.DesignSource) && !string.IsNullOrWhiteSpace(allDbMCControl.DataTable) && !string.IsNullOrWhiteSpace(allDbMCControl.DataField) && (int)allDbMCControl.BaseControl.DbOptionType == 2 && allDbMCControl.BaseControl != runtime.Sender)
			{
				allDbMCControl.BaseControl.MCValue = null;
			}
		}
	}
}
