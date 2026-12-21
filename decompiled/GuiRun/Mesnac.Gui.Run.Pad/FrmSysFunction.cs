using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Basic;
using Mesnac.Gui.PlugIn;
using Mesnac.Gui.Run.Global;
using Mesnac.Gui.Workbench;
using Mesnac.PlugIn.Pad;
using Mesnac.PlugIn.View;

namespace Mesnac.Gui.Run.Pad;

public class FrmSysFunction : DefaultPadContent
{
	private IContainer components = null;

	private TreeView treeView1;

	public FrmSysFunction()
	{
		InitializeComponent();
		WorkbenchSingleton.Workbench.AfterRefreshPlugIn += Workbench_AfterRefreshPlugIn;
		LanguageHelper.LanguageChanged += LanguageHelper_LanguageChanged;
		UserInfo.Instance.OnReLogin += Instance_OnReLogin;
	}

	private void Instance_OnReLogin(object sender, EventArgs e)
	{
		if (base.InvokeRequired)
		{
			Delegate method = new InvokeHelper.DoWork(ProcessReLogin);
			BeginInvoke(method);
		}
		else
		{
			ProcessReLogin();
		}
	}

	private void ProcessReLogin()
	{
		TreeNode firstNodeByNodeName = treeView1.GetFirstNodeByNodeName("tnPlugin");
		BindData();
		if (firstNodeByNodeName != null && firstNodeByNodeName.Nodes.Count > 0)
		{
			treeView1.Nodes.Add(firstNodeByNodeName);
		}
	}

	private void LanguageHelper_LanguageChanged(object sender, EventArgs e)
	{
		TreeNode firstNodeByNodeName = treeView1.GetFirstNodeByNodeName("tnPlugin");
		BindData();
		if (firstNodeByNodeName != null && firstNodeByNodeName.Nodes.Count > 0)
		{
			treeView1.Nodes.Add(firstNodeByNodeName);
		}
	}

	private void Workbench_AfterRefreshPlugIn(object sender, EventArgs e)
	{
		BindData();
		TreeNode treeNode = new TreeNode();
		treeNode.Name = "tnPlugIn";
		treeNode.Text = StringParser.Parse(ResourceService.GetString("Pad_FrmSysFunction_PlugInFunction_Text"));
		if (sender is List<PlugInDescriptor> { Count: >0 } list)
		{
			foreach (PlugInDescriptor item in list)
			{
				TreeNode treeNode2 = new TreeNode();
				treeNode2.Text = item.FunctionName;
				if (item.ViewContents != null && item.ViewContents.Count > 0)
				{
					foreach (IViewContent viewContent in item.ViewContents)
					{
						TreeNode treeNode3 = new TreeNode();
						treeNode3.Text = viewContent.TitleName;
						treeNode3.Tag = viewContent;
						treeNode2.Nodes.Add(treeNode3);
					}
				}
				treeNode.Nodes.Add(treeNode2);
			}
		}
		if (treeNode.Nodes.Count > 0)
		{
			treeView1.Nodes.Add(treeNode);
		}
	}

	private void BindData()
	{
		treeView1.Nodes.Clear();
		if (File.Exists(AppConfigHandler.Instance.MenuConfig))
		{
			TreeNode treeNode = SerializeHandler.Deserialize<TreeNode>(AppConfigHandler.Instance.MenuConfig);
			treeNode.Text = StringParser.Parse(ResourceService.GetString("Pad_FrmSysFunction_MenuFunction_Text"));
			ProcessMenuFunction(treeNode);
			treeNode.Expand();
			treeView1.Nodes.Add(treeNode);
		}
	}

	private void ProcessMenuFunction(TreeNode root)
	{
		List<TreeNode> list = new List<TreeNode>();
		foreach (TreeNode node in root.Nodes)
		{
			if (node.Tag is RunConfigMenuItem runConfigMenuItem)
			{
				if (runConfigMenuItem.IsSystem)
				{
					list.Add(node);
				}
				if (runConfigMenuItem.CreateType == CreateType.Form && !UserInfo.Instance.RoleGUID.Equals("-99") && UserInfo.Instance.AllFormPurview.Contains(runConfigMenuItem.ID) && !UserInfo.Instance.PurviewList.Contains(runConfigMenuItem.ID))
				{
					list.Add(node);
				}
				ProcessMenuFunction(node);
				if (runConfigMenuItem.Text != "-" && !string.IsNullOrEmpty(runConfigMenuItem.MsgId) && AppConfigHandler.Instance.SysMessages.Messages.ContainsKey(runConfigMenuItem.MsgId) && AppConfigHandler.Instance.SysMessages.Messages[runConfigMenuItem.MsgId].ContainsKey(Thread.CurrentThread.CurrentUICulture.Name))
				{
					node.Text = AppConfigHandler.Instance.SysMessages.Messages[runConfigMenuItem.MsgId][Thread.CurrentThread.CurrentUICulture.Name].Value;
				}
			}
		}
		foreach (TreeNode item in list)
		{
			root.Nodes.Remove(item);
		}
	}

	private void FrmSysFunction_Load(object sender, EventArgs e)
	{
		BindData();
	}

	private void treeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
	{
		if (e.Node.Tag is IViewContent content)
		{
			WorkbenchSingleton.Workbench.ShowView(content);
		}
		if (e.Node.Tag is RunConfigMenuItem runConfigMenuItem)
		{
			if (runConfigMenuItem.CreateType == CreateType.Form && !string.IsNullOrEmpty(runConfigMenuItem.FormFile))
			{
				AppConfigHandler.SysConfigMenuCommand.Instance.Run(runConfigMenuItem.FormFile, runConfigMenuItem.ShowType);
			}
			else if (runConfigMenuItem.CreateType == CreateType.Command)
			{
				AppConfigHandler.Instance.RunCommand(sender, runConfigMenuItem);
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.treeView1 = new System.Windows.Forms.TreeView();
		base.SuspendLayout();
		this.treeView1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.treeView1.Location = new System.Drawing.Point(0, 0);
		this.treeView1.Name = "treeView1";
		this.treeView1.Size = new System.Drawing.Size(201, 363);
		this.treeView1.TabIndex = 0;
		this.treeView1.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(treeView1_NodeMouseDoubleClick);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(201, 363);
		base.Controls.Add(this.treeView1);
		base.Name = "FrmSysFunction";
		this.Text = "FrmSysFunction";
		base.Load += new System.EventHandler(FrmSysFunction_Load);
		base.ResumeLayout(false);
	}
}
