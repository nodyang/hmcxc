using System.Diagnostics;
using System.Windows.Forms;
using Mesnac.Action.Base;

namespace Mesnac.Action.Default.Purview;

public class ReLogin : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		Process.Start(Application.ExecutablePath);
		Process.GetCurrentProcess().Kill();
	}
}
