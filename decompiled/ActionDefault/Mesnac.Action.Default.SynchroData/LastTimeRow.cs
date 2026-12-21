using System.Windows.Forms;
using Mesnac.Action.Base;
using Mesnac.Controls.Base;

namespace Mesnac.Action.Default.SynchroData;

public class LastTimeRow : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		foreach (IBaseControl allMCControl in ((BaseAction)this).GetAllMCControls())
		{
			DataGridView dataGridView = runtime.Sender as DataGridView;
			if (dataGridView == null && allMCControl is DataGridView)
			{
				dataGridView = allMCControl as DataGridView;
			}
			if (dataGridView == null)
			{
				continue;
			}
			if (dataGridView.Rows.Count > 0)
			{
				LastActionRow lastActionRow = new LastActionRow(runtime);
				int index = lastActionRow.Index;
				if (dataGridView.Rows.Count > index)
				{
					dataGridView.Rows[index].Selected = true;
				}
				else
				{
					dataGridView.Rows[0].Selected = true;
				}
			}
			if (!(runtime.Sender is DataGridView))
			{
				continue;
			}
			break;
		}
	}
}
