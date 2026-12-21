using ICSharpCode.Core;
using Mesnac.Basic;

namespace Mesnac.Gui.Run.ViewContent;

public class TestCommand : AbstractCommand
{
	public override void Run()
	{
		LoggingService<TestCommand>.Debug("测试命令执行..." + Owner.ToString());
		LoggingService<TestCommand>.Debug("RoleId = " + UserInfo.Instance.RoleGUID);
		LoggingService<TestCommand>.Debug("UserId = " + UserInfo.Instance.UserGUID);
		LoggingService<TestCommand>.Debug("UserName = " + UserInfo.Instance.UserName);
	}
}
