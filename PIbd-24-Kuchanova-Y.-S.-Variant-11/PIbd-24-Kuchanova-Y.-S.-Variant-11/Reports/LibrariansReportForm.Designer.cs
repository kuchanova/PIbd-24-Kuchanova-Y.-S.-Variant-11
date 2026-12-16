namespace LibraryApp.Reports
{
    partial class LibrariansReportForm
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
            lblTitle = new Label();
            lblStartDate = new Label();
            lblFinishDate = new Label();
            dtpStartDate = new DateTimePicker();
            dtpFinishDate = new DateTimePicker();
            btnGenerate = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(186, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Выберите период отчета:";
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Location = new Point(12, 43);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(97, 20);
            lblStartDate.TabIndex = 1;
            lblStartDate.Text = "Дата начала:";
            // 
            // lblFinishDate
            // 
            lblFinishDate.AutoSize = true;
            lblFinishDate.Location = new Point(12, 91);
            lblFinishDate.Name = "lblFinishDate";
            lblFinishDate.Size = new Size(124, 20);
            lblFinishDate.TabIndex = 2;
            lblFinishDate.Text = "Дата окончания:";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(161, 43);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(158, 27);
            dtpStartDate.TabIndex = 3;
            // 
            // dtpFinishDate
            // 
            dtpFinishDate.Format = DateTimePickerFormat.Short;
            dtpFinishDate.Location = new Point(161, 91);
            dtpFinishDate.Name = "dtpFinishDate";
            dtpFinishDate.Size = new Size(158, 27);
            dtpFinishDate.TabIndex = 4;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(55, 152);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(124, 29);
            btnGenerate.TabIndex = 5;
            btnGenerate.Text = "Сформировать";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(185, 152);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(124, 29);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // LibrariansReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 193);
            Controls.Add(btnCancel);
            Controls.Add(btnGenerate);
            Controls.Add(dtpFinishDate);
            Controls.Add(dtpStartDate);
            Controls.Add(lblFinishDate);
            Controls.Add(lblStartDate);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LibrariansReportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет о работе библиотекарей";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblStartDate;
        private Label lblFinishDate;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpFinishDate;
        private Button btnGenerate;
        private Button btnCancel;
    }
}