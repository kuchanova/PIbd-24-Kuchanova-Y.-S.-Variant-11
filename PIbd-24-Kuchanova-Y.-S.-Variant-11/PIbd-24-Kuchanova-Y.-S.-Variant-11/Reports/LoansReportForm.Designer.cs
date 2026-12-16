namespace LibraryApp.Reports
{
    partial class LoansReportForm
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
            btnGenerate = new Button();
            btnCancel = new Button();
            dtpDate = new DateTimePicker();
            lblDate = new Label();
            SuspendLayout();
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(55, 108);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(129, 29);
            btnGenerate.TabIndex = 0;
            btnGenerate.Text = "Сформировать";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(190, 108);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(129, 29);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(181, 33);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(189, 27);
            dtpDate.TabIndex = 2;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(12, 38);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(163, 20);
            lblDate.TabIndex = 3;
            lblDate.Text = "Выберите дату отчета:";
            // 
            // LoansReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 143);
            Controls.Add(lblDate);
            Controls.Add(dtpDate);
            Controls.Add(btnCancel);
            Controls.Add(btnGenerate);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoansReportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Распределение выдач по тематикам";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGenerate;
        private Button btnCancel;
        private DateTimePicker dtpDate;
        private Label lblDate;
    }
}