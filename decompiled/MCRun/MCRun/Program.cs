using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Threading;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Basic;
using Mesnac.Core.Service;
using Mesnac.Gui.Common;
using Mesnac.Gui.Run;
using Mesnac.Gui.Run.Global;
using Mesnac.Gui.Workbench;
using Mesnac.PlugIn.Pad;

namespace MCRun;

internal class Program
{
	[STAThread]
	private static void Main(string[] args)
	{
		if (ProcessHelper.HaveRunningInstance())
		{
			MessageBoxTimeOut.Show("The application is running, Please be patient...", "Caption", 2000);
			Application.Exit();
			return;
		}
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		MesnacServiceManager.Init();
		MesnacServiceManager.Instance.LoggingService.Info("软件授权...");
		if (!Register.IsExist("MCRun") || Register.GetRegData("MCRun") != Register.GetRegCode())
		{
			FrmRegister frmRegister = new FrmRegister();
			frmRegister.ShowDialog();
			if (frmRegister.DialogResult == DialogResult.Cancel)
			{
				Application.Exit();
				return;
			}
		}
		LoggingService<Program>.Info("starting the application...");
		Assembly assembly = typeof(Program).Assembly;
		FileUtility.ApplicationRootPath = Path.GetDirectoryName(assembly.Location);
		CoreStartup coreStartup = new CoreStartup("MCRun");
		coreStartup.ConfigDirectory = Path.Combine(FileUtility.ApplicationRootPath, "Data", "Config");
		LoggingService<Program>.Info("starting core services...");
		coreStartup.StartCoreServices();
		ResourceService.RegisterNeutralStrings(new ResourceManager("MCRun.Properties.SDRes", assembly));
		ResourceService.RegisterNeutralImages(new ResourceManager("MCRun.Properties.SDRes", assembly));
		ResourceService.RegisterNeutralStrings(new ResourceManager("MCRun.Properties.MesnacResource", assembly));
		ResourceService.RegisterNeutralImages(new ResourceManager("MCRun.Properties.MesnacResource", assembly));
		ResourceService.RegisterNeutralStrings(new ResourceManager("MCRun.Properties.Mesnac.Common", assembly));
		ResourceService.RegisterNeutralImages(new ResourceManager("MCRun.Properties.Mesnac.Common", assembly));
		ResourceService.RegisterNeutralStrings(new ResourceManager("MCRun.Properties.Mesnac.Run", assembly));
		ResourceService.RegisterNeutralImages(new ResourceManager("MCRun.Properties.Mesnac.Run", assembly));
		ResourceService.RegisterNeutralStrings(new ResourceManager("MCRun.Properties.Mesnac.Controls.Default", assembly));
		ResourceService.RegisterNeutralImages(new ResourceManager("MCRun.Properties.Mesnac.Controls.Default", assembly));
		ResourceService.RegisterNeutralStrings(new ResourceManager("MCRun.Properties.Mesnac.Action.Default", assembly));
		ResourceService.RegisterNeutralImages(new ResourceManager("MCRun.Properties.Mesnac.Action.Default", assembly));
		ResourceService.RegisterNeutralStrings(new ResourceManager("MCRun.Properties.Mesnac.Action.ChemicalWeighing", assembly));
		ResourceService.RegisterNeutralImages(new ResourceManager("MCRun.Properties.Mesnac.Action.ChemicalWeighing", assembly));
		ResourceService.RegisterNeutralStrings(new ResourceManager("MCRun.Properties.Mesnac.Action.Feeding", assembly));
		ResourceService.RegisterNeutralImages(new ResourceManager("MCRun.Properties.Mesnac.Action.Feeding", assembly));
		AddInTree.Doozers.TryAdd("Pad", new PadDoozer());
		LoggingService<Program>.Debug("searching plugins...");
		coreStartup.AddAddInsFromDirectory(Path.Combine(FileUtility.ApplicationRootPath, "Data", "SharpPlugIn"));
		LoggingService<Program>.Debug("loadding plugins...");
		coreStartup.RunInitialization();
		string text = PropertyService.Get("cultureName", "zh-CN");
		if (!string.IsNullOrEmpty(text))
		{
			CultureInfo currentUICulture = new CultureInfo(text);
			Thread.CurrentThread.CurrentUICulture = currentUICulture;
		}
		LoggingService<Program>.Debug("initializing workbench...");
		WorkbenchSingleton.InitFinished += delegate
		{
			LoggingService<Program>.Debug("initializing run engine...");
			string projectPath = Path.Combine(Application.StartupPath, AppConfigHandler.Instance.MCProjectPath);
			if (RunEngine.Instance.Init(projectPath, isAutoRun: true, isControlPurview: true, isResetDataSource: true))
			{
				AppConfigHandler.Instance.InitCustomerMenuAndToolStrip(WorkbenchSingleton.Workbench.TopMenu, WorkbenchSingleton.Workbench.ToolStrip);
			}
			LoggingService<Program>.Debug("starting communication server...");
		};
		WorkbenchSingleton.InitializeWorkbench();
		LoggingService<Program>.Debug("starting workbench...");
		Form form = WorkbenchSingleton.Workbench as Form;
		form.Icon = new Icon("runner.ico");
		WorkbenchSingleton.Workbench.CloseFlag = true;
		Application.Run(form);
		PropertyService.Save();
		RunEngine.Instance.CloseAllForms();
		WorkbenchSingleton.Workbench.CloseAllViews();
		LoggingService<Program>.Info("closed the application.");
		Environment.Exit(Environment.ExitCode);
		Application.ExitThread();
		Application.Exit();
	}
}
