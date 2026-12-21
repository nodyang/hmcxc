using System;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Controls.Default;
using Mesnac.Gui.Common;

namespace Mesnac.Action.Default.Scada;

public class FormShowInPanel : DatabaseAction, IAction
{
	private RuntimeParameter _runtime;

	private MCStepShow mCStepShow = null;

	private Panel _formShowP = null;

	private MCToolStripButton mCToolStripButton = null;

	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		_runtime = runtime;
		_runtime.BaseControl.MCEnabled = false;
		string text = _runtime.Sender.GetType().ToString();
		if (text == "Mesnac.Controls.Default.MCStepShow")
		{
			object sender = runtime.Sender;
			mCStepShow = (MCStepShow)((sender is MCStepShow) ? sender : null);
		}
		else
		{
			if (!(text == "Mesnac.Controls.Default.MCToolStripButton"))
			{
				MessageBox.Show("Action绑定错误");
				return;
			}
			object sender2 = runtime.Sender;
			mCToolStripButton = (MCToolStripButton)((sender2 is MCToolStripButton) ? sender2 : null);
		}
		string text2 = null;
		if (mCStepShow != null)
		{
			text2 = mCStepShow.BindingParam;
			if (string.IsNullOrEmpty(text2))
			{
				LoggingService<FormShowInPanel>.Warn((object)$"绑定文件名错误！");
				return;
			}
			foreach (Control control in ((Control)(object)mCStepShow).Parent.Controls)
			{
				if (control.GetType().Name == "Panel")
				{
					_formShowP = control as Panel;
					if (_formShowP.Name == "showFormPanel")
					{
						break;
					}
				}
			}
			if (_formShowP == null)
			{
				MessageBox.Show("画面缺少名为showFormPanel的容器控件");
				return;
			}
			_formShowP.Controls.Clear();
		}
		else if (mCToolStripButton != null)
		{
			text2 = mCToolStripButton.BindingParam;
			if (string.IsNullOrEmpty(text2))
			{
				LoggingService<FormShowInPanel>.Warn((object)$"绑定文件名错误！");
				return;
			}
			Control thisFormControlById = ((BaseAction)this).GetThisFormControlById("showCPDFormPanel");
			if (thisFormControlById == null)
			{
				MessageBox.Show("画面缺少名为showCPDFormPanel的容器控件");
				return;
			}
			_formShowP = thisFormControlById as Panel;
			_formShowP.Controls.Clear();
		}
		try
		{
			TreeNode firstNodeByNodeName = TreeViewHelper.GetFirstNodeByNodeName(RunEngine.Instance.Tree, text2);
			RunEngine.Instance.SimulationInPanel(firstNodeByNodeName, (FormShowType)2, _formShowP);
		}
		catch (Exception ex)
		{
			LoggingService<FormShowInPanel>.Warn((object)string.Format(ex.Message));
		}
		finally
		{
			_runtime.BaseControl.MCEnabled = true;
			if (_runtime.Sender is ToolStripButton)
			{
				(_runtime.Sender as ToolStripButton).Checked = false;
			}
		}
	}
}
