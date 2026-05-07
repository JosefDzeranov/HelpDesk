namespace HelpDeskWinFormsApp
{
    partial class ExportForm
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
            label1 = new System.Windows.Forms.Label();
            fileTypeComboBox = new System.Windows.Forms.ComboBox();
            exportFileDialog = new System.Windows.Forms.SaveFileDialog();
            exportButton = new System.Windows.Forms.Button();
            cancelButton = new System.Windows.Forms.Button();
            label2 = new System.Windows.Forms.Label();
            startDateTimePicker = new System.Windows.Forms.DateTimePicker();
            endDateTimePicker = new System.Windows.Forms.DateTimePicker();
            label3 = new System.Windows.Forms.Label();
            typeComboBox = new System.Windows.Forms.ComboBox();
            statusFilterCheckBox = new System.Windows.Forms.CheckBox();
            statusFilterComboBox = new System.Windows.Forms.ComboBox();
            progressBar = new System.Windows.Forms.ProgressBar();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label1.Location = new System.Drawing.Point(14, 52);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(147, 37);
            label1.TabIndex = 0;
            label1.Text = "Тип файла";
            // 
            // fileTypeComboBox
            // 
            fileTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            fileTypeComboBox.FormattingEnabled = true;
            fileTypeComboBox.Items.AddRange(new object[] { "Excel (.xlsx)", "Comma-Separated Values (.csv)" });
            fileTypeComboBox.Location = new System.Drawing.Point(167, 62);
            fileTypeComboBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            fileTypeComboBox.Name = "fileTypeComboBox";
            fileTypeComboBox.Size = new System.Drawing.Size(217, 28);
            fileTypeComboBox.TabIndex = 1;
            // 
            // exportFileDialog
            // 
            exportFileDialog.Filter = "Все файлы (*.*)|*.*";
            exportFileDialog.Title = "Экспорт";
            // 
            // exportButton
            // 
            exportButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            exportButton.Location = new System.Drawing.Point(14, 309);
            exportButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            exportButton.Name = "exportButton";
            exportButton.Size = new System.Drawing.Size(342, 31);
            exportButton.TabIndex = 2;
            exportButton.Text = "&Экспорт";
            exportButton.UseVisualStyleBackColor = true;
            exportButton.Click += ExportButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.DialogResult = System.Windows.Forms.DialogResult.Abort;
            cancelButton.Location = new System.Drawing.Point(14, 348);
            cancelButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new System.Drawing.Size(342, 31);
            cancelButton.TabIndex = 3;
            cancelButton.Text = "&Отмена";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += CancelButton_Click;
            // 
            // label2
            // 
            label2.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label2.Location = new System.Drawing.Point(14, 96);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(342, 40);
            label2.TabIndex = 4;
            label2.Text = "Временной интервал";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // startDateTimePicker
            // 
            startDateTimePicker.CustomFormat = "dd.MM.yyyy HH:mm";
            startDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            startDateTimePicker.Location = new System.Drawing.Point(14, 140);
            startDateTimePicker.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            startDateTimePicker.Name = "startDateTimePicker";
            startDateTimePicker.Size = new System.Drawing.Size(138, 27);
            startDateTimePicker.TabIndex = 5;
            // 
            // endDateTimePicker
            // 
            endDateTimePicker.CustomFormat = "dd.MM.yyyy HH:mm";
            endDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            endDateTimePicker.Location = new System.Drawing.Point(217, 140);
            endDateTimePicker.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            endDateTimePicker.Name = "endDateTimePicker";
            endDateTimePicker.Size = new System.Drawing.Size(138, 27);
            endDateTimePicker.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label3.Location = new System.Drawing.Point(14, 12);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(219, 37);
            label3.TabIndex = 7;
            label3.Text = "Экспортировать";
            // 
            // typeComboBox
            // 
            typeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            typeComboBox.FormattingEnabled = true;
            typeComboBox.Items.AddRange(new object[] { "Truble Ticket", "Пользователи" });
            typeComboBox.Location = new System.Drawing.Point(239, 21);
            typeComboBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            typeComboBox.Name = "typeComboBox";
            typeComboBox.Size = new System.Drawing.Size(154, 28);
            typeComboBox.TabIndex = 8;
            typeComboBox.SelectedIndexChanged += TypeComboBox_SelectedIndexChanged;
            // 
            // statusFilterCheckBox
            // 
            statusFilterCheckBox.AutoSize = true;
            statusFilterCheckBox.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            statusFilterCheckBox.Location = new System.Drawing.Point(14, 179);
            statusFilterCheckBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            statusFilterCheckBox.Name = "statusFilterCheckBox";
            statusFilterCheckBox.Size = new System.Drawing.Size(262, 41);
            statusFilterCheckBox.TabIndex = 9;
            statusFilterCheckBox.Text = "&Фильтр по статусу";
            statusFilterCheckBox.UseVisualStyleBackColor = true;
            statusFilterCheckBox.CheckedChanged += StatusFilterCheckBox_CheckedChanged;
            // 
            // statusFilterComboBox
            // 
            statusFilterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            statusFilterComboBox.FormattingEnabled = true;
            statusFilterComboBox.Location = new System.Drawing.Point(14, 232);
            statusFilterComboBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            statusFilterComboBox.Name = "statusFilterComboBox";
            statusFilterComboBox.Size = new System.Drawing.Size(341, 28);
            statusFilterComboBox.TabIndex = 10;
            // 
            // progressBar
            // 
            progressBar.Location = new System.Drawing.Point(14, 271);
            progressBar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            progressBar.MarqueeAnimationSpeed = 10;
            progressBar.Name = "progressBar";
            progressBar.Size = new System.Drawing.Size(342, 31);
            progressBar.Step = 1;
            progressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            progressBar.TabIndex = 11;
            // 
            // ExportForm
            // 
            AcceptButton = exportButton;
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(400, 393);
            ControlBox = false;
            Controls.Add(progressBar);
            Controls.Add(statusFilterComboBox);
            Controls.Add(statusFilterCheckBox);
            Controls.Add(typeComboBox);
            Controls.Add(label3);
            Controls.Add(endDateTimePicker);
            Controls.Add(startDateTimePicker);
            Controls.Add(label2);
            Controls.Add(cancelButton);
            Controls.Add(exportButton);
            Controls.Add(fileTypeComboBox);
            Controls.Add(label1);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            Name = "ExportForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "HelpDesk. Экспорт";
            FormClosing += ExportForm_FormClosing;
            Shown += ExportForm_Shown;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox fileTypeComboBox;
        private System.Windows.Forms.SaveFileDialog exportFileDialog;
        private System.Windows.Forms.Button exportButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker startDateTimePicker;
        private System.Windows.Forms.DateTimePicker endDateTimePicker;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox typeComboBox;
        private System.Windows.Forms.CheckBox statusFilterCheckBox;
        private System.Windows.Forms.ComboBox statusFilterComboBox;
        private System.Windows.Forms.ProgressBar progressBar;
    }
}