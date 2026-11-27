namespace eSports
{
    partial class FormCreateChampionship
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
            this.txtID = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.dtpYear = new System.Windows.Forms.DateTimePicker();
            this.cbbListOfTourments = new System.Windows.Forms.ComboBox();
            this.lblTourments = new System.Windows.Forms.Label();
            this.lblListOfTourments = new System.Windows.Forms.Label();
            this.btnRemoveTourment = new System.Windows.Forms.Button();
            this.btnAddTourment = new System.Windows.Forms.Button();
            this.lvwTourments = new System.Windows.Forms.ListView();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCreate = new System.Windows.Forms.Button();
            this.lblYear = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(12, 28);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(136, 22);
            this.txtID.TabIndex = 49;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(151, 9);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(44, 16);
            this.lblName.TabIndex = 48;
            this.lblName.Text = "Nome";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(12, 9);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(20, 16);
            this.lblID.TabIndex = 47;
            this.lblID.Text = "ID";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(154, 28);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(214, 22);
            this.txtName.TabIndex = 46;
            // 
            // dtpYear
            // 
            this.dtpYear.CustomFormat = "yyyy";
            this.dtpYear.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpYear.Location = new System.Drawing.Point(374, 28);
            this.dtpYear.Name = "dtpYear";
            this.dtpYear.Size = new System.Drawing.Size(64, 22);
            this.dtpYear.TabIndex = 50;
            // 
            // cbbListOfTourments
            // 
            this.cbbListOfTourments.FormattingEnabled = true;
            this.cbbListOfTourments.Location = new System.Drawing.Point(158, 91);
            this.cbbListOfTourments.Name = "cbbListOfTourments";
            this.cbbListOfTourments.Size = new System.Drawing.Size(118, 24);
            this.cbbListOfTourments.TabIndex = 64;
            // 
            // lblTourments
            // 
            this.lblTourments.AutoSize = true;
            this.lblTourments.Location = new System.Drawing.Point(12, 53);
            this.lblTourments.Name = "lblTourments";
            this.lblTourments.Size = new System.Drawing.Size(61, 16);
            this.lblTourments.TabIndex = 63;
            this.lblTourments.Text = "Torneios";
            // 
            // lblListOfTourments
            // 
            this.lblListOfTourments.AutoSize = true;
            this.lblListOfTourments.Location = new System.Drawing.Point(155, 72);
            this.lblListOfTourments.Name = "lblListOfTourments";
            this.lblListOfTourments.Size = new System.Drawing.Size(105, 16);
            this.lblListOfTourments.TabIndex = 62;
            this.lblListOfTourments.Text = "Lista de torneios";
            // 
            // btnRemoveTourment
            // 
            this.btnRemoveTourment.AutoSize = true;
            this.btnRemoveTourment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnRemoveTourment.Location = new System.Drawing.Point(161, 157);
            this.btnRemoveTourment.Name = "btnRemoveTourment";
            this.btnRemoveTourment.Size = new System.Drawing.Size(86, 30);
            this.btnRemoveTourment.TabIndex = 61;
            this.btnRemoveTourment.Text = "Remover";
            this.btnRemoveTourment.UseVisualStyleBackColor = true;
            // 
            // btnAddTourment
            // 
            this.btnAddTourment.AutoSize = true;
            this.btnAddTourment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnAddTourment.Location = new System.Drawing.Point(158, 121);
            this.btnAddTourment.Name = "btnAddTourment";
            this.btnAddTourment.Size = new System.Drawing.Size(89, 30);
            this.btnAddTourment.TabIndex = 60;
            this.btnAddTourment.Text = "Adicionar";
            this.btnAddTourment.UseVisualStyleBackColor = true;
            // 
            // lvwTourments
            // 
            this.lvwTourments.HideSelection = false;
            this.lvwTourments.Location = new System.Drawing.Point(12, 72);
            this.lvwTourments.Name = "lvwTourments";
            this.lvwTourments.Size = new System.Drawing.Size(140, 115);
            this.lvwTourments.TabIndex = 59;
            this.lvwTourments.UseCompatibleStateImageBehavior = false;
            // 
            // btnCancel
            // 
            this.btnCancel.AutoSize = true;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnCancel.Location = new System.Drawing.Point(374, 170);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(86, 30);
            this.btnCancel.TabIndex = 66;
            this.btnCancel.Text = "Cancelar";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.AutoSize = true;
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnCreate.Location = new System.Drawing.Point(296, 170);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(75, 30);
            this.btnCreate.TabIndex = 65;
            this.btnCreate.Text = "Criar";
            this.btnCreate.UseVisualStyleBackColor = true;
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Location = new System.Drawing.Point(371, 9);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(31, 16);
            this.lblYear.TabIndex = 67;
            this.lblYear.Text = "Ano";
            // 
            // FormCreateChampionship
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(472, 212);
            this.Controls.Add(this.lblYear);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.cbbListOfTourments);
            this.Controls.Add(this.lblTourments);
            this.Controls.Add(this.lblListOfTourments);
            this.Controls.Add(this.btnRemoveTourment);
            this.Controls.Add(this.btnAddTourment);
            this.Controls.Add(this.lvwTourments);
            this.Controls.Add(this.dtpYear);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.txtName);
            this.Name = "FormCreateChampionship";
            this.Text = "Criar Campeonato";
            this.Load += new System.EventHandler(this.FormCreateChampionship_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.DateTimePicker dtpYear;
        private System.Windows.Forms.ComboBox cbbListOfTourments;
        private System.Windows.Forms.Label lblTourments;
        private System.Windows.Forms.Label lblListOfTourments;
        private System.Windows.Forms.Button btnRemoveTourment;
        private System.Windows.Forms.Button btnAddTourment;
        private System.Windows.Forms.ListView lvwTourments;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Label lblYear;
    }
}