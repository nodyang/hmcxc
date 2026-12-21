using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Mesnac.Action.Base;
using Mesnac.Controls.Base;

namespace Mesnac.Action.Default.SynchroData;

public class LastActionRow : DatabaseAction
{
	public int Index
	{
		get
		{
			int result = 0;
			IBaseControl val = ((BaseAction)this).GetMCControlByKey("SelectRowIndexControl").FirstOrDefault();
			if (val != null)
			{
				int.TryParse(val.MCValue.ToString(), out result);
			}
			return result;
		}
		private set
		{
			IBaseControl val = ((BaseAction)this).GetMCControlByKey("SelectRowIndexControl").FirstOrDefault();
			if (val != null)
			{
				val.MCValue = value.ToString();
			}
		}
	}

	public LastActionRow(RuntimeParameter runtime, DbMCSource dbsource)
	{
		((DatabaseAction)this).RunIni(runtime);
		List<DbMCControl> allDbMCControls = ((DatabaseAction)this).GetAllDbMCControls();
		foreach (DbMCControl item in allDbMCControls)
		{
			if (item.DbMCSource != null && !(item.DbMCSource.DbMCKey != dbsource.DbMCKey) && item.BaseControl is DataGridView)
			{
				DataGridView dataGridView = item.BaseControl as DataGridView;
				if (dataGridView.SelectedRows.Count > 0)
				{
					Index = dataGridView.SelectedRows[0].Index;
				}
				else
				{
					Index = dataGridView.SelectedRows[0].Index;
				}
			}
		}
	}

	public LastActionRow(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
	}
}
