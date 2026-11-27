namespace eSports
{
    partial class FormLogs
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
            this.mcLogs = new System.Windows.Forms.MonthCalendar();
            this.txtLogs = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // mcLogs
            // 
            this.mcLogs.Location = new System.Drawing.Point(18, 102);
            this.mcLogs.Name = "mcLogs";
            this.mcLogs.TabIndex = 0;
            this.mcLogs.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.mcLogs_DateChanged);
            // 
            // txtLogs
            // 
            this.txtLogs.Location = new System.Drawing.Point(328, 12);
            this.txtLogs.Multiline = true;
            this.txtLogs.Name = "txtLogs";
            this.txtLogs.Size = new System.Drawing.Size(489, 426);
            this.txtLogs.TabIndex = 1;
            // 
            // FormLogs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(829, 450);
            this.Controls.Add(this.txtLogs);
            this.Controls.Add(this.mcLogs);
            this.Name = "FormLogs";
            this.Text = "FormLogs";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MonthCalendar mcLogs;
        private System.Windows.Forms.TextBox txtLogs;
    }
}