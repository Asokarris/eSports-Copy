namespace eSports
{
    partial class FormCreateTeam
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
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCreate = new System.Windows.Forms.Button();
            this.txtID = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCountry = new System.Windows.Forms.Label();
            this.txtCountry = new System.Windows.Forms.TextBox();
            this.lvwPlayersInTeam = new System.Windows.Forms.ListView();
            this.btnAddPlayer = new System.Windows.Forms.Button();
            this.btnRemovePlayer = new System.Windows.Forms.Button();
            this.lblListOfPlayers = new System.Windows.Forms.Label();
            this.lblPlayersInTeam = new System.Windows.Forms.Label();
            this.cbbListOfTeams = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.AutoSize = true;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnCancel.Location = new System.Drawing.Point(413, 160);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(86, 30);
            this.btnCancel.TabIndex = 16;
            this.btnCancel.Text = "Cancelar";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.AutoSize = true;
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnCreate.Location = new System.Drawing.Point(332, 160);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(75, 30);
            this.btnCreate.TabIndex = 15;
            this.btnCreate.Text = "Criar";
            this.btnCreate.UseVisualStyleBackColor = true;
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(12, 28);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(100, 22);
            this.txtID.TabIndex = 14;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(138, 9);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(44, 16);
            this.lblName.TabIndex = 13;
            this.lblName.Text = "Nome";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(12, 9);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(20, 16);
            this.lblID.TabIndex = 12;
            this.lblID.Text = "ID";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(141, 28);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(214, 22);
            this.txtName.TabIndex = 11;
            // 
            // lblCountry
            // 
            this.lblCountry.AutoSize = true;
            this.lblCountry.Location = new System.Drawing.Point(375, 9);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Size = new System.Drawing.Size(52, 16);
            this.lblCountry.TabIndex = 18;
            this.lblCountry.Text = "Country";
            // 
            // txtCountry
            // 
            this.txtCountry.Location = new System.Drawing.Point(378, 28);
            this.txtCountry.Name = "txtCountry";
            this.txtCountry.Size = new System.Drawing.Size(118, 22);
            this.txtCountry.TabIndex = 19;
            // 
            // lvwPlayersInTeam
            // 
            this.lvwPlayersInTeam.HideSelection = false;
            this.lvwPlayersInTeam.Location = new System.Drawing.Point(15, 75);
            this.lvwPlayersInTeam.Name = "lvwPlayersInTeam";
            this.lvwPlayersInTeam.Size = new System.Drawing.Size(179, 115);
            this.lvwPlayersInTeam.TabIndex = 20;
            this.lvwPlayersInTeam.UseCompatibleStateImageBehavior = false;
            // 
            // btnAddPlayer
            // 
            this.btnAddPlayer.AutoSize = true;
            this.btnAddPlayer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnAddPlayer.Location = new System.Drawing.Point(200, 124);
            this.btnAddPlayer.Name = "btnAddPlayer";
            this.btnAddPlayer.Size = new System.Drawing.Size(89, 30);
            this.btnAddPlayer.TabIndex = 22;
            this.btnAddPlayer.Text = "Adicionar";
            this.btnAddPlayer.UseVisualStyleBackColor = true;
            // 
            // btnRemovePlayer
            // 
            this.btnRemovePlayer.AutoSize = true;
            this.btnRemovePlayer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnRemovePlayer.Location = new System.Drawing.Point(203, 160);
            this.btnRemovePlayer.Name = "btnRemovePlayer";
            this.btnRemovePlayer.Size = new System.Drawing.Size(86, 30);
            this.btnRemovePlayer.TabIndex = 23;
            this.btnRemovePlayer.Text = "Remover";
            this.btnRemovePlayer.UseVisualStyleBackColor = true;
            // 
            // lblListOfPlayers
            // 
            this.lblListOfPlayers.AutoSize = true;
            this.lblListOfPlayers.Location = new System.Drawing.Point(200, 75);
            this.lblListOfPlayers.Name = "lblListOfPlayers";
            this.lblListOfPlayers.Size = new System.Drawing.Size(119, 16);
            this.lblListOfPlayers.TabIndex = 24;
            this.lblListOfPlayers.Text = "Lista de jogadores";
            // 
            // lblPlayersInTeam
            // 
            this.lblPlayersInTeam.AutoSize = true;
            this.lblPlayersInTeam.Location = new System.Drawing.Point(12, 56);
            this.lblPlayersInTeam.Name = "lblPlayersInTeam";
            this.lblPlayersInTeam.Size = new System.Drawing.Size(136, 16);
            this.lblPlayersInTeam.TabIndex = 25;
            this.lblPlayersInTeam.Text = "Jogadores na equipa";
            // 
            // cbbListOfTeams
            // 
            this.cbbListOfTeams.FormattingEnabled = true;
            this.cbbListOfTeams.Location = new System.Drawing.Point(203, 94);
            this.cbbListOfTeams.Name = "cbbListOfTeams";
            this.cbbListOfTeams.Size = new System.Drawing.Size(118, 24);
            this.cbbListOfTeams.TabIndex = 60;
            // 
            // FormCreateTeam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(511, 208);
            this.Controls.Add(this.cbbListOfTeams);
            this.Controls.Add(this.lblPlayersInTeam);
            this.Controls.Add(this.lblListOfPlayers);
            this.Controls.Add(this.btnRemovePlayer);
            this.Controls.Add(this.btnAddPlayer);
            this.Controls.Add(this.lvwPlayersInTeam);
            this.Controls.Add(this.txtCountry);
            this.Controls.Add(this.lblCountry);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.txtName);
            this.Name = "FormCreateTeam";
            this.Text = "Criar Equipa";
            this.Load += new System.EventHandler(this.FormCreateTeam_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.TextBox txtCountry;
        private System.Windows.Forms.ListView lvwPlayersInTeam;
        private System.Windows.Forms.Button btnAddPlayer;
        private System.Windows.Forms.Button btnRemovePlayer;
        private System.Windows.Forms.Label lblListOfPlayers;
        private System.Windows.Forms.Label lblPlayersInTeam;
        private System.Windows.Forms.ComboBox cbbListOfTeams;
    }
}