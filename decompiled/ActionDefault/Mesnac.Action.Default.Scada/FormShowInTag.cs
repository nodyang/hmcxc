using System;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Controls.Default;
using Mesnac.Gui.Common;

namespace Mesnac.Action.Default.Scada;

public class FormShowInTag : DatabaseAction, IAction
{
	private RuntimeParameter _runtime;

	private MCStepShow mCStepShow;

	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		_runtime = runtime;
		string text = _runtime.Sender.GetType().ToString();
		if (text == "Mesnac.Controls.Default.MCStepShow")
		{
			object sender = runtime.Sender;
			mCStepShow = (MCStepShow)((sender is MCStepShow) ? sender : null);
			string bindingParam = mCStepShow.BindingParam;
			if (!string.IsNullOrEmpty(bindingParam))
			{
				try
				{
					TreeNode firstNodeByNodeName = TreeViewHelper.GetFirstNodeByNodeName(RunEngine.Instance.Tree, bindingParam);
					RunEngine.Instance.Simulation(firstNodeByNodeName, (FormShowType)1, new object[0]);
					return;
				}
				catch (Exception ex)
				{
					LoggingService<FormShowInPanel>.Warn((object)string.Format(ex.Message));
					return;
				}
			}
			LoggingService<FormShowInPanel>.Warn((object)$"绑定文件名错误！");
		}
		else
		{
			MessageBox.Show("Action绑定错误");
		}
	}
}
