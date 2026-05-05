namespace HelpDeskWinFormsApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Все ТТ");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Открытые ТТ");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("Закрытые ТТ");
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Просроченные ТТ");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("Зарегистрирован");
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("В работе");
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("Выполнен");
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("Отклонен");
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("Статус ТТ", new System.Windows.Forms.TreeNode[] { treeNode5, treeNode6, treeNode7, treeNode8 });
            System.Windows.Forms.TreeNode treeNode10 = new System.Windows.Forms.TreeNode("Лента ТТ", new System.Windows.Forms.TreeNode[] { treeNode1, treeNode2, treeNode3, treeNode4, treeNode9 });
            menuStrip = new System.Windows.Forms.MenuStrip();
            fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            exportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            userNameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            refreshToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            statusStrip = new System.Windows.Forms.StatusStrip();
            userNameToolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            loginToolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            splitContainer = new System.Windows.Forms.SplitContainer();
            editUserButton = new System.Windows.Forms.Button();
            addTrubleTicketbutton = new System.Windows.Forms.Button();
            openTrubleTicketButton = new System.Windows.Forms.Button();
            exitButton = new System.Windows.Forms.Button();
            treeView = new System.Windows.Forms.TreeView();
            listTTDataGridView = new System.Windows.Forms.DataGridView();
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)listTTDataGridView).BeginInit();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { fileToolStripMenuItem, userNameToolStripMenuItem, refreshToolStripMenuItem });
            menuStrip.Location = new System.Drawing.Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new System.Windows.Forms.Padding(7, 3, 0, 3);
            menuStrip.Size = new System.Drawing.Size(1454, 30);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { exportToolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new System.Drawing.Size(59, 24);
            fileToolStripMenuItem.Text = "&Файл";
            // 
            // exportToolStripMenuItem
            // 
            exportToolStripMenuItem.Name = "exportToolStripMenuItem";
            exportToolStripMenuItem.Size = new System.Drawing.Size(148, 26);
            exportToolStripMenuItem.Text = "&Экспорт";
            exportToolStripMenuItem.Click += ExportToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new System.Drawing.Size(148, 26);
            exitToolStripMenuItem.Text = "&Выход";
            exitToolStripMenuItem.Click += ExitToolStripMenuItem_Click;
            // 
            // userNameToolStripMenuItem
            // 
            userNameToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { logoutToolStripMenuItem });
            userNameToolStripMenuItem.Name = "userNameToolStripMenuItem";
            userNameToolStripMenuItem.Size = new System.Drawing.Size(90, 24);
            userNameToolStripMenuItem.Text = "userName";
            // 
            // logoutToolStripMenuItem
            // 
            logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            logoutToolStripMenuItem.Size = new System.Drawing.Size(136, 26);
            logoutToolStripMenuItem.Text = "&Выйти";
            logoutToolStripMenuItem.Click += LogoutToolStripMenuItem_Click;
            // 
            // refreshToolStripMenuItem
            // 
            refreshToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            refreshToolStripMenuItem.Name = "refreshToolStripMenuItem";
            refreshToolStripMenuItem.Size = new System.Drawing.Size(152, 24);
            refreshToolStripMenuItem.Text = "&Обновить таблицу";
            refreshToolStripMenuItem.Click += RefreshToolStripMenuItem_Click;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { userNameToolStripStatusLabel, loginToolStripStatusLabel });
            statusStrip.Location = new System.Drawing.Point(0, 847);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 16, 0);
            statusStrip.Size = new System.Drawing.Size(1454, 22);
            statusStrip.TabIndex = 1;
            statusStrip.Text = "statusStrip1";
            // 
            // userNameToolStripStatusLabel
            // 
            userNameToolStripStatusLabel.AutoSize = false;
            userNameToolStripStatusLabel.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom;
            userNameToolStripStatusLabel.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
            userNameToolStripStatusLabel.Name = "userNameToolStripStatusLabel";
            userNameToolStripStatusLabel.Size = new System.Drawing.Size(150, 16);
            userNameToolStripStatusLabel.Text = "Имя:";
            userNameToolStripStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // loginToolStripStatusLabel
            // 
            loginToolStripStatusLabel.AutoSize = false;
            loginToolStripStatusLabel.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom;
            loginToolStripStatusLabel.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
            loginToolStripStatusLabel.Name = "loginToolStripStatusLabel";
            loginToolStripStatusLabel.Size = new System.Drawing.Size(150, 16);
            loginToolStripStatusLabel.Text = "Логин:";
            loginToolStripStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // splitContainer
            // 
            splitContainer.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            splitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            splitContainer.IsSplitterFixed = true;
            splitContainer.Location = new System.Drawing.Point(0, 30);
            splitContainer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(editUserButton);
            splitContainer.Panel1.Controls.Add(addTrubleTicketbutton);
            splitContainer.Panel1.Controls.Add(openTrubleTicketButton);
            splitContainer.Panel1.Controls.Add(exitButton);
            splitContainer.Panel1.Controls.Add(treeView);
            splitContainer.Panel1.Resize += SplitContainer_Panel1_Resize;
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(listTTDataGridView);
            splitContainer.Panel2.Resize += SplitContainer_Panel2_Resize;
            splitContainer.Size = new System.Drawing.Size(1454, 817);
            splitContainer.SplitterDistance = 168;
            splitContainer.SplitterWidth = 5;
            splitContainer.TabIndex = 2;
            // 
            // editUserButton
            // 
            editUserButton.Location = new System.Drawing.Point(3, 657);
            editUserButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            editUserButton.Name = "editUserButton";
            editUserButton.Size = new System.Drawing.Size(181, 31);
            editUserButton.TabIndex = 4;
            editUserButton.Text = "&Изменить пользователя";
            editUserButton.UseVisualStyleBackColor = true;
            editUserButton.Click += EditUserButton_Click;
            // 
            // addTrubleTicketbutton
            // 
            addTrubleTicketbutton.Location = new System.Drawing.Point(3, 735);
            addTrubleTicketbutton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            addTrubleTicketbutton.Name = "addTrubleTicketbutton";
            addTrubleTicketbutton.Size = new System.Drawing.Size(181, 31);
            addTrubleTicketbutton.TabIndex = 3;
            addTrubleTicketbutton.Text = "&Создать заявку";
            addTrubleTicketbutton.UseVisualStyleBackColor = true;
            addTrubleTicketbutton.Click += AddTrubleTicketbutton_Click;
            // 
            // openTrubleTicketButton
            // 
            openTrubleTicketButton.Location = new System.Drawing.Point(3, 696);
            openTrubleTicketButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            openTrubleTicketButton.Name = "openTrubleTicketButton";
            openTrubleTicketButton.Size = new System.Drawing.Size(181, 31);
            openTrubleTicketButton.TabIndex = 2;
            openTrubleTicketButton.Text = "&Открыть ТТ";
            openTrubleTicketButton.UseVisualStyleBackColor = true;
            openTrubleTicketButton.Click += OpenTrubleTicketButton_Click;
            // 
            // exitButton
            // 
            exitButton.Location = new System.Drawing.Point(3, 773);
            exitButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            exitButton.Name = "exitButton";
            exitButton.Size = new System.Drawing.Size(181, 31);
            exitButton.TabIndex = 1;
            exitButton.Text = "&Выход";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += ExitToolStripMenuItem_Click;
            // 
            // treeView
            // 
            treeView.Location = new System.Drawing.Point(0, 0);
            treeView.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            treeView.Name = "treeView";
            treeNode1.Name = "allTrubleTicket";
            treeNode1.Text = "Все ТТ";
            treeNode2.Name = "openTrubleTicket";
            treeNode2.Text = "Открытые ТТ";
            treeNode3.Name = "closedTrubleTicket";
            treeNode3.Text = "Закрытые ТТ";
            treeNode4.Name = "overdueTrubleTicketNode";
            treeNode4.Text = "Просроченные ТТ";
            treeNode5.Name = "registeredTrubleTicketNode";
            treeNode5.Text = "Зарегистрирован";
            treeNode6.Name = "workTrubleTicketNode";
            treeNode6.Text = "В работе";
            treeNode7.Name = "completedTrubleTicketNode";
            treeNode7.Text = "Выполнен";
            treeNode8.Name = "rejectedTrubleTicketNode";
            treeNode8.Text = "Отклонен";
            treeNode9.Name = "statusTrubleTicketNode";
            treeNode9.Text = "Статус ТТ";
            treeNode10.Name = "trubleTicketlist";
            treeNode10.Text = "Лента ТТ";
            treeView.Nodes.AddRange(new System.Windows.Forms.TreeNode[] { treeNode10 });
            treeView.Size = new System.Drawing.Size(189, 597);
            treeView.TabIndex = 0;
            treeView.AfterSelect += TreeView_AfterSelect;
            // 
            // listTTDataGridView
            // 
            listTTDataGridView.AllowUserToAddRows = false;
            listTTDataGridView.AllowUserToDeleteRows = false;
            listTTDataGridView.AllowUserToResizeRows = false;
            listTTDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            listTTDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.RaisedHorizontal;
            listTTDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            listTTDataGridView.Location = new System.Drawing.Point(0, 0);
            listTTDataGridView.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            listTTDataGridView.MultiSelect = false;
            listTTDataGridView.Name = "listTTDataGridView";
            listTTDataGridView.ReadOnly = true;
            listTTDataGridView.RowHeadersVisible = false;
            listTTDataGridView.RowHeadersWidth = 51;
            listTTDataGridView.RowTemplate.Height = 25;
            listTTDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            listTTDataGridView.Size = new System.Drawing.Size(927, 784);
            listTTDataGridView.TabIndex = 0;
            listTTDataGridView.DoubleClick += ListTTDataGridView_DoubleClick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1454, 869);
            Controls.Add(splitContainer);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            Name = "MainForm";
            ShowIcon = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "HelpDesk";
            Load += MainForm_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)listTTDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel userNameToolStripStatusLabel;
        private System.Windows.Forms.ToolStripStatusLabel loginToolStripStatusLabel;
        private System.Windows.Forms.ToolStripMenuItem userNameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.TreeView treeView;
        private System.Windows.Forms.DataGridView listTTDataGridView;
        private System.Windows.Forms.Button openTrubleTicketButton;
        private System.Windows.Forms.Button exitButton;
        private System.Windows.Forms.Button addTrubleTicketbutton;
        private System.Windows.Forms.Button editUserButton;
        private System.Windows.Forms.ToolStripMenuItem refreshToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportToolStripMenuItem;
    }
}