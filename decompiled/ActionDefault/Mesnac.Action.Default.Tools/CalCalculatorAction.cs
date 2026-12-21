using System;
using System.Diagnostics;
using ICSharpCode.Core;
using Mesnac.Action.Base;

namespace Mesnac.Action.Default.Tools;

public class CalCalculatorAction : DatabaseAction, IAction
{
	public void Run(RuntimeParameter runtime)
	{
		((DatabaseAction)this).RunIni(runtime);
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo();
			processStartInfo.FileName = "calc.exe ";
			Process process = Process.Start(processStartInfo);
		}
		catch (Exception ex)
		{
			LoggingService<CalCalculatorAction>.Error((object)("调用系统计算器失败：" + ex.Message));
		}
	}
}
