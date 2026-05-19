namespace SchoolIS_Zotkin_24VP2
{
    partial class StartForm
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
            labelInfo = new Label();
            btnContinue = new Button();
            SuspendLayout();
            // 
            // labelInfo
            // 
            labelInfo.Dock = DockStyle.Fill;
            labelInfo.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelInfo.Location = new Point(0, 0);
            labelInfo.Name = "labelInfo";
            labelInfo.Size = new Size(382, 450);
            labelInfo.TabIndex = 0;
            labelInfo.Text = "ИС «Школа»\nРазработал: Зоткин Артём Юрьевич\nГруппа: 24ВП2";
            labelInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnContinue
            // 
            btnContinue.Dock = DockStyle.Bottom;
            btnContinue.Location = new Point(0, 427);
            btnContinue.Name = "btnContinue";
            btnContinue.Size = new Size(382, 23);
            btnContinue.TabIndex = 1;
            btnContinue.Text = "Продолжить";
            btnContinue.UseVisualStyleBackColor = true;
            btnContinue.Click += btnContinue_Click_1;
            // 
            // StartForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 450);
            Controls.Add(btnContinue);
            Controls.Add(labelInfo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "StartForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Стартовое окно";
            FormClosing += StartForm_FormClosing;
            ResumeLayout(false);
        }

        #endregion

        private Label labelInfo;
        private Button btnContinue;
    }
}