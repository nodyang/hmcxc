using System.Collections.Generic;
using System.Windows.Forms;
using Mesnac.Action.Base;

namespace Mesnac.Action.Default.SynchroData;

public class SelectRow : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		bool flag = false;
		List<DbMCControl> allDbMCControls = ((DatabaseAction)this).GetAllDbMCControls();
		foreach (DbMCControl item in allDbMCControls)
		{
			DataGridView dataGridView = runtime.Sender as DataGridView;
			DbMCControl val = null;
			if (dataGridView != null)
			{
				flag = true;
			}
			if (!flag && item.BaseControl is DataGridView)
			{
				val = item;
				dataGridView = item.BaseControl as DataGridView;
			}
			if (dataGridView == null)
			{
				continue;
			}
			if (flag)
			{
				foreach (DbMCControl item2 in allDbMCControls)
				{
					if ((object)item2.BaseControl == dataGridView)
					{
						val = item2;
						break;
					}
				}
			}
			if (dataGridView.SelectedRows.Count == 0 || val == null || dataGridView == null)
			{
				continue;
			}
			DataGridViewRow dataGridViewRow = dataGridView.SelectedRows[0];
			foreach (DataGridViewCell cell in dataGridViewRow.Cells)
			{
				if (cell.Displayed)
				{
					dataGridView.CurrentCell = cell;
					break;
				}
			}
			foreach (DbMCControl allDbMCControl in ((DatabaseAction)this).GetAllDbMCControls())
			{
				if (allDbMCControl.DbMCSource == null || !(allDbMCControl.DbMCSource.DbMCKey == val.DbMCKey) || allDbMCControl == item || !((BaseAction)this).DbOptionTypesIsModify(allDbMCControl.BaseControl) || string.IsNullOrWhiteSpace(allDbMCControl.DataField))
				{
					continue;
				}
				try
				{
					foreach (DataGridViewColumn column in dataGridView.Columns)
					{
						if (column.DataPropertyName == allDbMCControl.DataField)
						{
							allDbMCControl.BaseControl.MCValue = dataGridViewRow.Cells[column.Index].Value;
							break;
						}
					}
				}
				catch
				{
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
