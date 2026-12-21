using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Action.Base;
using Mesnac.Basic;
using Mesnac.Codd.Session;

namespace Mesnac.Action.Default.Purview;

public class Login : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		LoggingService<Login>.Debug((object)"系统管理——执行系统登录");
		DbHelper val = ((DatabaseAction)this).NewDbHelper((MCDbType)0);
		Form form = new FrmSysLogin((DatabaseAction)(object)this, runtime);
		form.ShowDialog();
	}
}
