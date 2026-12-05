namespace ITServiceAccounting.forms
{
    partial class FormDirectoryReport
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
            chkServices = new CheckBox();
            chkExecutors = new CheckBox();
            chkOrganizations = new CheckBox();
            btnGenerate = new Button();
            SuspendLayout();
            // 
            // chkServices
            // 
            chkServices.AutoSize = true;
            chkServices.Location = new Point(12, 0);
            chkServices.Name = "chkServices";
            chkServices.Size = new Size(64, 19);
            chkServices.TabIndex = 0;
            chkServices.Text = "Услуги";
            chkServices.UseVisualStyleBackColor = true;
            // 
            // chkExecutors
            // 
            chkExecutors.AutoSize = true;
            chkExecutors.Location = new Point(82, 0);
            chkExecutors.Name = "chkExecutors";
            chkExecutors.Size = new Size(101, 19);
            chkExecutors.TabIndex = 1;
            chkExecutors.Text = "Исполнители";
            chkExecutors.UseVisualStyleBackColor = true;
            // 
            // chkOrganizations
            // 
            chkOrganizations.AutoSize = true;
            chkOrganizations.Location = new Point(188, 0);
            chkOrganizations.Name = "chkOrganizations";
            chkOrganizations.Size = new Size(99, 19);
            chkOrganizations.TabIndex = 2;
            chkOrganizations.Text = "Организации";
            chkOrganizations.UseVisualStyleBackColor = true;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(12, 25);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(136, 23);
            btnGenerate.TabIndex = 3;
            btnGenerate.Text = "Сформировать отчет";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // FormDirectoryReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGenerate);
            Controls.Add(chkOrganizations);
            Controls.Add(chkExecutors);
            Controls.Add(chkServices);
            Name = "FormDirectoryReport";
            Text = "FormDirectoryReport";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkServices;
        private CheckBox chkExecutors;
        private CheckBox chkOrganizations;
        private Button btnGenerate;
    }
}