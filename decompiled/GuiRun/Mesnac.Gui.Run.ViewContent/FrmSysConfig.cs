using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using ICSharpCode.Core;
using Mesnac.Basic;
using Mesnac.Gui.Run.Dialog;
using Mesnac.Gui.Run.Global;
using Mesnac.Gui.Workbench;
using Mesnac.PlugIn.View;

namespace Mesnac.Gui.Run.ViewContent;

public class FrmSysConfig : DefaultViewContent
{
	private DataTable _localeTable = null;

	private string _projectPath = Path.Combine(Application.StartupPath, AppConfigHandler.Instance.MCProjectPath);

	private string caption = StringParser.Parse(ResourceService.GetString("Mesnac_Dialog_Caption"));

	private string lblCurrentNodeText = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_lblCurrentNode_Text"));

	private IContainer components = null;

	private Panel panel1;

	private Label lblCurrentNode;

	private Label label1;

	private Button btnScan;

	private Panel panel3;

	private Button btnSetOrginal;

	private Button btnLoadConfig;

	private Button btnApply;

	private Button btnSave;

	private GroupBox gbToolStrip;

	private ListBox lbToolStrip;

	private Panel panel2;

	private GroupBox gbProject;

	private ListBox lbFormList;

	private Panel panel6;

	private Panel panel5;

	private Button btnMoveSelect;

	private Button btnMoveAll;

	private Button btnAddSepTool;

	private Button btnDeleteTool;

	private Button btnMoveDownTool;

	private Button btnMoveUpTool;

	private Button btnApplyTool;

	private Button btnSaveTool;

	private Button btnLoadConfigTool;

	private Button btnSetOrginalTool;

	private Button btnI18N;

	private Panel panel7;

	private GroupBox gbMenuStrip;

	private TreeView tvMenuList;

	private Panel panel4;

	private Button btnExpandAll;

	private Button btnAddTop;

	private Button btnDelete;

	private Button btnModify;

	private Button btnAdd;

	private Button btnMoveChild;

	private Button btnMoveParent;

	private Button btnMoveDown;

	private Button btnMoveUp;

	private GroupBox gbI18N;

	private ToolStrip toolStrip1;

	private ToolStripButton tsbAddMessage;

	private ListBox lstMessages;

	private ToolStripButton tsbDeleteMessage;

	private Panel panel8;

	private DataGridView dgvLocale;

	private ToolStrip toolStrip2;

	private ToolStripButton tsbSetLocale;

	private DataGridViewTextBoxColumn colLanguage;

	private DataGridViewTextBoxColumn colValue;

	private DataGridViewTextBoxColumn colCode;

	private DataGridViewTextBoxColumn colCountry;

	public FrmSysConfig()
	{
		InitializeComponent();
		InitUI();
	}

	private void InitUI()
	{
		Text = StringParser.Parse(ResourceService.GetString("Mesnac_MainMenu_SysConfig"));
		TitleName = Text;
		btnScan.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnScan_Text"));
		label1.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_label1_Text"));
		btnAddTop.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnAddTop_Text"));
		btnAdd.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnAdd_Text"));
		btnModify.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnModify_Text"));
		btnDelete.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnDelete_Text"));
		btnMoveUp.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnMoveUp_Text"));
		btnMoveDown.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnMoveDown_Text"));
		btnMoveParent.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnMoveParent_Text"));
		btnMoveChild.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnMoveChild_Text"));
		btnExpandAll.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnExpandAll_Text"));
		btnMoveUpTool.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnMoveUpTool_Text"));
		btnMoveDownTool.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnMoveDownTool_Text"));
		btnDeleteTool.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnDeleteTool_Text"));
		btnAddSepTool.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnAddSepTool_Text"));
		btnSetOrginal.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnSetOrginal_Text"));
		btnLoadConfig.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnLoadConfig_Text"));
		btnSave.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnSave_Text"));
		btnApply.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnApply_Text"));
		btnSetOrginalTool.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnSetOrginalTool_Text"));
		btnLoadConfigTool.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnLoadConfigTool_Text"));
		btnSaveTool.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnSaveTool_Text"));
		btnApplyTool.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnApplyTool_Text"));
		gbProject.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_gbProject_Text"));
		gbMenuStrip.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_gbMenuStrip_Text"));
		gbToolStrip.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_gbToolStrip_Text"));
		btnI18N.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_btnI18N_Text"));
		gbI18N.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_gbI18N_Text"));
		tsbAddMessage.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_tsbAddMessage_Text"));
		tsbDeleteMessage.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_tsbDeletedMessage_Text"));
		tsbSetLocale.Text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_tsbSetLocale_Text"));
		dgvLocale.Columns["colLanguage"].HeaderText = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_dgvLocale_colLanguage_HeaderText"));
		dgvLocale.Columns["colValue"].HeaderText = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_dgvLocale_colValue_HeaderText"));
		dgvLocale.Columns["colCode"].HeaderText = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_colCode_HeaderText"));
		dgvLocale.Columns["colCountry"].HeaderText = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_colCountry_HeaderText"));
	}

	private void LoadSysMessage()
	{
		lstMessages.Items.Clear();
		ListBox.ObjectCollection items = lstMessages.Items;
		object[] items2 = AppConfigHandler.Instance.SysMessages.Messages.Keys.ToArray();
		items.AddRange(items2);
	}

	private void LoadSystemOriginalMenu()
	{
		(WorkbenchSingleton.Workbench as DefaultWorkbench).CreateMainMenu();
		if (WorkbenchSingleton.Workbench.TopMenu == null)
		{
			return;
		}
		WorkbenchSingleton.Workbench.TopMenu.Items.RemoveAt(3);
		tvMenuList.Nodes.Clear();
		foreach (ToolStripMenuItem item in WorkbenchSingleton.Workbench.TopMenu.Items)
		{
			tvMenuList.Nodes.Add(AppConfigHandler.Instance.ConvertToolStripItemToTreeNode(item));
		}
		tvMenuList.ExpandAll();
	}

	private void LoadSystemOriginalToolStrip()
	{
		(WorkbenchSingleton.Workbench as DefaultWorkbench).CreateMainToolStrip();
		if (WorkbenchSingleton.Workbench.ToolStrip == null)
		{
			return;
		}
		lbToolStrip.Items.Clear();
		foreach (ToolStripItem item in WorkbenchSingleton.Workbench.ToolStrip.Items)
		{
			lbToolStrip.Items.Add(AppConfigHandler.Instance.ConvertToolStripItemToTreeNode(item).Tag);
		}
	}

	private void LoadSystemMenu()
	{
		lblCurrentNode.Text = lblCurrentNodeText;
		tvMenuList.Nodes.Clear();
		if (File.Exists(AppConfigHandler.Instance.MenuConfig))
		{
			if (AppConfigHandler.Instance.DeserializeObject(AppConfigHandler.Instance.MenuConfig) is TreeNode treeNode)
			{
				foreach (TreeNode node in treeNode.Nodes)
				{
					tvMenuList.Nodes.Add(node);
				}
			}
		}
		else
		{
			LoadSystemOriginalMenu();
		}
		tvMenuList.ExpandAll();
	}

	private void LoadSystemToolStrip()
	{
		lbToolStrip.Items.Clear();
		if (File.Exists(AppConfigHandler.Instance.ToolStripConfig))
		{
			object obj = AppConfigHandler.Instance.DeserializeObject(AppConfigHandler.Instance.ToolStripConfig);
			if (obj == null)
			{
				return;
			}
			List<RunConfigMenuItem> list = obj as List<RunConfigMenuItem>;
			{
				foreach (RunConfigMenuItem item in list)
				{
					lbToolStrip.Items.Add(item);
				}
				return;
			}
		}
		LoadSystemOriginalToolStrip();
	}

	private void FrmSysConfig_Load(object sender, EventArgs e)
	{
		LoadSysMessage();
		LoadSystemMenu();
		LoadSystemToolStrip();
	}

	private void FrmSysConfig_Activated(object sender, EventArgs e)
	{
		tvMenuList.ExpandAll();
	}

	private void btnScan_Click(object sender, EventArgs e)
	{
		LoggingService<FrmSysConfig>.Debug(Thread.CurrentThread.CurrentUICulture.Name);
		List<RunConfigMenuItem> projectFormMenus = XmlHandler.GetProjectFormMenus(_projectPath);
		lbFormList.Items.Clear();
		foreach (RunConfigMenuItem item in projectFormMenus)
		{
			lbFormList.Items.Add(item);
		}
	}

	private void btnMoveAll_Click(object sender, EventArgs e)
	{
		object[] array = new object[lbFormList.Items.Count];
		lbFormList.Items.CopyTo(array, 0);
		MoveMenuToTree(array);
	}

	private void btnMoveSelect_Click(object sender, EventArgs e)
	{
		object[] array = new object[lbFormList.SelectedItems.Count];
		lbFormList.SelectedItems.CopyTo(array, 0);
		MoveMenuToTree(array);
	}

	private void MoveMenuToTree(object[] items)
	{
		StringBuilder stringBuilder = new StringBuilder();
		TreeNode selectedNode = tvMenuList.SelectedNode;
		TreeNode treeNode = null;
		for (int i = 0; i < items.Length; i++)
		{
			RunConfigMenuItem runConfigMenuItem = (RunConfigMenuItem)items[i];
			if (tvMenuList.GetFirstNodeByNodeName(runConfigMenuItem.ID) == null)
			{
				treeNode = new TreeNode();
				treeNode.Name = runConfigMenuItem.ID;
				treeNode.Text = runConfigMenuItem.Text;
				treeNode.Tag = runConfigMenuItem;
				treeNode.ToolTipText = runConfigMenuItem.FormText;
				if (selectedNode == null)
				{
					tvMenuList.Nodes.Add(treeNode);
				}
				else
				{
					selectedNode.Nodes.Add(treeNode);
				}
			}
			else if (string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append(runConfigMenuItem.Text);
			}
			else
			{
				stringBuilder.Append(",");
				stringBuilder.Append(runConfigMenuItem.Text);
			}
		}
		tvMenuList.ExpandAll();
		if (!string.IsNullOrEmpty(stringBuilder.ToString()))
		{
			string text = string.Format(StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_MoveMenuToTree")), stringBuilder.ToString());
			MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void btnAddTop_Click(object sender, EventArgs e)
	{
		FrmRunConfigMenuItem frmRunConfigMenuItem = new FrmRunConfigMenuItem();
		DialogResult dialogResult = frmRunConfigMenuItem.ShowDialog(this);
		if (dialogResult == DialogResult.OK)
		{
			RunConfigMenuItem runConfigMenuItem = new RunConfigMenuItem();
			runConfigMenuItem.ID = Guid.NewGuid().ToString();
			runConfigMenuItem.MsgId = frmRunConfigMenuItem.MsgId;
			runConfigMenuItem.Text = frmRunConfigMenuItem.NodeText;
			runConfigMenuItem.ICON = frmRunConfigMenuItem.NodeImg;
			runConfigMenuItem.IsSystem = false;
			TreeNode treeNode = new TreeNode();
			treeNode.Text = runConfigMenuItem.Text;
			treeNode.Tag = runConfigMenuItem;
			tvMenuList.Nodes.Add(treeNode);
			tvMenuList.ExpandAll();
		}
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		TreeNode selectedNode = tvMenuList.SelectedNode;
		if (selectedNode == null)
		{
			string text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_btnAdd"));
			MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		FrmRunConfigMenuItem frmRunConfigMenuItem = new FrmRunConfigMenuItem(0, selectedNode.Text, string.Empty);
		DialogResult dialogResult = frmRunConfigMenuItem.ShowDialog(this);
		if (dialogResult == DialogResult.OK)
		{
			RunConfigMenuItem runConfigMenuItem = new RunConfigMenuItem();
			runConfigMenuItem.ID = Guid.NewGuid().ToString();
			runConfigMenuItem.Text = frmRunConfigMenuItem.NodeText;
			runConfigMenuItem.ICON = frmRunConfigMenuItem.NodeImg;
			runConfigMenuItem.IsSystem = false;
			TreeNode treeNode = new TreeNode();
			treeNode.Text = runConfigMenuItem.Text;
			treeNode.Tag = runConfigMenuItem;
			selectedNode.Nodes.Add(treeNode);
			selectedNode.ExpandAll();
		}
	}

	private void btnModify_Click(object sender, EventArgs e)
	{
		TreeNode selectedNode = tvMenuList.SelectedNode;
		if (selectedNode == null)
		{
			string text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_btnModify"));
			MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		string parentText = ((selectedNode.Parent == null) ? StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_parentText")) : selectedNode.Parent.Text);
		FrmRunConfigMenuItem frmRunConfigMenuItem = new FrmRunConfigMenuItem(1, parentText, (selectedNode.Tag as RunConfigMenuItem).MsgId, selectedNode.Text, (selectedNode.Tag as RunConfigMenuItem).ShortCut, (selectedNode.Tag as RunConfigMenuItem).ShowType, (selectedNode.Tag as RunConfigMenuItem).FormFile, (selectedNode.Tag as RunConfigMenuItem).IsAutoLoad);
		DialogResult dialogResult = frmRunConfigMenuItem.ShowDialog(this);
		if (dialogResult != DialogResult.OK)
		{
			return;
		}
		selectedNode.Text = frmRunConfigMenuItem.NodeText;
		if (selectedNode.Tag is RunConfigMenuItem runConfigMenuItem)
		{
			runConfigMenuItem.MsgId = frmRunConfigMenuItem.MsgId;
			runConfigMenuItem.Text = selectedNode.Text;
			if (!string.IsNullOrEmpty(frmRunConfigMenuItem.NodeImg) && File.Exists(frmRunConfigMenuItem.NodeImg))
			{
				runConfigMenuItem.Img = Image.FromFile(frmRunConfigMenuItem.NodeImg);
			}
			runConfigMenuItem.ShowType = (FormShowType)frmRunConfigMenuItem.ShowType;
			runConfigMenuItem.ShortCut = frmRunConfigMenuItem.ShortCut;
			runConfigMenuItem.IsAutoLoad = frmRunConfigMenuItem.IsAutoLoad;
			selectedNode.Tag = runConfigMenuItem;
		}
		lblCurrentNode.Text = selectedNode.Text;
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		TreeNode selectedNode = tvMenuList.SelectedNode;
		if (selectedNode == null)
		{
			string text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_btnDelete1"));
			MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else
		{
			if (!(selectedNode.Tag is RunConfigMenuItem runConfigMenuItem))
			{
				return;
			}
			if (runConfigMenuItem.IsSystem)
			{
				string text2 = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_btnDelete2"));
				MessageBox.Show(text2, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			string text3 = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_Delete"));
			DialogResult dialogResult = MessageBox.Show(text3, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dialogResult == DialogResult.Yes)
			{
				if (selectedNode.Parent != null)
				{
					selectedNode.Parent.Nodes.Remove(selectedNode);
				}
				else
				{
					tvMenuList.Nodes.Remove(selectedNode);
				}
			}
		}
	}

	private void btnMoveUp_Click(object sender, EventArgs e)
	{
		TreeNode selectedNode = tvMenuList.SelectedNode;
		if (selectedNode == null)
		{
			string text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_Move"));
			MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		TreeNode prevNode = selectedNode.PrevNode;
		if (prevNode == null)
		{
			string text2 = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_btnMoveUp"));
			MessageBox.Show(text2, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		if (selectedNode.Parent != null)
		{
			selectedNode.Parent.Nodes.Remove(selectedNode);
			prevNode.Parent.Nodes.Insert(prevNode.Index, selectedNode);
		}
		else
		{
			tvMenuList.Nodes.Remove(selectedNode);
			tvMenuList.Nodes.Insert(prevNode.Index, selectedNode);
		}
		tvMenuList.ExpandAll();
		tvMenuList.SelectedNode = selectedNode;
		tvMenuList.Focus();
	}

	private void btnMoveDown_Click(object sender, EventArgs e)
	{
		TreeNode selectedNode = tvMenuList.SelectedNode;
		if (selectedNode == null)
		{
			string text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_Move"));
			MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		TreeNode nextNode = selectedNode.NextNode;
		if (nextNode == null)
		{
			string text2 = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_btnMoveDown"));
			MessageBox.Show(text2, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		if (selectedNode.Parent != null)
		{
			TreeNode treeNode = selectedNode.Parent;
			treeNode.Nodes.Remove(nextNode);
			treeNode.Nodes.Insert(selectedNode.Index, nextNode);
		}
		else
		{
			tvMenuList.Nodes.Remove(nextNode);
			tvMenuList.Nodes.Insert(selectedNode.Index, nextNode);
		}
		tvMenuList.ExpandAll();
		tvMenuList.SelectedNode = selectedNode;
		tvMenuList.Focus();
	}

	private void btnMoveParent_Click(object sender, EventArgs e)
	{
		string text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_btnMoveParent"));
		TreeNode selectedNode = tvMenuList.SelectedNode;
		if (selectedNode == null)
		{
			string text2 = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_Move"));
			MessageBox.Show(text2, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		if (selectedNode.Parent == null)
		{
			MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		TreeNode treeNode = selectedNode.Parent;
		treeNode.Nodes.Remove(selectedNode);
		if (treeNode.Parent != null)
		{
			treeNode.Parent.Nodes.Add(selectedNode);
		}
		else
		{
			tvMenuList.Nodes.Add(selectedNode);
		}
	}

	private void btnMoveChild_Click(object sender, EventArgs e)
	{
		string text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_btnMoveChild"));
		TreeNode selectedNode = tvMenuList.SelectedNode;
		if (selectedNode == null)
		{
			string text2 = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_Move"));
			MessageBox.Show(text2, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		TreeNode[] array = null;
		if (selectedNode.Parent != null)
		{
			TreeNode treeNode = selectedNode.Parent;
			array = new TreeNode[treeNode.Nodes.Count - 1];
			int num = 0;
			foreach (TreeNode node in treeNode.Nodes)
			{
				if (node != selectedNode)
				{
					array[num++] = node;
				}
			}
			if (array.Length == 0)
			{
				MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			FrmMoveChild frmMoveChild = new FrmMoveChild(array);
			DialogResult dialogResult = frmMoveChild.ShowDialog(this);
			if (dialogResult == DialogResult.OK)
			{
				treeNode.Nodes.Remove(selectedNode);
				TreeNode currentNode = frmMoveChild.CurrentNode;
				currentNode.Nodes.Add(selectedNode);
			}
			return;
		}
		array = new TreeNode[tvMenuList.Nodes.Count - 1];
		int num2 = 0;
		foreach (TreeNode node2 in tvMenuList.Nodes)
		{
			if (node2 != selectedNode)
			{
				array[num2++] = node2;
			}
		}
		if (array.Length == 0)
		{
			MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		FrmMoveChild frmMoveChild2 = new FrmMoveChild(array);
		DialogResult dialogResult2 = frmMoveChild2.ShowDialog(this);
		if (dialogResult2 == DialogResult.OK)
		{
			tvMenuList.Nodes.Remove(selectedNode);
			TreeNode currentNode2 = frmMoveChild2.CurrentNode;
			currentNode2.Nodes.Add(selectedNode);
		}
	}

	private void btnExpandAll_Click(object sender, EventArgs e)
	{
		tvMenuList.ExpandAll();
	}

	private void tvMenuList_AfterSelect(object sender, TreeViewEventArgs e)
	{
		if (e.Node != null)
		{
			lblCurrentNode.Text = e.Node.Text;
		}
		else
		{
			lblCurrentNode.Text = lblCurrentNodeText;
		}
	}

	private void tvMenuList_Leave(object sender, EventArgs e)
	{
		TreeNode selectedNode = tvMenuList.SelectedNode;
		if (selectedNode != null)
		{
			lblCurrentNode.Text = selectedNode.Text;
		}
		else
		{
			lblCurrentNode.Text = lblCurrentNodeText;
		}
	}

	private void btnI18N_Click(object sender, EventArgs e)
	{
		gbI18N.Visible = !gbI18N.Visible;
	}

	private void btnSetOrginal_Click(object sender, EventArgs e)
	{
		LoadSystemOriginalMenu();
	}

	private void btnLoadConfig_Click(object sender, EventArgs e)
	{
		if (File.Exists(AppConfigHandler.Instance.MenuConfig))
		{
			tvMenuList.Nodes.Clear();
			if (!(AppConfigHandler.Instance.DeserializeObject(AppConfigHandler.Instance.MenuConfig) is TreeNode treeNode))
			{
				return;
			}
			{
				foreach (TreeNode node in treeNode.Nodes)
				{
					tvMenuList.Nodes.Add(node);
				}
				return;
			}
		}
		string text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_btnLoadConfig"));
		MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(Path.GetDirectoryName(AppConfigHandler.Instance.MenuConfig));
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
		TreeNode treeNode = new TreeNode();
		foreach (TreeNode node in tvMenuList.Nodes)
		{
			treeNode.Nodes.Add(node.Clone() as TreeNode);
		}
		AppConfigHandler.Instance.SerializeObject(treeNode, AppConfigHandler.Instance.MenuConfig);
	}

	private void btnApply_Click(object sender, EventArgs e)
	{
		WorkbenchSingleton.Workbench.CloseAllKeysView();
		TreeNode treeNode = new TreeNode();
		foreach (TreeNode node in tvMenuList.Nodes)
		{
			treeNode.Nodes.Add(node.Clone() as TreeNode);
		}
		(WorkbenchSingleton.Workbench as DefaultWorkbench).CreateMainMenu();
		AppConfigHandler.Instance.ReBuilderMenu(WorkbenchSingleton.Workbench.TopMenu, treeNode, treeNode);
	}

	private void tvMenuList_ItemDrag(object sender, ItemDragEventArgs e)
	{
		if (e.Item != null)
		{
			DoDragDrop(e.Item, DragDropEffects.Copy);
		}
	}

	private void tvMenuList_DragEnter(object sender, DragEventArgs e)
	{
		if (e.Data != null)
		{
			e.Effect = DragDropEffects.Copy;
		}
	}

	private void lbToolStrip_DragEnter(object sender, DragEventArgs e)
	{
		if (e.Data != null)
		{
			e.Effect = DragDropEffects.Copy;
		}
	}

	private void lbToolStrip_DragDrop(object sender, DragEventArgs e)
	{
		if (!(e.Data.GetData(typeof(TreeNode)) is TreeNode treeNode))
		{
			return;
		}
		foreach (object item in lbToolStrip.Items)
		{
			RunConfigMenuItem runConfigMenuItem = item as RunConfigMenuItem;
			RunConfigMenuItem runConfigMenuItem2 = treeNode.Tag as RunConfigMenuItem;
			if (runConfigMenuItem != null && runConfigMenuItem.ID == runConfigMenuItem2.ID)
			{
				string text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_ToolItemExists"));
				MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
		}
		lbToolStrip.Items.Add(treeNode.Tag);
	}

	private void btnMoveUpTool_Click(object sender, EventArgs e)
	{
		if (lbToolStrip.SelectedIndex == -1)
		{
			string text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_Move"));
			MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		if (lbToolStrip.SelectedIndex == 0)
		{
			string text2 = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_btnMoveUp"));
			MessageBox.Show(text2, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		int num = lbToolStrip.SelectedIndex - 1;
		object selectedItem = lbToolStrip.SelectedItem;
		lbToolStrip.Items.Remove(selectedItem);
		lbToolStrip.Items.Insert(num, selectedItem);
		lbToolStrip.SelectedIndex = num;
	}

	private void btnMoveDownTool_Click(object sender, EventArgs e)
	{
		if (lbToolStrip.SelectedIndex == -1)
		{
			string text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_Move"));
			MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		if (lbToolStrip.SelectedIndex == lbToolStrip.Items.Count - 1)
		{
			string text2 = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_btnMoveDown"));
			MessageBox.Show(text2, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		int num = lbToolStrip.SelectedIndex + 1;
		object selectedItem = lbToolStrip.SelectedItem;
		lbToolStrip.Items.Remove(selectedItem);
		lbToolStrip.Items.Insert(num, selectedItem);
		lbToolStrip.SelectedIndex = num;
	}

	private void btnDeleteTool_Click(object sender, EventArgs e)
	{
		if (lbToolStrip.SelectedIndex == -1)
		{
			string text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_btnDelete1"));
			MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		string text2 = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_Delete"));
		DialogResult dialogResult = MessageBox.Show(text2, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
		object selectedItem = lbToolStrip.SelectedItem;
		lbToolStrip.Items.Remove(selectedItem);
	}

	private void btnAddSepTool_Click(object sender, EventArgs e)
	{
		RunConfigMenuItem runConfigMenuItem = new RunConfigMenuItem();
		runConfigMenuItem.ID = Guid.NewGuid().ToString();
		runConfigMenuItem.Text = "-";
		lbToolStrip.Items.Add(runConfigMenuItem);
	}

	private void btnSetOrginalTool_Click(object sender, EventArgs e)
	{
		LoadSystemOriginalToolStrip();
	}

	private void btnLoadConfigTool_Click(object sender, EventArgs e)
	{
		if (File.Exists(AppConfigHandler.Instance.ToolStripConfig))
		{
			lbToolStrip.Items.Clear();
			object obj = AppConfigHandler.Instance.DeserializeObject(AppConfigHandler.Instance.ToolStripConfig);
			if (obj == null)
			{
				return;
			}
			List<RunConfigMenuItem> list = obj as List<RunConfigMenuItem>;
			{
				foreach (RunConfigMenuItem item in list)
				{
					lbToolStrip.Items.Add(item);
				}
				return;
			}
		}
		string text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_btnLoadConfig"));
		MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void btnSaveTool_Click(object sender, EventArgs e)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(Path.GetDirectoryName(AppConfigHandler.Instance.ToolStripConfig));
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
		List<RunConfigMenuItem> list = new List<RunConfigMenuItem>();
		foreach (object item in lbToolStrip.Items)
		{
			list.Add(item as RunConfigMenuItem);
		}
		AppConfigHandler.Instance.SerializeObject(list, AppConfigHandler.Instance.ToolStripConfig);
	}

	private void btnApplyTool_Click(object sender, EventArgs e)
	{
		WorkbenchSingleton.Workbench.CloseAllKeysView();
		List<RunConfigMenuItem> list = new List<RunConfigMenuItem>();
		foreach (object item in lbToolStrip.Items)
		{
			list.Add(item as RunConfigMenuItem);
		}
		AppConfigHandler.Instance.ReBuilderToolStrip(WorkbenchSingleton.Workbench.ToolStrip, WorkbenchSingleton.Workbench.TopMenu, list);
	}

	private void tsbAddMessage_Click(object sender, EventArgs e)
	{
		FrmNewMessage frmNewMessage = new FrmNewMessage();
		DialogResult dialogResult = frmNewMessage.ShowDialog(this);
		if (dialogResult != DialogResult.OK)
		{
			return;
		}
		if (lstMessages.Items.Contains(frmNewMessage.MsgId))
		{
			string text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_tsbAddMessage"));
			MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		lstMessages.Items.Add(frmNewMessage.MsgId);
		Dictionary<string, LocaleItem> dictionary = new Dictionary<string, LocaleItem>();
		foreach (string localeCode in AppConfigHandler.Instance.SysMessages.LocaleCodes)
		{
			dictionary.Add(localeCode, LocaleHelper.AllLocales[localeCode]);
		}
		AppConfigHandler.Instance.SysMessages.Messages.Add(frmNewMessage.MsgId, dictionary);
		AppConfigHandler.Instance.SaveSysMessage(AppConfigHandler.Instance.SysMessages);
	}

	private void tsbDeleteMessage_Click(object sender, EventArgs e)
	{
		if (lstMessages.SelectedIndex == -1)
		{
			string text = StringParser.Parse(ResourceService.GetString("ViewContent_FrmSysConfig_Msg_tsbDeleteMessage"));
			MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		string key = lstMessages.Items[lstMessages.SelectedIndex] as string;
		lstMessages.Items.RemoveAt(lstMessages.SelectedIndex);
		AppConfigHandler.Instance.SysMessages.Messages.Remove(key);
		AppConfigHandler.Instance.SaveSysMessage(AppConfigHandler.Instance.SysMessages);
	}

	private void lstMessages_SelectedIndexChanged(object sender, EventArgs e)
	{
		RefreshDataGridView();
	}

	private void RefreshDataGridView()
	{
		_localeTable = new DataTable();
		_localeTable.Columns.Add("code");
		_localeTable.Columns.Add("country");
		_localeTable.Columns.Add("language");
		_localeTable.Columns.Add("value");
		if (lstMessages.SelectedIndex != -1)
		{
			string key = lstMessages.Items[lstMessages.SelectedIndex] as string;
			Dictionary<string, LocaleItem> dictionary = AppConfigHandler.Instance.SysMessages.Messages[key];
			foreach (LocaleItem value in dictionary.Values)
			{
				DataRow dataRow = _localeTable.NewRow();
				dataRow["code"] = value.Code;
				dataRow["country"] = value.Country;
				dataRow["language"] = value.Language;
				dataRow["value"] = value.Value;
				_localeTable.Rows.Add(dataRow);
			}
		}
		dgvLocale.Columns["colLanguage"].DataPropertyName = "language";
		dgvLocale.Columns["colValue"].DataPropertyName = "value";
		dgvLocale.Columns["colCode"].DataPropertyName = "code";
		dgvLocale.Columns["colCountry"].DataPropertyName = "country";
		dgvLocale.DataSource = _localeTable;
	}

	private void tsbSetLocale_Click(object sender, EventArgs e)
	{
		FrmSetLocale frmSetLocale = new FrmSetLocale();
		DialogResult dialogResult = frmSetLocale.ShowDialog(this);
		if (dialogResult != DialogResult.OK)
		{
			return;
		}
		List<LocaleItem> selectedLocales = frmSetLocale.SelectedLocales;
		foreach (LocaleItem item in selectedLocales)
		{
			if (AppConfigHandler.Instance.SysMessages.LocaleCodes.Contains(item.Code))
			{
				continue;
			}
			AppConfigHandler.Instance.SysMessages.LocaleCodes.Add(item.Code);
			foreach (string key in AppConfigHandler.Instance.SysMessages.Messages.Keys)
			{
				if (AppConfigHandler.Instance.SysMessages.Messages[key] == null)
				{
					AppConfigHandler.Instance.SysMessages.Messages[key] = new Dictionary<string, LocaleItem>();
				}
				AppConfigHandler.Instance.SysMessages.Messages[key].Add(item.Code, item);
			}
		}
		List<string> list = new List<string>();
		foreach (string localeCode in AppConfigHandler.Instance.SysMessages.LocaleCodes)
		{
			bool flag = false;
			foreach (LocaleItem item2 in selectedLocales)
			{
				if (item2.Code == localeCode)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(localeCode);
			}
		}
		foreach (string item3 in list)
		{
			foreach (string key2 in AppConfigHandler.Instance.SysMessages.Messages.Keys)
			{
				if (AppConfigHandler.Instance.SysMessages.Messages[key2] == null)
				{
					AppConfigHandler.Instance.SysMessages.Messages[key2] = new Dictionary<string, LocaleItem>();
				}
				AppConfigHandler.Instance.SysMessages.Messages[key2].Remove(item3);
			}
			AppConfigHandler.Instance.SysMessages.LocaleCodes.Remove(item3);
		}
		AppConfigHandler.Instance.SaveSysMessage(AppConfigHandler.Instance.SysMessages);
		RefreshDataGridView();
	}

	private void dgvLocale_CellEndEdit(object sender, DataGridViewCellEventArgs e)
	{
		if (_localeTable == null || lstMessages.SelectedIndex == -1)
		{
			return;
		}
		string key = lstMessages.SelectedItem as string;
		foreach (DataRow row in _localeTable.Rows)
		{
			string text = DataProcessor.RowValue(row, "code", string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				AppConfigHandler.Instance.SysMessages.Messages[key][text].Value = DataProcessor.RowValue(row, "value", string.Empty);
			}
		}
		AppConfigHandler.Instance.SaveSysMessage(AppConfigHandler.Instance.SysMessages);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Mesnac.Gui.Run.ViewContent.FrmSysConfig));
		this.panel1 = new System.Windows.Forms.Panel();
		this.lblCurrentNode = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.btnScan = new System.Windows.Forms.Button();
		this.panel3 = new System.Windows.Forms.Panel();
		this.btnI18N = new System.Windows.Forms.Button();
		this.btnApplyTool = new System.Windows.Forms.Button();
		this.btnSaveTool = new System.Windows.Forms.Button();
		this.btnLoadConfigTool = new System.Windows.Forms.Button();
		this.btnSetOrginalTool = new System.Windows.Forms.Button();
		this.btnSetOrginal = new System.Windows.Forms.Button();
		this.btnLoadConfig = new System.Windows.Forms.Button();
		this.btnApply = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.gbToolStrip = new System.Windows.Forms.GroupBox();
		this.lbToolStrip = new System.Windows.Forms.ListBox();
		this.panel2 = new System.Windows.Forms.Panel();
		this.btnAddSepTool = new System.Windows.Forms.Button();
		this.btnDeleteTool = new System.Windows.Forms.Button();
		this.btnMoveDownTool = new System.Windows.Forms.Button();
		this.btnMoveUpTool = new System.Windows.Forms.Button();
		this.gbProject = new System.Windows.Forms.GroupBox();
		this.lbFormList = new System.Windows.Forms.ListBox();
		this.panel6 = new System.Windows.Forms.Panel();
		this.panel5 = new System.Windows.Forms.Panel();
		this.btnMoveSelect = new System.Windows.Forms.Button();
		this.btnMoveAll = new System.Windows.Forms.Button();
		this.panel7 = new System.Windows.Forms.Panel();
		this.gbMenuStrip = new System.Windows.Forms.GroupBox();
		this.tvMenuList = new System.Windows.Forms.TreeView();
		this.panel4 = new System.Windows.Forms.Panel();
		this.btnExpandAll = new System.Windows.Forms.Button();
		this.btnAddTop = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnModify = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.btnMoveChild = new System.Windows.Forms.Button();
		this.btnMoveParent = new System.Windows.Forms.Button();
		this.btnMoveDown = new System.Windows.Forms.Button();
		this.btnMoveUp = new System.Windows.Forms.Button();
		this.gbI18N = new System.Windows.Forms.GroupBox();
		this.panel8 = new System.Windows.Forms.Panel();
		this.dgvLocale = new System.Windows.Forms.DataGridView();
		this.colLanguage = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.colCountry = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.toolStrip2 = new System.Windows.Forms.ToolStrip();
		this.tsbSetLocale = new System.Windows.Forms.ToolStripButton();
		this.lstMessages = new System.Windows.Forms.ListBox();
		this.toolStrip1 = new System.Windows.Forms.ToolStrip();
		this.tsbAddMessage = new System.Windows.Forms.ToolStripButton();
		this.tsbDeleteMessage = new System.Windows.Forms.ToolStripButton();
		this.panel1.SuspendLayout();
		this.panel3.SuspendLayout();
		this.gbToolStrip.SuspendLayout();
		this.panel2.SuspendLayout();
		this.gbProject.SuspendLayout();
		this.panel5.SuspendLayout();
		this.panel7.SuspendLayout();
		this.gbMenuStrip.SuspendLayout();
		this.panel4.SuspendLayout();
		this.gbI18N.SuspendLayout();
		this.panel8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvLocale).BeginInit();
		this.toolStrip2.SuspendLayout();
		this.toolStrip1.SuspendLayout();
		base.SuspendLayout();
		this.panel1.Controls.Add(this.lblCurrentNode);
		this.panel1.Controls.Add(this.label1);
		this.panel1.Controls.Add(this.btnScan);
		this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
		this.panel1.Location = new System.Drawing.Point(0, 0);
		this.panel1.MinimumSize = new System.Drawing.Size(982, 52);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(1116, 52);
		this.panel1.TabIndex = 9;
		this.lblCurrentNode.AutoSize = true;
		this.lblCurrentNode.Font = new System.Drawing.Font("宋体", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.lblCurrentNode.Location = new System.Drawing.Point(363, 20);
		this.lblCurrentNode.Name = "lblCurrentNode";
		this.lblCurrentNode.Size = new System.Drawing.Size(0, 12);
		this.lblCurrentNode.TabIndex = 2;
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(296, 20);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(65, 12);
		this.label1.TabIndex = 1;
		this.label1.Text = "当前节点：";
		this.btnScan.Location = new System.Drawing.Point(13, 12);
		this.btnScan.Name = "btnScan";
		this.btnScan.Size = new System.Drawing.Size(207, 29);
		this.btnScan.TabIndex = 0;
		this.btnScan.Text = "扫描工程";
		this.btnScan.UseVisualStyleBackColor = true;
		this.btnScan.Click += new System.EventHandler(btnScan_Click);
		this.panel3.Controls.Add(this.btnI18N);
		this.panel3.Controls.Add(this.btnApplyTool);
		this.panel3.Controls.Add(this.btnSaveTool);
		this.panel3.Controls.Add(this.btnLoadConfigTool);
		this.panel3.Controls.Add(this.btnSetOrginalTool);
		this.panel3.Controls.Add(this.btnSetOrginal);
		this.panel3.Controls.Add(this.btnLoadConfig);
		this.panel3.Controls.Add(this.btnApply);
		this.panel3.Controls.Add(this.btnSave);
		this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.panel3.Location = new System.Drawing.Point(0, 549);
		this.panel3.MinimumSize = new System.Drawing.Size(982, 73);
		this.panel3.Name = "panel3";
		this.panel3.Size = new System.Drawing.Size(1116, 73);
		this.panel3.TabIndex = 10;
		this.btnI18N.Location = new System.Drawing.Point(3, 19);
		this.btnI18N.Name = "btnI18N";
		this.btnI18N.Size = new System.Drawing.Size(102, 23);
		this.btnI18N.TabIndex = 8;
		this.btnI18N.Text = "国际化面板";
		this.btnI18N.UseVisualStyleBackColor = true;
		this.btnI18N.Click += new System.EventHandler(btnI18N_Click);
		this.btnApplyTool.Location = new System.Drawing.Point(875, 19);
		this.btnApplyTool.Name = "btnApplyTool";
		this.btnApplyTool.Size = new System.Drawing.Size(104, 23);
		this.btnApplyTool.TabIndex = 7;
		this.btnApplyTool.Text = "应用工具栏配置";
		this.btnApplyTool.UseVisualStyleBackColor = true;
		this.btnApplyTool.Click += new System.EventHandler(btnApplyTool_Click);
		this.btnSaveTool.Location = new System.Drawing.Point(772, 19);
		this.btnSaveTool.Name = "btnSaveTool";
		this.btnSaveTool.Size = new System.Drawing.Size(104, 23);
		this.btnSaveTool.TabIndex = 6;
		this.btnSaveTool.Text = "保存工具栏配置";
		this.btnSaveTool.UseVisualStyleBackColor = true;
		this.btnSaveTool.Click += new System.EventHandler(btnSaveTool_Click);
		this.btnLoadConfigTool.Location = new System.Drawing.Point(669, 19);
		this.btnLoadConfigTool.Name = "btnLoadConfigTool";
		this.btnLoadConfigTool.Size = new System.Drawing.Size(104, 23);
		this.btnLoadConfigTool.TabIndex = 5;
		this.btnLoadConfigTool.Text = "读取工具栏配置";
		this.btnLoadConfigTool.UseVisualStyleBackColor = true;
		this.btnLoadConfigTool.Click += new System.EventHandler(btnLoadConfigTool_Click);
		this.btnSetOrginalTool.Location = new System.Drawing.Point(566, 19);
		this.btnSetOrginalTool.Name = "btnSetOrginalTool";
		this.btnSetOrginalTool.Size = new System.Drawing.Size(104, 23);
		this.btnSetOrginalTool.TabIndex = 4;
		this.btnSetOrginalTool.Text = "重置原始工具栏";
		this.btnSetOrginalTool.UseVisualStyleBackColor = true;
		this.btnSetOrginalTool.Click += new System.EventHandler(btnSetOrginalTool_Click);
		this.btnSetOrginal.Location = new System.Drawing.Point(111, 19);
		this.btnSetOrginal.Name = "btnSetOrginal";
		this.btnSetOrginal.Size = new System.Drawing.Size(109, 23);
		this.btnSetOrginal.TabIndex = 3;
		this.btnSetOrginal.Text = "重置原始菜单";
		this.btnSetOrginal.UseVisualStyleBackColor = true;
		this.btnSetOrginal.Click += new System.EventHandler(btnSetOrginal_Click);
		this.btnLoadConfig.Location = new System.Drawing.Point(219, 19);
		this.btnLoadConfig.Name = "btnLoadConfig";
		this.btnLoadConfig.Size = new System.Drawing.Size(109, 23);
		this.btnLoadConfig.TabIndex = 2;
		this.btnLoadConfig.Text = "读取菜单配置";
		this.btnLoadConfig.UseVisualStyleBackColor = true;
		this.btnLoadConfig.Click += new System.EventHandler(btnLoadConfig_Click);
		this.btnApply.Location = new System.Drawing.Point(435, 19);
		this.btnApply.Name = "btnApply";
		this.btnApply.Size = new System.Drawing.Size(109, 23);
		this.btnApply.TabIndex = 1;
		this.btnApply.Text = "应用菜单配置";
		this.btnApply.UseVisualStyleBackColor = true;
		this.btnApply.Click += new System.EventHandler(btnApply_Click);
		this.btnSave.Location = new System.Drawing.Point(327, 19);
		this.btnSave.Name = "btnSave";
		this.btnSave.Size = new System.Drawing.Size(109, 23);
		this.btnSave.TabIndex = 0;
		this.btnSave.Text = "保存菜单配置";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnSave.Click += new System.EventHandler(btnSave_Click);
		this.gbToolStrip.Controls.Add(this.lbToolStrip);
		this.gbToolStrip.Controls.Add(this.panel2);
		this.gbToolStrip.Dock = System.Windows.Forms.DockStyle.Right;
		this.gbToolStrip.Location = new System.Drawing.Point(821, 52);
		this.gbToolStrip.MinimumSize = new System.Drawing.Size(250, 307);
		this.gbToolStrip.Name = "gbToolStrip";
		this.gbToolStrip.Size = new System.Drawing.Size(295, 497);
		this.gbToolStrip.TabIndex = 17;
		this.gbToolStrip.TabStop = false;
		this.gbToolStrip.Text = "目标工具栏";
		this.lbToolStrip.AllowDrop = true;
		this.lbToolStrip.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lbToolStrip.FormattingEnabled = true;
		this.lbToolStrip.ItemHeight = 12;
		this.lbToolStrip.Location = new System.Drawing.Point(3, 17);
		this.lbToolStrip.Name = "lbToolStrip";
		this.lbToolStrip.Size = new System.Drawing.Size(175, 477);
		this.lbToolStrip.TabIndex = 2;
		this.lbToolStrip.DragDrop += new System.Windows.Forms.DragEventHandler(lbToolStrip_DragDrop);
		this.lbToolStrip.DragEnter += new System.Windows.Forms.DragEventHandler(lbToolStrip_DragEnter);
		this.panel2.Controls.Add(this.btnAddSepTool);
		this.panel2.Controls.Add(this.btnDeleteTool);
		this.panel2.Controls.Add(this.btnMoveDownTool);
		this.panel2.Controls.Add(this.btnMoveUpTool);
		this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
		this.panel2.Location = new System.Drawing.Point(178, 17);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(114, 477);
		this.panel2.TabIndex = 1;
		this.btnAddSepTool.Location = new System.Drawing.Point(20, 107);
		this.btnAddSepTool.Name = "btnAddSepTool";
		this.btnAddSepTool.Size = new System.Drawing.Size(75, 23);
		this.btnAddSepTool.TabIndex = 3;
		this.btnAddSepTool.Text = "添加分隔符";
		this.btnAddSepTool.UseVisualStyleBackColor = true;
		this.btnAddSepTool.Click += new System.EventHandler(btnAddSepTool_Click);
		this.btnDeleteTool.Location = new System.Drawing.Point(20, 78);
		this.btnDeleteTool.Name = "btnDeleteTool";
		this.btnDeleteTool.Size = new System.Drawing.Size(75, 23);
		this.btnDeleteTool.TabIndex = 2;
		this.btnDeleteTool.Text = "删除";
		this.btnDeleteTool.UseVisualStyleBackColor = true;
		this.btnDeleteTool.Click += new System.EventHandler(btnDeleteTool_Click);
		this.btnMoveDownTool.Location = new System.Drawing.Point(20, 48);
		this.btnMoveDownTool.Name = "btnMoveDownTool";
		this.btnMoveDownTool.Size = new System.Drawing.Size(75, 23);
		this.btnMoveDownTool.TabIndex = 1;
		this.btnMoveDownTool.Text = "下移";
		this.btnMoveDownTool.UseVisualStyleBackColor = true;
		this.btnMoveDownTool.Click += new System.EventHandler(btnMoveDownTool_Click);
		this.btnMoveUpTool.Location = new System.Drawing.Point(20, 18);
		this.btnMoveUpTool.Name = "btnMoveUpTool";
		this.btnMoveUpTool.Size = new System.Drawing.Size(75, 23);
		this.btnMoveUpTool.TabIndex = 0;
		this.btnMoveUpTool.Text = "上移";
		this.btnMoveUpTool.UseVisualStyleBackColor = true;
		this.btnMoveUpTool.Click += new System.EventHandler(btnMoveUpTool_Click);
		this.gbProject.Controls.Add(this.lbFormList);
		this.gbProject.Controls.Add(this.panel6);
		this.gbProject.Controls.Add(this.panel5);
		this.gbProject.Dock = System.Windows.Forms.DockStyle.Left;
		this.gbProject.Location = new System.Drawing.Point(0, 52);
		this.gbProject.MinimumSize = new System.Drawing.Size(295, 307);
		this.gbProject.Name = "gbProject";
		this.gbProject.Size = new System.Drawing.Size(295, 497);
		this.gbProject.TabIndex = 19;
		this.gbProject.TabStop = false;
		this.gbProject.Text = "工程项";
		this.lbFormList.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lbFormList.FormattingEnabled = true;
		this.lbFormList.ItemHeight = 12;
		this.lbFormList.Location = new System.Drawing.Point(13, 17);
		this.lbFormList.Margin = new System.Windows.Forms.Padding(3, 3, 3, 30);
		this.lbFormList.MinimumSize = new System.Drawing.Size(200, 307);
		this.lbFormList.Name = "lbFormList";
		this.lbFormList.Size = new System.Drawing.Size(207, 477);
		this.lbFormList.TabIndex = 18;
		this.panel6.Dock = System.Windows.Forms.DockStyle.Left;
		this.panel6.Location = new System.Drawing.Point(3, 17);
		this.panel6.Name = "panel6";
		this.panel6.Size = new System.Drawing.Size(10, 477);
		this.panel6.TabIndex = 17;
		this.panel5.Controls.Add(this.btnMoveSelect);
		this.panel5.Controls.Add(this.btnMoveAll);
		this.panel5.Dock = System.Windows.Forms.DockStyle.Right;
		this.panel5.Location = new System.Drawing.Point(220, 17);
		this.panel5.MinimumSize = new System.Drawing.Size(72, 307);
		this.panel5.Name = "panel5";
		this.panel5.Size = new System.Drawing.Size(72, 477);
		this.panel5.TabIndex = 16;
		this.btnMoveSelect.Location = new System.Drawing.Point(8, 69);
		this.btnMoveSelect.Name = "btnMoveSelect";
		this.btnMoveSelect.Size = new System.Drawing.Size(56, 31);
		this.btnMoveSelect.TabIndex = 3;
		this.btnMoveSelect.Text = ">";
		this.btnMoveSelect.UseVisualStyleBackColor = true;
		this.btnMoveSelect.Click += new System.EventHandler(btnMoveSelect_Click);
		this.btnMoveAll.Location = new System.Drawing.Point(8, 34);
		this.btnMoveAll.Name = "btnMoveAll";
		this.btnMoveAll.Size = new System.Drawing.Size(56, 31);
		this.btnMoveAll.TabIndex = 2;
		this.btnMoveAll.Text = ">>";
		this.btnMoveAll.UseVisualStyleBackColor = true;
		this.btnMoveAll.Click += new System.EventHandler(btnMoveAll_Click);
		this.panel7.Controls.Add(this.gbMenuStrip);
		this.panel7.Controls.Add(this.gbI18N);
		this.panel7.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panel7.Location = new System.Drawing.Point(295, 52);
		this.panel7.Name = "panel7";
		this.panel7.Size = new System.Drawing.Size(526, 497);
		this.panel7.TabIndex = 21;
		this.gbMenuStrip.Controls.Add(this.tvMenuList);
		this.gbMenuStrip.Controls.Add(this.panel4);
		this.gbMenuStrip.Dock = System.Windows.Forms.DockStyle.Fill;
		this.gbMenuStrip.Location = new System.Drawing.Point(243, 0);
		this.gbMenuStrip.MinimumSize = new System.Drawing.Size(300, 307);
		this.gbMenuStrip.Name = "gbMenuStrip";
		this.gbMenuStrip.Size = new System.Drawing.Size(300, 497);
		this.gbMenuStrip.TabIndex = 23;
		this.gbMenuStrip.TabStop = false;
		this.gbMenuStrip.Text = "目标菜单栏";
		this.tvMenuList.AllowDrop = true;
		this.tvMenuList.Dock = System.Windows.Forms.DockStyle.Fill;
		this.tvMenuList.Location = new System.Drawing.Point(3, 17);
		this.tvMenuList.Name = "tvMenuList";
		this.tvMenuList.Size = new System.Drawing.Size(162, 477);
		this.tvMenuList.TabIndex = 10;
		this.tvMenuList.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(tvMenuList_ItemDrag);
		this.tvMenuList.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(tvMenuList_AfterSelect);
		this.tvMenuList.DragEnter += new System.Windows.Forms.DragEventHandler(tvMenuList_DragEnter);
		this.tvMenuList.Leave += new System.EventHandler(tvMenuList_Leave);
		this.panel4.Controls.Add(this.btnExpandAll);
		this.panel4.Controls.Add(this.btnAddTop);
		this.panel4.Controls.Add(this.btnDelete);
		this.panel4.Controls.Add(this.btnModify);
		this.panel4.Controls.Add(this.btnAdd);
		this.panel4.Controls.Add(this.btnMoveChild);
		this.panel4.Controls.Add(this.btnMoveParent);
		this.panel4.Controls.Add(this.btnMoveDown);
		this.panel4.Controls.Add(this.btnMoveUp);
		this.panel4.Dock = System.Windows.Forms.DockStyle.Right;
		this.panel4.Location = new System.Drawing.Point(165, 17);
		this.panel4.Name = "panel4";
		this.panel4.Size = new System.Drawing.Size(132, 477);
		this.panel4.TabIndex = 9;
		this.btnExpandAll.Location = new System.Drawing.Point(28, 255);
		this.btnExpandAll.Name = "btnExpandAll";
		this.btnExpandAll.Size = new System.Drawing.Size(75, 23);
		this.btnExpandAll.TabIndex = 8;
		this.btnExpandAll.Text = "展开所有";
		this.btnExpandAll.UseVisualStyleBackColor = true;
		this.btnExpandAll.Click += new System.EventHandler(btnExpandAll_Click);
		this.btnAddTop.Location = new System.Drawing.Point(28, 18);
		this.btnAddTop.Name = "btnAddTop";
		this.btnAddTop.Size = new System.Drawing.Size(75, 23);
		this.btnAddTop.TabIndex = 7;
		this.btnAddTop.Text = "添加顶级";
		this.btnAddTop.UseVisualStyleBackColor = true;
		this.btnAddTop.Click += new System.EventHandler(btnAddTop_Click);
		this.btnDelete.Location = new System.Drawing.Point(28, 107);
		this.btnDelete.Name = "btnDelete";
		this.btnDelete.Size = new System.Drawing.Size(75, 23);
		this.btnDelete.TabIndex = 6;
		this.btnDelete.Text = "删除";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnDelete.Click += new System.EventHandler(btnDelete_Click);
		this.btnModify.Location = new System.Drawing.Point(28, 77);
		this.btnModify.Name = "btnModify";
		this.btnModify.Size = new System.Drawing.Size(75, 23);
		this.btnModify.TabIndex = 5;
		this.btnModify.Text = "修改";
		this.btnModify.UseVisualStyleBackColor = true;
		this.btnModify.Click += new System.EventHandler(btnModify_Click);
		this.btnAdd.Location = new System.Drawing.Point(28, 47);
		this.btnAdd.Name = "btnAdd";
		this.btnAdd.Size = new System.Drawing.Size(75, 23);
		this.btnAdd.TabIndex = 4;
		this.btnAdd.Text = "添加子节点";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.btnAdd.Click += new System.EventHandler(btnAdd_Click);
		this.btnMoveChild.Location = new System.Drawing.Point(28, 226);
		this.btnMoveChild.Name = "btnMoveChild";
		this.btnMoveChild.Size = new System.Drawing.Size(75, 23);
		this.btnMoveChild.TabIndex = 3;
		this.btnMoveChild.Text = "下移一级";
		this.btnMoveChild.UseVisualStyleBackColor = true;
		this.btnMoveChild.Click += new System.EventHandler(btnMoveChild_Click);
		this.btnMoveParent.Location = new System.Drawing.Point(28, 196);
		this.btnMoveParent.Name = "btnMoveParent";
		this.btnMoveParent.Size = new System.Drawing.Size(75, 23);
		this.btnMoveParent.TabIndex = 2;
		this.btnMoveParent.Text = "上移一级";
		this.btnMoveParent.UseVisualStyleBackColor = true;
		this.btnMoveParent.Click += new System.EventHandler(btnMoveParent_Click);
		this.btnMoveDown.Location = new System.Drawing.Point(28, 166);
		this.btnMoveDown.Name = "btnMoveDown";
		this.btnMoveDown.Size = new System.Drawing.Size(75, 23);
		this.btnMoveDown.TabIndex = 1;
		this.btnMoveDown.Text = "平级下移";
		this.btnMoveDown.UseVisualStyleBackColor = true;
		this.btnMoveDown.Click += new System.EventHandler(btnMoveDown_Click);
		this.btnMoveUp.Location = new System.Drawing.Point(28, 136);
		this.btnMoveUp.Name = "btnMoveUp";
		this.btnMoveUp.Size = new System.Drawing.Size(75, 23);
		this.btnMoveUp.TabIndex = 0;
		this.btnMoveUp.Text = "平级上移";
		this.btnMoveUp.UseVisualStyleBackColor = true;
		this.btnMoveUp.Click += new System.EventHandler(btnMoveUp_Click);
		this.gbI18N.Controls.Add(this.panel8);
		this.gbI18N.Controls.Add(this.lstMessages);
		this.gbI18N.Controls.Add(this.toolStrip1);
		this.gbI18N.Dock = System.Windows.Forms.DockStyle.Left;
		this.gbI18N.Location = new System.Drawing.Point(0, 0);
		this.gbI18N.Name = "gbI18N";
		this.gbI18N.Size = new System.Drawing.Size(243, 497);
		this.gbI18N.TabIndex = 22;
		this.gbI18N.TabStop = false;
		this.gbI18N.Text = "国际化设置";
		this.gbI18N.Visible = false;
		this.panel8.Controls.Add(this.dgvLocale);
		this.panel8.Controls.Add(this.toolStrip2);
		this.panel8.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.panel8.Location = new System.Drawing.Point(3, 331);
		this.panel8.Name = "panel8";
		this.panel8.Size = new System.Drawing.Size(237, 163);
		this.panel8.TabIndex = 2;
		this.dgvLocale.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgvLocale.Columns.AddRange(this.colLanguage, this.colValue, this.colCode, this.colCountry);
		this.dgvLocale.Dock = System.Windows.Forms.DockStyle.Fill;
		this.dgvLocale.Location = new System.Drawing.Point(0, 25);
		this.dgvLocale.MultiSelect = false;
		this.dgvLocale.Name = "dgvLocale";
		this.dgvLocale.RowTemplate.Height = 23;
		this.dgvLocale.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvLocale.Size = new System.Drawing.Size(237, 138);
		this.dgvLocale.TabIndex = 1;
		this.dgvLocale.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(dgvLocale_CellEndEdit);
		this.colLanguage.HeaderText = "区域";
		this.colLanguage.Name = "colLanguage";
		this.colLanguage.ReadOnly = true;
		this.colValue.HeaderText = "值";
		this.colValue.Name = "colValue";
		this.colCode.HeaderText = "区域代码";
		this.colCode.Name = "colCode";
		this.colCode.ReadOnly = true;
		this.colCountry.HeaderText = "国家";
		this.colCountry.Name = "colCountry";
		this.colCountry.ReadOnly = true;
		this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.tsbSetLocale });
		this.toolStrip2.Location = new System.Drawing.Point(0, 0);
		this.toolStrip2.Name = "toolStrip2";
		this.toolStrip2.Size = new System.Drawing.Size(237, 25);
		this.toolStrip2.TabIndex = 0;
		this.toolStrip2.Text = "toolStrip2";
		this.tsbSetLocale.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.tsbSetLocale.Image = (System.Drawing.Image)resources.GetObject("tsbSetLocale.Image");
		this.tsbSetLocale.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.tsbSetLocale.Name = "tsbSetLocale";
		this.tsbSetLocale.Size = new System.Drawing.Size(36, 22);
		this.tsbSetLocale.Text = "设置";
		this.tsbSetLocale.Click += new System.EventHandler(tsbSetLocale_Click);
		this.lstMessages.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lstMessages.FormattingEnabled = true;
		this.lstMessages.ItemHeight = 12;
		this.lstMessages.Location = new System.Drawing.Point(3, 42);
		this.lstMessages.Name = "lstMessages";
		this.lstMessages.Size = new System.Drawing.Size(237, 452);
		this.lstMessages.TabIndex = 1;
		this.lstMessages.SelectedIndexChanged += new System.EventHandler(lstMessages_SelectedIndexChanged);
		this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.tsbAddMessage, this.tsbDeleteMessage });
		this.toolStrip1.Location = new System.Drawing.Point(3, 17);
		this.toolStrip1.Name = "toolStrip1";
		this.toolStrip1.Size = new System.Drawing.Size(237, 25);
		this.toolStrip1.TabIndex = 0;
		this.toolStrip1.Text = "toolStrip1";
		this.tsbAddMessage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.tsbAddMessage.Image = (System.Drawing.Image)resources.GetObject("tsbAddMessage.Image");
		this.tsbAddMessage.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.tsbAddMessage.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.tsbAddMessage.Name = "tsbAddMessage";
		this.tsbAddMessage.Size = new System.Drawing.Size(36, 22);
		this.tsbAddMessage.Text = "添加";
		this.tsbAddMessage.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.tsbAddMessage.Click += new System.EventHandler(tsbAddMessage_Click);
		this.tsbDeleteMessage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.tsbDeleteMessage.Image = (System.Drawing.Image)resources.GetObject("tsbDeleteMessage.Image");
		this.tsbDeleteMessage.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.tsbDeleteMessage.Name = "tsbDeleteMessage";
		this.tsbDeleteMessage.Size = new System.Drawing.Size(36, 22);
		this.tsbDeleteMessage.Text = "删除";
		this.tsbDeleteMessage.Click += new System.EventHandler(tsbDeleteMessage_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(1116, 622);
		base.Controls.Add(this.panel7);
		base.Controls.Add(this.gbProject);
		base.Controls.Add(this.gbToolStrip);
		base.Controls.Add(this.panel1);
		base.Controls.Add(this.panel3);
		base.Name = "FrmSysConfig";
		this.Text = "系统工程配置";
		this.TitleName = "系统工程配置";
		base.Activated += new System.EventHandler(FrmSysConfig_Activated);
		base.Load += new System.EventHandler(FrmSysConfig_Load);
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		this.panel3.ResumeLayout(false);
		this.gbToolStrip.ResumeLayout(false);
		this.panel2.ResumeLayout(false);
		this.gbProject.ResumeLayout(false);
		this.panel5.ResumeLayout(false);
		this.panel7.ResumeLayout(false);
		this.gbMenuStrip.ResumeLayout(false);
		this.panel4.ResumeLayout(false);
		this.gbI18N.ResumeLayout(false);
		this.gbI18N.PerformLayout();
		this.panel8.ResumeLayout(false);
		this.panel8.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvLocale).EndInit();
		this.toolStrip2.ResumeLayout(false);
		this.toolStrip2.PerformLayout();
		this.toolStrip1.ResumeLayout(false);
		this.toolStrip1.PerformLayout();
		base.ResumeLayout(false);
	}
}
