namespace Lab_2_DotsGame
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnCreateServer = new System.Windows.Forms.Button();
            this.groupBoxServer = new System.Windows.Forms.GroupBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnJoinClient = new System.Windows.Forms.Button();
            this.groupBoxIP = new System.Windows.Forms.GroupBox();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.txtIp = new System.Windows.Forms.TextBox();
            this.btnSaveSettings = new System.Windows.Forms.Button();
            this.labelPort = new System.Windows.Forms.Label();
            this.labelIP = new System.Windows.Forms.Label();
            this.groupBoxDataGridView = new System.Windows.Forms.GroupBox();
            this.gridStats = new System.Windows.Forms.DataGridView();
            this.groupBoxChangeGame = new System.Windows.Forms.GroupBox();
            this.btnToggleTournament = new System.Windows.Forms.Button();
            this.groupBoxListEvents = new System.Windows.Forms.GroupBox();
            this.lstEvents = new System.Windows.Forms.ListBox();
            this.lblTurn = new System.Windows.Forms.Label();
            this.panelGame = new System.Windows.Forms.Panel();
            this.btnLevel10 = new System.Windows.Forms.Button();
            this.btnLevel15 = new System.Windows.Forms.Button();
            this.btnLevel20 = new System.Windows.Forms.Button();
            this.btnLevel25 = new System.Windows.Forms.Button();
            this.btnNormalGame = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBoxServer.SuspendLayout();
            this.groupBoxIP.SuspendLayout();
            this.groupBoxDataGridView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridStats)).BeginInit();
            this.groupBoxChangeGame.SuspendLayout();
            this.groupBoxListEvents.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCreateServer
            // 
            this.btnCreateServer.Location = new System.Drawing.Point(6, 21);
            this.btnCreateServer.Name = "btnCreateServer";
            this.btnCreateServer.Size = new System.Drawing.Size(157, 29);
            this.btnCreateServer.TabIndex = 0;
            this.btnCreateServer.Text = "Create Server";
            this.btnCreateServer.UseVisualStyleBackColor = true;
            this.btnCreateServer.Click += new System.EventHandler(this.btnCreateServer_Click);
            // 
            // groupBoxServer
            // 
            this.groupBoxServer.Controls.Add(this.btnExit);
            this.groupBoxServer.Controls.Add(this.btnJoinClient);
            this.groupBoxServer.Controls.Add(this.btnCreateServer);
            this.groupBoxServer.Location = new System.Drawing.Point(12, 12);
            this.groupBoxServer.Name = "groupBoxServer";
            this.groupBoxServer.Size = new System.Drawing.Size(169, 145);
            this.groupBoxServer.TabIndex = 1;
            this.groupBoxServer.TabStop = false;
            this.groupBoxServer.Text = "Server";
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(44, 110);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 29);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnJoinClient
            // 
            this.btnJoinClient.Location = new System.Drawing.Point(6, 64);
            this.btnJoinClient.Name = "btnJoinClient";
            this.btnJoinClient.Size = new System.Drawing.Size(157, 29);
            this.btnJoinClient.TabIndex = 1;
            this.btnJoinClient.Text = "Join as Client";
            this.btnJoinClient.UseVisualStyleBackColor = true;
            this.btnJoinClient.Click += new System.EventHandler(this.btnJoinClient_Click);
            // 
            // groupBoxIP
            // 
            this.groupBoxIP.Controls.Add(this.txtPort);
            this.groupBoxIP.Controls.Add(this.txtIp);
            this.groupBoxIP.Controls.Add(this.btnSaveSettings);
            this.groupBoxIP.Controls.Add(this.labelPort);
            this.groupBoxIP.Controls.Add(this.labelIP);
            this.groupBoxIP.Location = new System.Drawing.Point(208, 12);
            this.groupBoxIP.Name = "groupBoxIP";
            this.groupBoxIP.Size = new System.Drawing.Size(169, 145);
            this.groupBoxIP.TabIndex = 2;
            this.groupBoxIP.TabStop = false;
            this.groupBoxIP.Text = "IP";
            // 
            // txtPort
            // 
            this.txtPort.Location = new System.Drawing.Point(46, 64);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(117, 22);
            this.txtPort.TabIndex = 3;
            // 
            // txtIp
            // 
            this.txtIp.Location = new System.Drawing.Point(46, 28);
            this.txtIp.Name = "txtIp";
            this.txtIp.Size = new System.Drawing.Size(117, 22);
            this.txtIp.TabIndex = 4;
            // 
            // btnSaveSettings
            // 
            this.btnSaveSettings.Location = new System.Drawing.Point(47, 110);
            this.btnSaveSettings.Name = "btnSaveSettings";
            this.btnSaveSettings.Size = new System.Drawing.Size(75, 29);
            this.btnSaveSettings.TabIndex = 3;
            this.btnSaveSettings.Text = "Save";
            this.btnSaveSettings.UseVisualStyleBackColor = true;
            this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);
            // 
            // labelPort
            // 
            this.labelPort.AutoSize = true;
            this.labelPort.Location = new System.Drawing.Point(6, 70);
            this.labelPort.Name = "labelPort";
            this.labelPort.Size = new System.Drawing.Size(34, 16);
            this.labelPort.TabIndex = 1;
            this.labelPort.Text = "Port:";
            // 
            // labelIP
            // 
            this.labelIP.AutoSize = true;
            this.labelIP.Location = new System.Drawing.Point(6, 31);
            this.labelIP.Name = "labelIP";
            this.labelIP.Size = new System.Drawing.Size(22, 16);
            this.labelIP.TabIndex = 0;
            this.labelIP.Text = "IP:";
            // 
            // groupBoxDataGridView
            // 
            this.groupBoxDataGridView.Controls.Add(this.gridStats);
            this.groupBoxDataGridView.Location = new System.Drawing.Point(405, 12);
            this.groupBoxDataGridView.Name = "groupBoxDataGridView";
            this.groupBoxDataGridView.Size = new System.Drawing.Size(865, 145);
            this.groupBoxDataGridView.TabIndex = 3;
            this.groupBoxDataGridView.TabStop = false;
            this.groupBoxDataGridView.Text = "Table";
            // 
            // gridStats
            // 
            this.gridStats.AllowUserToOrderColumns = true;
            this.gridStats.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridStats.Location = new System.Drawing.Point(6, 21);
            this.gridStats.Name = "gridStats";
            this.gridStats.RowHeadersWidth = 51;
            this.gridStats.RowTemplate.Height = 24;
            this.gridStats.Size = new System.Drawing.Size(853, 118);
            this.gridStats.TabIndex = 4;
            // 
            // groupBoxChangeGame
            // 
            this.groupBoxChangeGame.Controls.Add(this.btnLevel25);
            this.groupBoxChangeGame.Controls.Add(this.btnLevel15);
            this.groupBoxChangeGame.Controls.Add(this.btnLevel20);
            this.groupBoxChangeGame.Controls.Add(this.btnLevel10);
            this.groupBoxChangeGame.Location = new System.Drawing.Point(337, 163);
            this.groupBoxChangeGame.Name = "groupBoxChangeGame";
            this.groupBoxChangeGame.Size = new System.Drawing.Size(250, 127);
            this.groupBoxChangeGame.TabIndex = 4;
            this.groupBoxChangeGame.TabStop = false;
            this.groupBoxChangeGame.Text = "Levels";
            // 
            // btnToggleTournament
            // 
            this.btnToggleTournament.Location = new System.Drawing.Point(6, 36);
            this.btnToggleTournament.Name = "btnToggleTournament";
            this.btnToggleTournament.Size = new System.Drawing.Size(157, 29);
            this.btnToggleTournament.TabIndex = 6;
            this.btnToggleTournament.Text = "Tournament";
            this.btnToggleTournament.UseVisualStyleBackColor = true;
            this.btnToggleTournament.Click += new System.EventHandler(this.btnToggleTournament_Click);
            // 
            // groupBoxListEvents
            // 
            this.groupBoxListEvents.Controls.Add(this.lstEvents);
            this.groupBoxListEvents.Location = new System.Drawing.Point(593, 163);
            this.groupBoxListEvents.Name = "groupBoxListEvents";
            this.groupBoxListEvents.Size = new System.Drawing.Size(677, 145);
            this.groupBoxListEvents.TabIndex = 5;
            this.groupBoxListEvents.TabStop = false;
            this.groupBoxListEvents.Text = "Events";
            // 
            // lstEvents
            // 
            this.lstEvents.FormattingEnabled = true;
            this.lstEvents.ItemHeight = 16;
            this.lstEvents.Location = new System.Drawing.Point(6, 21);
            this.lstEvents.Name = "lstEvents";
            this.lstEvents.Size = new System.Drawing.Size(665, 116);
            this.lstEvents.TabIndex = 0;
            // 
            // lblTurn
            // 
            this.lblTurn.AutoSize = true;
            this.lblTurn.Location = new System.Drawing.Point(15, 284);
            this.lblTurn.Name = "lblTurn";
            this.lblTurn.Size = new System.Drawing.Size(128, 16);
            this.lblTurn.TabIndex = 6;
            this.lblTurn.Text = "Current turn: Player 1";
            // 
            // panelGame
            // 
            this.panelGame.Location = new System.Drawing.Point(18, 314);
            this.panelGame.Name = "panelGame";
            this.panelGame.Size = new System.Drawing.Size(500, 500);
            this.panelGame.TabIndex = 7;
            this.panelGame.Paint += new System.Windows.Forms.PaintEventHandler(this.panelGame_Paint);
            this.panelGame.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelGame_MouseClick);
            // 
            // btnLevel10
            // 
            this.btnLevel10.Location = new System.Drawing.Point(9, 36);
            this.btnLevel10.Name = "btnLevel10";
            this.btnLevel10.Size = new System.Drawing.Size(105, 30);
            this.btnLevel10.TabIndex = 8;
            this.btnLevel10.Text = "Розмір 10";
            this.btnLevel10.UseVisualStyleBackColor = true;
            this.btnLevel10.Click += new System.EventHandler(this.btnLevel10_Click);
            // 
            // btnLevel15
            // 
            this.btnLevel15.Location = new System.Drawing.Point(9, 87);
            this.btnLevel15.Name = "btnLevel15";
            this.btnLevel15.Size = new System.Drawing.Size(105, 30);
            this.btnLevel15.TabIndex = 9;
            this.btnLevel15.Text = "Розмір 15";
            this.btnLevel15.UseVisualStyleBackColor = true;
            this.btnLevel15.Click += new System.EventHandler(this.btnLevel15_Click);
            // 
            // btnLevel20
            // 
            this.btnLevel20.Location = new System.Drawing.Point(139, 36);
            this.btnLevel20.Name = "btnLevel20";
            this.btnLevel20.Size = new System.Drawing.Size(105, 30);
            this.btnLevel20.TabIndex = 10;
            this.btnLevel20.Text = "Розмір 20";
            this.btnLevel20.UseVisualStyleBackColor = true;
            this.btnLevel20.Click += new System.EventHandler(this.btnLevel20_Click);
            // 
            // btnLevel25
            // 
            this.btnLevel25.Location = new System.Drawing.Point(139, 87);
            this.btnLevel25.Name = "btnLevel25";
            this.btnLevel25.Size = new System.Drawing.Size(105, 30);
            this.btnLevel25.TabIndex = 11;
            this.btnLevel25.Text = "Розмір 25";
            this.btnLevel25.UseVisualStyleBackColor = true;
            this.btnLevel25.Click += new System.EventHandler(this.btnLevel25_Click);
            // 
            // btnNormalGame
            // 
            this.btnNormalGame.Location = new System.Drawing.Point(6, 88);
            this.btnNormalGame.Name = "btnNormalGame";
            this.btnNormalGame.Size = new System.Drawing.Size(157, 29);
            this.btnNormalGame.TabIndex = 8;
            this.btnNormalGame.Text = "Normal Game";
            this.btnNormalGame.UseVisualStyleBackColor = true;
            this.btnNormalGame.Click += new System.EventHandler(this.btnNormalGame_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnToggleTournament);
            this.groupBox1.Controls.Add(this.btnNormalGame);
            this.groupBox1.Location = new System.Drawing.Point(162, 163);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(169, 127);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Type of game";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1288, 828);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panelGame);
            this.Controls.Add(this.lblTurn);
            this.Controls.Add(this.groupBoxListEvents);
            this.Controls.Add(this.groupBoxChangeGame);
            this.Controls.Add(this.groupBoxDataGridView);
            this.Controls.Add(this.groupBoxIP);
            this.Controls.Add(this.groupBoxServer);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBoxServer.ResumeLayout(false);
            this.groupBoxIP.ResumeLayout(false);
            this.groupBoxIP.PerformLayout();
            this.groupBoxDataGridView.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridStats)).EndInit();
            this.groupBoxChangeGame.ResumeLayout(false);
            this.groupBoxListEvents.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCreateServer;
        private System.Windows.Forms.GroupBox groupBoxServer;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnJoinClient;
        private System.Windows.Forms.GroupBox groupBoxIP;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.TextBox txtIp;
        private System.Windows.Forms.Button btnSaveSettings;
        private System.Windows.Forms.Label labelPort;
        private System.Windows.Forms.Label labelIP;
        private System.Windows.Forms.GroupBox groupBoxDataGridView;
        private System.Windows.Forms.DataGridView gridStats;
        private System.Windows.Forms.GroupBox groupBoxChangeGame;
        private System.Windows.Forms.Button btnToggleTournament;
        private System.Windows.Forms.GroupBox groupBoxListEvents;
        private System.Windows.Forms.ListBox lstEvents;
        private System.Windows.Forms.Label lblTurn;
        private System.Windows.Forms.Panel panelGame;
        private System.Windows.Forms.Button btnLevel10;
        private System.Windows.Forms.Button btnLevel15;
        private System.Windows.Forms.Button btnLevel20;
        private System.Windows.Forms.Button btnLevel25;
        private System.Windows.Forms.Button btnNormalGame;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}

