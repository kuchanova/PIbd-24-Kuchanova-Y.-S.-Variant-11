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
            lblLibrarians = new Label();
            clbLibrarians = new CheckedListBox();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(16, 140);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(186, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Выберите период отчета:";
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Location = new Point(12, 180);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(97, 20);
            lblStartDate.TabIndex = 1;
            lblStartDate.Text = "Дата начала:";
            // 
            // lblFinishDate
            // 
            lblFinishDate.AutoSize = true;
            lblFinishDate.Location = new Point(12, 227);
            lblFinishDate.Name = "lblFinishDate";
            lblFinishDate.Size = new Size(124, 20);
            lblFinishDate.TabIndex = 2;
            lblFinishDate.Text = "Дата окончания:";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(161, 175);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(158, 27);
            dtpStartDate.TabIndex = 3;
            // 
            // dtpFinishDate
            // 
            dtpFinishDate.Format = DateTimePickerFormat.Short;
            dtpFinishDate.Location = new Point(161, 220);
            dtpFinishDate.Name = "dtpFinishDate";
            dtpFinishDate.Size = new Size(158, 27);
            dtpFinishDate.TabIndex = 4;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(48, 271);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(124, 29);
            btnGenerate.TabIndex = 5;
            btnGenerate.Text = "Сформировать";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(178, 271);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(124, 29);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblLibrarians
            // 
            lblLibrarians.AutoSize = true;
            lblLibrarians.Location = new Point(9, 11);
            lblLibrarians.Name = "lblLibrarians";
            lblLibrarians.Size = new Size(193, 20);
            lblLibrarians.TabIndex = 7;
            lblLibrarians.Text = "Выберите библиотекарей:";
            // 
            // clbLibrarians
            // 
            clbLibrarians.FormattingEnabled = true;
            clbLibrarians.Location = new Point(204, 11);
            clbLibrarians.Name = "clbLibrarians";
            clbLibrarians.Size = new Size(267, 114);
            clbLibrarians.TabIndex = 8;
            // 
            // LibrariansReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(483, 312);
            Controls.Add(clbLibrarians);
            Controls.Add(lblLibrarians);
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
        private Label lblLibrarians;
        private CheckedListBox clbLibrarians;
    }
}