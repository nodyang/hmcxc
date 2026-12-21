using System.Windows.Forms;
using Mesnac.Action.Base;
using Mesnac.Controls.Base;

namespace Mesnac.Action.Default.SynchroData;

public class LastRow : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		string text = string.Empty;
		if (runtime.Sender is IBaseControl)
		{
			object sender = runtime.Sender;
			text = ((IBaseControl)((sender is IBaseControl) ? sender : null)).MCDataSourceID;
		}
		foreach (IBaseControl allMCControl in ((BaseAction)this).GetAllMCControls())
		{
			if (!string.IsNullOrEmpty(text) && allMCControl.MCDataSourceID != text)
			{
				continue;
			}
			DataGridView dataGridView = runtime.Sender as DataGridView;
			if (dataGridView == null && allMCControl is DataGridView)
			{
				dataGridView = allMCControl as DataGridView;
			}
			if (dataGridView != null)
			{
				if (dataGridView.Rows.Count > 0)
				{
					dataGridView.Rows[dataGridView.Rows.Count - 1].Selected = true;
					dataGridView.FirstDisplayedScrollingRowIndex = dataGridView.Rows.Count - 1;
				}
				if (runtime.Sender is DataGridView)
				{
					break;
				}
			}
		}
	}
}
