namespace ITServiceAccounting.forms
{
    partial class FormChartReport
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
            dtpDate = new DateTimePicker();
            btnGenerate = new Button();
            SuspendLayout();
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(12, 12);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(200, 23);
            dtpDate.TabIndex = 0;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(12, 41);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(132, 23);
            btnGenerate.TabIndex = 1;
            btnGenerate.Text = "Сформировать отчет";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // FormChartReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGenerate);
            Controls.Add(dtpDate);
            Name = "FormChartReport";
            Text = "FormChartReport";
            ResumeLayout(false);
        }

        #endregion

        private DateTimePicker dtpDate;
        private Button btnGenerate;
    }
}