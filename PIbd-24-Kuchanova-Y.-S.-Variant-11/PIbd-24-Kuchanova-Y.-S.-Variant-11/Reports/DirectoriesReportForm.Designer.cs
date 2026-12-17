namespace LibraryApp.Reports
{
    partial class DirectoriesReportForm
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
            chkThemes = new CheckBox();
            chkLibrarians = new CheckBox();
            chkCards = new CheckBox();
            chkReaders = new CheckBox();
            chkPublications = new CheckBox();
            lblTitle = new Label();
            SuspendLayout();
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(59, 262);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(133, 29);
            btnGenerate.TabIndex = 0;
            btnGenerate.Text = "Сформировать";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(198, 262);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(133, 29);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // chkThemes
            // 
            chkThemes.AutoSize = true;
            chkThemes.Location = new Point(12, 64);
            chkThemes.Name = "chkThemes";
            chkThemes.Size = new Size(97, 24);
            chkThemes.TabIndex = 2;
            chkThemes.Text = "Тематики";
            chkThemes.UseVisualStyleBackColor = true;
            // 
            // chkLibrarians
            // 
            chkLibrarians.AutoSize = true;
            chkLibrarians.Location = new Point(12, 94);
            chkLibrarians.Name = "chkLibrarians";
            chkLibrarians.Size = new Size(131, 24);
            chkLibrarians.TabIndex = 3;
            chkLibrarians.Text = "Библиотекари";
            chkLibrarians.UseVisualStyleBackColor = true;
            // 
            // chkCards
            // 
            chkCards.AutoSize = true;
            chkCards.Location = new Point(12, 124);
            chkCards.Name = "chkCards";
            chkCards.Size = new Size(180, 24);
            chkCards.TabIndex = 4;
            chkCards.Text = "Читательские билеты";
            chkCards.UseVisualStyleBackColor = true;
            // 
            // chkReaders
            // 
            chkReaders.AutoSize = true;
            chkReaders.Location = new Point(12, 154);
            chkReaders.Name = "chkReaders";
            chkReaders.Size = new Size(95, 24);
            chkReaders.TabIndex = 5;
            chkReaders.Text = "Читатели";
            chkReaders.UseVisualStyleBackColor = true;
            // 
            // chkPublications
            // 
            chkPublications.AutoSize = true;
            chkPublications.Location = new Point(12, 184);
            chkPublications.Name = "chkPublications";
            chkPublications.Size = new Size(91, 24);
            chkPublications.TabIndex = 6;
            chkPublications.Text = "Издания";
            chkPublications.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(12, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(273, 20);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "Выберите справочники для выгрузки:";
            // 
            // DirectoriesReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 303);
            Controls.Add(lblTitle);
            Controls.Add(chkPublications);
            Controls.Add(chkReaders);
            Controls.Add(chkCards);
            Controls.Add(chkLibrarians);
            Controls.Add(chkThemes);
            Controls.Add(btnCancel);
            Controls.Add(btnGenerate);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DirectoriesReportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Выгрузка справочников";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGenerate;
        private Button btnCancel;
        private CheckBox chkThemes;
        private CheckBox chkLibrarians;
        private CheckBox chkCards;
        private CheckBox chkReaders;
        private CheckBox chkPublications;
        private Label lblTitle;
    }
}