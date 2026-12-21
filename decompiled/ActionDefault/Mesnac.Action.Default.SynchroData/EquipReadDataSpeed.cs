using System;
using System.Linq;
using Mesnac.Action.Base;
using Mesnac.Controls.Base;
using Mesnac.Equips;

namespace Mesnac.Action.Default.SynchroData;

public class EquipReadDataSpeed : DatabaseAction, IAction
{
	private class SelectParameters
	{
		private double _playspeed = 1.0;

		public DateTime? StartTime { get; set; }

		public DateTime? EndTime { get; set; }

		public double PlaySpeed
		{
			get
			{
				return _playspeed;
			}
			set
			{
				_playspeed = value;
				if (_playspeed <= 0.0)
				{
					_playspeed = 0.0;
				}
			}
		}

		public int SearchCount { get; set; }

		public SelectParameters()
		{
			StartTime = null;
			EndTime = null;
			PlaySpeed = 1.0;
			SearchCount = 0;
		}

		public object[] ToData()
		{
			return new object[3] { StartTime, EndTime, PlaySpeed };
		}
	}

	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		SelectParameters selectParameters = new SelectParameters();
		IBaseControl val = ((BaseAction)this).GetAllFormMCControlByKey("StartDate").FirstOrDefault();
		IBaseControl val2 = ((BaseAction)this).GetAllFormMCControlByKey("EndDate").FirstOrDefault();
		IBaseControl val3 = ((BaseAction)this).GetAllFormMCControlByKey("StartTime").FirstOrDefault();
		IBaseControl val4 = ((BaseAction)this).GetAllFormMCControlByKey("EndTime").FirstOrDefault();
		if (val3 != null && val4 != null && val != null && val2 != null)
		{
			selectParameters.StartTime = Convert.ToDateTime(Convert.ToDateTime(val.MCValue).ToString("yyyy-MM-dd") + " " + Convert.ToDateTime(val3.MCValue).ToString("HH:mm:ss"));
			selectParameters.EndTime = Convert.ToDateTime(Convert.ToDateTime(val2.MCValue).ToString("yyyy-MM-dd") + " " + Convert.ToDateTime(val4.MCValue).ToString("HH:mm:ss"));
		}
		double result = 1.0;
		if (!double.TryParse(runtime.Parameters, out result))
		{
			return;
		}
		selectParameters.PlaySpeed = result;
		foreach (BaseEquip value in Factory.Instance.AllEquips.Values)
		{
			if (((object)value).GetType().FullName.StartsWith("Mesnac.Equip.Display"))
			{
				value.Write(0, 0, selectParameters.ToData());
			}
		}
	}
}
