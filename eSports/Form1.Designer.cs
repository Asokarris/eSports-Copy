namespace eSports
{
    partial class Form1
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
            this.tbcPages = new System.Windows.Forms.TabControl();
            this.tbpTournamets = new System.Windows.Forms.TabPage();
            this.tbpMatches = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btn_Tourments = new System.Windows.Forms.Button();
            this.btn_Team = new System.Windows.Forms.Button();
            this.btn_Player = new System.Windows.Forms.Button();
            this.btn_Match = new System.Windows.Forms.Button();
            this.btn_Champions = new System.Windows.Forms.Button();
            this.btn_ImportXml = new System.Windows.Forms.Button();
            this.btn_ExportXml = new System.Windows.Forms.Button();
            this.btn_ImportJson = new System.Windows.Forms.Button();
            this.btn_Exportjson = new System.Windows.Forms.Button();
            this.btn_Logs = new System.Windows.Forms.Button();
            this.cbbChampionships = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.tbcPages.SuspendLayout();
            this.tbpTournamets.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // tbcPages
            // 
            this.tbcPages.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbcPages.Controls.Add(this.tbpTournamets);
            this.tbcPages.Controls.Add(this.tbpMatches);
            this.tbcPages.Controls.Add(this.tabPage3);
            this.tbcPages.Location = new System.Drawing.Point(0, 43);
            this.tbcPages.Margin = new System.Windows.Forms.Padding(4);
            this.tbcPages.Name = "tbcPages";
            this.tbcPages.SelectedIndex = 0;
            this.tbcPages.Size = new System.Drawing.Size(1635, 699);
            this.tbcPages.TabIndex = 0;
            // 
            // tbpTournamets
            // 
            this.tbpTournamets.Controls.Add(this.button4);
            this.tbpTournamets.Controls.Add(this.button3);
            this.tbpTournamets.Controls.Add(this.pictureBox1);
            this.tbpTournamets.Controls.Add(this.button2);
            this.tbpTournamets.Controls.Add(this.button1);
            this.tbpTournamets.Location = new System.Drawing.Point(4, 25);
            this.tbpTournamets.Margin = new System.Windows.Forms.Padding(4);
            this.tbpTournamets.Name = "tbpTournamets";
            this.tbpTournamets.Padding = new System.Windows.Forms.Padding(5);
            this.tbpTournamets.Size = new System.Drawing.Size(1627, 670);
            this.tbpTournamets.TabIndex = 1;
            this.tbpTournamets.Text = "Tournaments";
            this.tbpTournamets.UseVisualStyleBackColor = true;
            // 
            // tbpMatches
            // 
            this.tbpMatches.AutoScroll = true;
            this.tbpMatches.Location = new System.Drawing.Point(4, 25);
            this.tbpMatches.Margin = new System.Windows.Forms.Padding(5);
            this.tbpMatches.Name = "tbpMatches";
            this.tbpMatches.Padding = new System.Windows.Forms.Padding(5);
            this.tbpMatches.Size = new System.Drawing.Size(1627, 670);
            this.tbpMatches.TabIndex = 0;
            this.tbpMatches.Text = "Matches";
            this.tbpMatches.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.btn_Tourments);
            this.tabPage3.Controls.Add(this.btn_Team);
            this.tabPage3.Controls.Add(this.btn_Player);
            this.tabPage3.Controls.Add(this.btn_Match);
            this.tabPage3.Controls.Add(this.btn_Champions);
            this.tabPage3.Controls.Add(this.btn_ImportXml);
            this.tabPage3.Controls.Add(this.btn_ExportXml);
            this.tabPage3.Controls.Add(this.btn_ImportJson);
            this.tabPage3.Controls.Add(this.btn_Exportjson);
            this.tabPage3.Controls.Add(this.btn_Logs);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(5);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(5);
            this.tabPage3.Size = new System.Drawing.Size(1627, 670);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Navegação";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // btn_Tourments
            // 
            this.btn_Tourments.Location = new System.Drawing.Point(914, 51);
            this.btn_Tourments.Name = "btn_Tourments";
            this.btn_Tourments.Size = new System.Drawing.Size(160, 55);
            this.btn_Tourments.TabIndex = 9;
            this.btn_Tourments.Text = "Create Tourments";
            this.btn_Tourments.UseVisualStyleBackColor = true;
            this.btn_Tourments.Click += new System.EventHandler(this.btn_Tourments_Click);
            // 
            // btn_Team
            // 
            this.btn_Team.Location = new System.Drawing.Point(670, 51);
            this.btn_Team.Name = "btn_Team";
            this.btn_Team.Size = new System.Drawing.Size(160, 55);
            this.btn_Team.TabIndex = 8;
            this.btn_Team.Text = "Create Team";
            this.btn_Team.UseVisualStyleBackColor = true;
            this.btn_Team.Click += new System.EventHandler(this.btn_Team_Click);
            // 
            // btn_Player
            // 
            this.btn_Player.Location = new System.Drawing.Point(454, 51);
            this.btn_Player.Name = "btn_Player";
            this.btn_Player.Size = new System.Drawing.Size(160, 55);
            this.btn_Player.TabIndex = 7;
            this.btn_Player.Text = "Create Player";
            this.btn_Player.UseVisualStyleBackColor = true;
            this.btn_Player.Click += new System.EventHandler(this.btn_Player_Click);
            // 
            // btn_Match
            // 
            this.btn_Match.Location = new System.Drawing.Point(228, 51);
            this.btn_Match.Name = "btn_Match";
            this.btn_Match.Size = new System.Drawing.Size(160, 55);
            this.btn_Match.TabIndex = 6;
            this.btn_Match.Text = "Create Mach";
            this.btn_Match.UseVisualStyleBackColor = true;
            this.btn_Match.Click += new System.EventHandler(this.btn_Match_Click);
            // 
            // btn_Champions
            // 
            this.btn_Champions.Location = new System.Drawing.Point(32, 51);
            this.btn_Champions.Name = "btn_Champions";
            this.btn_Champions.Size = new System.Drawing.Size(160, 55);
            this.btn_Champions.TabIndex = 5;
            this.btn_Champions.Text = "Create ChampionShip";
            this.btn_Champions.UseVisualStyleBackColor = true;
            this.btn_Champions.Click += new System.EventHandler(this.btn_Champions_Click);
            // 
            // btn_ImportXml
            // 
            this.btn_ImportXml.Location = new System.Drawing.Point(914, 241);
            this.btn_ImportXml.Name = "btn_ImportXml";
            this.btn_ImportXml.Size = new System.Drawing.Size(160, 55);
            this.btn_ImportXml.TabIndex = 4;
            this.btn_ImportXml.Text = "Import XML";
            this.btn_ImportXml.UseVisualStyleBackColor = true;
            // 
            // btn_ExportXml
            // 
            this.btn_ExportXml.Location = new System.Drawing.Point(670, 241);
            this.btn_ExportXml.Name = "btn_ExportXml";
            this.btn_ExportXml.Size = new System.Drawing.Size(160, 55);
            this.btn_ExportXml.TabIndex = 3;
            this.btn_ExportXml.Text = "Export XML";
            this.btn_ExportXml.UseVisualStyleBackColor = true;
            // 
            // btn_ImportJson
            // 
            this.btn_ImportJson.Location = new System.Drawing.Point(454, 241);
            this.btn_ImportJson.Name = "btn_ImportJson";
            this.btn_ImportJson.Size = new System.Drawing.Size(160, 55);
            this.btn_ImportJson.TabIndex = 2;
            this.btn_ImportJson.Text = "Import Json";
            this.btn_ImportJson.UseVisualStyleBackColor = true;
            // 
            // btn_Exportjson
            // 
            this.btn_Exportjson.Location = new System.Drawing.Point(228, 241);
            this.btn_Exportjson.Name = "btn_Exportjson";
            this.btn_Exportjson.Size = new System.Drawing.Size(160, 55);
            this.btn_Exportjson.TabIndex = 1;
            this.btn_Exportjson.Text = "Export Json";
            this.btn_Exportjson.UseVisualStyleBackColor = true;
            // 
            // btn_Logs
            // 
            this.btn_Logs.Location = new System.Drawing.Point(32, 241);
            this.btn_Logs.Name = "btn_Logs";
            this.btn_Logs.Size = new System.Drawing.Size(160, 55);
            this.btn_Logs.TabIndex = 0;
            this.btn_Logs.Text = "View Logs";
            this.btn_Logs.UseVisualStyleBackColor = true;
            this.btn_Logs.Click += new System.EventHandler(this.btn_Logs_Click);
            // 
            // cbbChampionships
            // 
            this.cbbChampionships.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbChampionships.FormattingEnabled = true;
            this.cbbChampionships.Location = new System.Drawing.Point(5, 10);
            this.cbbChampionships.Margin = new System.Windows.Forms.Padding(4);
            this.cbbChampionships.Name = "cbbChampionships";
            this.cbbChampionships.Size = new System.Drawing.Size(477, 24);
            this.cbbChampionships.TabIndex = 1;
            this.cbbChampionships.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(350, 137);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "get image";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(538, 192);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 1;
            this.button2.Text = "put image";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_2);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.Location = new System.Drawing.Point(513, 60);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(140, 100);
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(308, 294);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 3;
            this.button3.Text = "export";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(308, 238);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 23);
            this.button4.TabIndex = 3;
            this.button4.Text = "import";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1643, 754);
            this.Controls.Add(this.cbbChampionships);
            this.Controls.Add(this.tbcPages);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tbcPages.ResumeLayout(false);
            this.tbpTournamets.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbcPages;
        private System.Windows.Forms.TabPage tbpMatches;
        private System.Windows.Forms.TabPage tbpTournamets;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.ComboBox cbbChampionships;
        private System.Windows.Forms.Button btnLogs;
        private System.Windows.Forms.Button btnTourments;
        private System.Windows.Forms.Button btnTeam;
        private System.Windows.Forms.Button btnPlayer;
        private System.Windows.Forms.Button btnMatch;
        private System.Windows.Forms.Button btnchampions;
        private System.Windows.Forms.Button btnImportXML;
        private System.Windows.Forms.Button btnExportJson;
        private System.Windows.Forms.Button btnExportXML;
        private System.Windows.Forms.Button btnImportJson;
        private System.Windows.Forms.Button btn_Tourments;
        private System.Windows.Forms.Button btn_Team;
        private System.Windows.Forms.Button btn_Player;
        private System.Windows.Forms.Button btn_Match;
        private System.Windows.Forms.Button btn_Champions;
        private System.Windows.Forms.Button btn_ImportXml;
        private System.Windows.Forms.Button btn_ExportXml;
        private System.Windows.Forms.Button btn_ImportJson;
        private System.Windows.Forms.Button btn_Exportjson;
        private System.Windows.Forms.Button btn_Logs;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
    }
}