namespace GPSServer
{
    partial class Server
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Server));
            this.SocketThread = new System.ComponentModel.BackgroundWorker();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageUsersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.optionsToolStripMenuItem_Settings = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mapBrowser = new System.Windows.Forms.WebBrowser();
            this.panel_Main = new System.Windows.Forms.Panel();
            this.panel_Settings = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.button_CloseSettings = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.panel_SideBar = new System.Windows.Forms.Panel();
            this.button_MinMaxSidebar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.listView_Users = new System.Windows.Forms.ListView();
            this.contextMenuStrip_Users = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.focusOn_ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kickToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.panel_Main.SuspendLayout();
            this.panel_Settings.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.panel_SideBar.SuspendLayout();
            this.contextMenuStrip_Users.SuspendLayout();
            this.SuspendLayout();
            // 
            // SocketThread
            // 
            this.SocketThread.WorkerReportsProgress = true;
            this.SocketThread.DoWork += new System.ComponentModel.DoWorkEventHandler(this.SocketThread_DoWork);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.manageUsersToolStripMenuItem,
            this.optionsToolStripMenuItem_Settings,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1014, 24);
            this.menuStrip1.TabIndex = 6;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.closeToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // closeToolStripMenuItem
            // 
            this.closeToolStripMenuItem.Name = "closeToolStripMenuItem";
            this.closeToolStripMenuItem.Size = new System.Drawing.Size(103, 22);
            this.closeToolStripMenuItem.Text = "Close";
            // 
            // manageUsersToolStripMenuItem
            // 
            this.manageUsersToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.manageToolStripMenuItem});
            this.manageUsersToolStripMenuItem.Name = "manageUsersToolStripMenuItem";
            this.manageUsersToolStripMenuItem.Size = new System.Drawing.Size(47, 20);
            this.manageUsersToolStripMenuItem.Text = "Users";
            // 
            // manageToolStripMenuItem
            // 
            this.manageToolStripMenuItem.Name = "manageToolStripMenuItem";
            this.manageToolStripMenuItem.Size = new System.Drawing.Size(117, 22);
            this.manageToolStripMenuItem.Text = "Manage";
            // 
            // optionsToolStripMenuItem_Settings
            // 
            this.optionsToolStripMenuItem_Settings.Name = "optionsToolStripMenuItem_Settings";
            this.optionsToolStripMenuItem_Settings.Size = new System.Drawing.Size(61, 20);
            this.optionsToolStripMenuItem_Settings.Text = "Settings";
            this.optionsToolStripMenuItem_Settings.Click += new System.EventHandler(this.optionsToolStripMenuItem_Settings_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // mapBrowser
            // 
            this.mapBrowser.IsWebBrowserContextMenuEnabled = false;
            this.mapBrowser.Location = new System.Drawing.Point(1, 0);
            this.mapBrowser.MinimumSize = new System.Drawing.Size(20, 20);
            this.mapBrowser.Name = "mapBrowser";
            this.mapBrowser.ScrollBarsEnabled = false;
            this.mapBrowser.Size = new System.Drawing.Size(832, 417);
            this.mapBrowser.TabIndex = 5;
            this.mapBrowser.WebBrowserShortcutsEnabled = false;
            // 
            // panel_Main
            // 
            this.panel_Main.BackColor = System.Drawing.Color.Gray;
            this.panel_Main.Controls.Add(this.panel_Settings);
            this.panel_Main.Controls.Add(this.statusStrip);
            this.panel_Main.Controls.Add(this.mapBrowser);
            this.panel_Main.Location = new System.Drawing.Point(0, 27);
            this.panel_Main.Name = "panel_Main";
            this.panel_Main.Size = new System.Drawing.Size(834, 442);
            this.panel_Main.TabIndex = 7;
            // 
            // panel_Settings
            // 
            this.panel_Settings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_Settings.Controls.Add(this.label7);
            this.panel_Settings.Controls.Add(this.label6);
            this.panel_Settings.Controls.Add(this.label5);
            this.panel_Settings.Controls.Add(this.label4);
            this.panel_Settings.Controls.Add(this.button_CloseSettings);
            this.panel_Settings.Controls.Add(this.label2);
            this.panel_Settings.Controls.Add(this.label3);
            this.panel_Settings.Location = new System.Drawing.Point(292, 64);
            this.panel_Settings.Name = "panel_Settings";
            this.panel_Settings.Size = new System.Drawing.Size(249, 273);
            this.panel_Settings.TabIndex = 7;
            this.panel_Settings.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 180);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(129, 13);
            this.label7.TabIndex = 15;
            this.label7.Text = "Startup latitude/longitude:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 120);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(82, 13);
            this.label6.TabIndex = 15;
            this.label6.Text = "Update interval:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 84);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(89, 13);
            this.label5.TabIndex = 15;
            this.label5.Text = "Show name tags:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 47);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 13);
            this.label4.TabIndex = 15;
            this.label4.Text = "Default zoom level:";
            // 
            // button_CloseSettings
            // 
            this.button_CloseSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.button_CloseSettings.FlatAppearance.BorderSize = 0;
            this.button_CloseSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_CloseSettings.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_CloseSettings.ForeColor = System.Drawing.Color.White;
            this.button_CloseSettings.Location = new System.Drawing.Point(224, 3);
            this.button_CloseSettings.Name = "button_CloseSettings";
            this.button_CloseSettings.Size = new System.Drawing.Size(20, 20);
            this.button_CloseSettings.TabIndex = 14;
            this.button_CloseSettings.Text = "X";
            this.button_CloseSettings.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.button_CloseSettings.UseVisualStyleBackColor = false;
            this.button_CloseSettings.Click += new System.EventHandler(this.button_CloseSettings_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.SlateGray;
            this.label2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(6, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 14);
            this.label2.TabIndex = 12;
            this.label2.Text = "Settings";
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.SlateGray;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(-3, -2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(252, 28);
            this.label3.TabIndex = 11;
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 420);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(834, 22);
            this.statusStrip.TabIndex = 6;
            this.statusStrip.Text = "statusStrip1";
            // 
            // statusLabel
            // 
            this.statusLabel.BackColor = System.Drawing.Color.Transparent;
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(86, 17);
            this.statusLabel.Text = "Loading map...";
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "GPS Server";
            this.notifyIcon1.Visible = true;
            // 
            // panel_SideBar
            // 
            this.panel_SideBar.BackColor = System.Drawing.Color.Gray;
            this.panel_SideBar.Controls.Add(this.button_MinMaxSidebar);
            this.panel_SideBar.Controls.Add(this.label1);
            this.panel_SideBar.Controls.Add(this.listView_Users);
            this.panel_SideBar.Location = new System.Drawing.Point(836, 27);
            this.panel_SideBar.Name = "panel_SideBar";
            this.panel_SideBar.Size = new System.Drawing.Size(177, 439);
            this.panel_SideBar.TabIndex = 12;
            // 
            // button_MinMaxSidebar
            // 
            this.button_MinMaxSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.button_MinMaxSidebar.FlatAppearance.BorderSize = 0;
            this.button_MinMaxSidebar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_MinMaxSidebar.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_MinMaxSidebar.ForeColor = System.Drawing.Color.White;
            this.button_MinMaxSidebar.Location = new System.Drawing.Point(4, 3);
            this.button_MinMaxSidebar.Name = "button_MinMaxSidebar";
            this.button_MinMaxSidebar.Size = new System.Drawing.Size(20, 20);
            this.button_MinMaxSidebar.TabIndex = 14;
            this.button_MinMaxSidebar.Text = ">";
            this.button_MinMaxSidebar.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.button_MinMaxSidebar.UseVisualStyleBackColor = false;
            this.button_MinMaxSidebar.Click += new System.EventHandler(this.button_MinMaxSidebar_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(175, 26);
            this.label1.TabIndex = 13;
            this.label1.Text = "       Connected Users:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // listView_Users
            // 
            this.listView_Users.BackColor = System.Drawing.Color.Gray;
            this.listView_Users.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listView_Users.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listView_Users.ForeColor = System.Drawing.Color.White;
            this.listView_Users.Location = new System.Drawing.Point(30, 33);
            this.listView_Users.Name = "listView_Users";
            this.listView_Users.Size = new System.Drawing.Size(142, 386);
            this.listView_Users.TabIndex = 12;
            this.listView_Users.UseCompatibleStateImageBehavior = false;
            this.listView_Users.View = System.Windows.Forms.View.List;
            this.listView_Users.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listView_Users_MouseDown);
            // 
            // contextMenuStrip_Users
            // 
            this.contextMenuStrip_Users.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.focusOn_ToolStripMenuItem,
            this.kickToolStripMenuItem});
            this.contextMenuStrip_Users.Name = "contextMenuStrip1";
            this.contextMenuStrip_Users.Size = new System.Drawing.Size(142, 48);
            // 
            // focusOn_ToolStripMenuItem
            // 
            this.focusOn_ToolStripMenuItem.Name = "focusOn_ToolStripMenuItem";
            this.focusOn_ToolStripMenuItem.Size = new System.Drawing.Size(141, 22);
            this.focusOn_ToolStripMenuItem.Text = "Set Focus To";
            this.focusOn_ToolStripMenuItem.Click += new System.EventHandler(this.focusOn_ToolStripMenuItem_Click);
            // 
            // kickToolStripMenuItem
            // 
            this.kickToolStripMenuItem.Name = "kickToolStripMenuItem";
            this.kickToolStripMenuItem.Size = new System.Drawing.Size(141, 22);
            this.kickToolStripMenuItem.Text = "Kick";
            // 
            // Server
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(1014, 468);
            this.Controls.Add(this.panel_SideBar);
            this.Controls.Add(this.panel_Main);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Server";
            this.Text = "Satecha GroupGPS v1.0";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel_Main.ResumeLayout(false);
            this.panel_Main.PerformLayout();
            this.panel_Settings.ResumeLayout(false);
            this.panel_Settings.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.panel_SideBar.ResumeLayout(false);
            this.contextMenuStrip_Users.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.ComponentModel.BackgroundWorker SocketThread;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageUsersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem_Settings;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem closeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageToolStripMenuItem;
        private System.Windows.Forms.WebBrowser mapBrowser;
        private System.Windows.Forms.Panel panel_Main;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.Panel panel_Settings;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel_SideBar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListView listView_Users;
        private System.Windows.Forms.Button button_MinMaxSidebar;
        private System.Windows.Forms.Button button_CloseSettings;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip_Users;
        private System.Windows.Forms.ToolStripMenuItem focusOn_ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kickToolStripMenuItem;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;

    }
}

