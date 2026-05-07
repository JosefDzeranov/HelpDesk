namespace HelpDeskWinFormsApp
{
    partial class AddTrubleTicketForm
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
            userNameTextBox = new System.Windows.Forms.TextBox();
            label2 = new System.Windows.Forms.Label();
            trubleRichTextBox = new System.Windows.Forms.RichTextBox();
            createTrubleTicketButton = new System.Windows.Forms.Button();
            cancelButton = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label1.Location = new System.Drawing.Point(17, 15);
            label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(290, 45);
            label1.TabIndex = 0;
            label1.Text = "Имя пользователя";
            // 
            // userNameTextBox
            // 
            userNameTextBox.Location = new System.Drawing.Point(300, 27);
            userNameTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            userNameTextBox.Name = "userNameTextBox";
            userNameTextBox.ReadOnly = true;
            userNameTextBox.Size = new System.Drawing.Size(256, 31);
            userNameTextBox.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label2.Location = new System.Drawing.Point(17, 70);
            label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(394, 45);
            label2.TabIndex = 2;
            label2.Text = "Опишите вашу проблему";
            // 
            // trubleRichTextBox
            // 
            trubleRichTextBox.Location = new System.Drawing.Point(17, 125);
            trubleRichTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            trubleRichTextBox.Name = "trubleRichTextBox";
            trubleRichTextBox.Size = new System.Drawing.Size(538, 399);
            trubleRichTextBox.TabIndex = 3;
            trubleRichTextBox.Text = "";
            trubleRichTextBox.TextChanged += TrubleRichTextBox_TextChanged;
            // 
            // createTrubleTicketButton
            // 
            createTrubleTicketButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            createTrubleTicketButton.Enabled = false;
            createTrubleTicketButton.Location = new System.Drawing.Point(17, 537);
            createTrubleTicketButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            createTrubleTicketButton.Name = "createTrubleTicketButton";
            createTrubleTicketButton.Size = new System.Drawing.Size(540, 57);
            createTrubleTicketButton.TabIndex = 4;
            createTrubleTicketButton.Text = "&Создать заявку";
            createTrubleTicketButton.UseVisualStyleBackColor = true;
            // 
            // cancelButton
            // 
            cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            cancelButton.Location = new System.Drawing.Point(17, 603);
            cancelButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new System.Drawing.Size(540, 57);
            cancelButton.TabIndex = 5;
            cancelButton.Text = "&Отмена";
            cancelButton.UseVisualStyleBackColor = true;
            // 
            // AddTrubleTicketForm
            // 
            AcceptButton = createTrubleTicketButton;
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = cancelButton;
            ClientSize = new System.Drawing.Size(574, 673);
            Controls.Add(cancelButton);
            Controls.Add(createTrubleTicketButton);
            Controls.Add(trubleRichTextBox);
            Controls.Add(label2);
            Controls.Add(userNameTextBox);
            Controls.Add(label1);
            Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddTrubleTicketForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "HelpDesk Создание заявки";
            FormClosing += AddTrubleTicketForm_FormClosing;
            Shown += AddTrubleTicketForm_Shown;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox userNameTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox trubleRichTextBox;
        private System.Windows.Forms.Button createTrubleTicketButton;
        private System.Windows.Forms.Button cancelButton;
    }
}