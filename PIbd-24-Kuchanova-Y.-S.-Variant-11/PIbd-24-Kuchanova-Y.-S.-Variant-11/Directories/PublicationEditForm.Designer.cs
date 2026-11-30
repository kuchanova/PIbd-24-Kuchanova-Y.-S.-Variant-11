namespace LibraryApp
{
    public partial class PublicationEditForm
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
            txtTitle = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            cmbTheme = new ComboBox();
            cmbType = new ComboBox();
            lblTitle = new Label();
            lblTheme = new Label();
            lblType = new Label();
            SuspendLayout();
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(160, 42);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(125, 27);
            txtTitle.TabIndex = 0;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(178, 162);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 1;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(178, 197);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // cmbTheme
            // 
            cmbTheme.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTheme.FormattingEnabled = true;
            cmbTheme.Location = new Point(134, 75);
            cmbTheme.Name = "cmbTheme";
            cmbTheme.Size = new Size(151, 28);
            cmbTheme.TabIndex = 3;
            // 
            // cmbType
            // 
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.FormattingEnabled = true;
            cmbType.Location = new Point(134, 109);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(151, 28);
            cmbType.TabIndex = 4;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(67, 45);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(80, 20);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "Название:";
            // 
            // lblTheme
            // 
            lblTheme.AutoSize = true;
            lblTheme.Location = new Point(51, 78);
            lblTheme.Name = "lblTheme";
            lblTheme.Size = new Size(77, 20);
            lblTheme.TabIndex = 6;
            lblTheme.Text = "Тематика:";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(28, 112);
            lblType.Name = "lblType";
            lblType.Size = new Size(100, 20);
            lblType.TabIndex = 7;
            lblType.Text = "Тип издания:";
            // 
            // PublicationEditForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(311, 268);
            Controls.Add(lblType);
            Controls.Add(lblTheme);
            Controls.Add(lblTitle);
            Controls.Add(cmbType);
            Controls.Add(cmbTheme);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtTitle);
            Name = "PublicationEditForm";
            Text = "Добавление и редактирование издания";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTitle;
        private Button btnSave;
        private Button btnCancel;
        private ComboBox cmbTheme;
        private ComboBox cmbType;
        private Label lblTitle;
        private Label lblTheme;
        private Label lblType;
    }
}