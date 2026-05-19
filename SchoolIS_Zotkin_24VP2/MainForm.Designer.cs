namespace SchoolIS_Zotkin_24VP2
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            menuStrip1 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            создатьБДToolStripMenuItem = new ToolStripMenuItem();
            открытьБДToolStripMenuItem = new ToolStripMenuItem();
            сохранитьБДToolStripMenuItem = new ToolStripMenuItem();
            экспортВPDFToolStripMenuItem = new ToolStripMenuItem();
            удалитьБДToolStripMenuItem = new ToolStripMenuItem();
            выходToolStripMenuItem = new ToolStripMenuItem();
            поискФильтрToolStripMenuItem = new ToolStripMenuItem();
            поискToolStripMenuItem = new ToolStripMenuItem();
            найтиToolStripMenuItem = new ToolStripMenuItem();
            отменитьПоискToolStripMenuItem = new ToolStripMenuItem();
            сортировкаToolStripMenuItem = new ToolStripMenuItem();
            поФИОToolStripMenuItem = new ToolStripMenuItem();
            поКлассуToolStripMenuItem = new ToolStripMenuItem();
            поУспеваемостиToolStripMenuItem = new ToolStripMenuItem();
            отменитьСортировкуToolStripMenuItem = new ToolStripMenuItem();
            фильтрToolStripMenuItem = new ToolStripMenuItem();
            поКлассуToolStripMenuItem1 = new ToolStripMenuItem();
            поПосещаемостиToolStripMenuItem = new ToolStripMenuItem();
            отменитьФильтрToolStripMenuItem = new ToolStripMenuItem();
            dataGridView1 = new DataGridView();
            panelInput = new Panel();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnClear = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            numGrade = new NumericUpDown();
            numAttendance = new NumericUpDown();
            txtParents = new TextBox();
            dtpBirth = new DateTimePicker();
            txtClass = new TextBox();
            txtFIO = new TextBox();
            btnClose = new Button();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panelInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGrade).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAttendance).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.MistyRose;
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, поискФильтрToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(960, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.BackColor = Color.MistyRose;
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { создатьБДToolStripMenuItem, открытьБДToolStripMenuItem, сохранитьБДToolStripMenuItem, экспортВPDFToolStripMenuItem, удалитьБДToolStripMenuItem, выходToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(48, 20);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // создатьБДToolStripMenuItem
            // 
            создатьБДToolStripMenuItem.Name = "создатьБДToolStripMenuItem";
            создатьБДToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            создатьБДToolStripMenuItem.Size = new Size(225, 22);
            создатьБДToolStripMenuItem.Text = "Создать БД";
            создатьБДToolStripMenuItem.Click += создатьБДToolStripMenuItem_Click;
            // 
            // открытьБДToolStripMenuItem
            // 
            открытьБДToolStripMenuItem.Name = "открытьБДToolStripMenuItem";
            открытьБДToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            открытьБДToolStripMenuItem.Size = new Size(225, 22);
            открытьБДToolStripMenuItem.Text = "Открыть БД";
            открытьБДToolStripMenuItem.Click += открытьБДToolStripMenuItem_Click;
            // 
            // сохранитьБДToolStripMenuItem
            // 
            сохранитьБДToolStripMenuItem.Name = "сохранитьБДToolStripMenuItem";
            сохранитьБДToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            сохранитьБДToolStripMenuItem.Size = new Size(225, 22);
            сохранитьБДToolStripMenuItem.Text = "Сохранить БД";
            сохранитьБДToolStripMenuItem.Click += сохранитьБДToolStripMenuItem_Click;
            // 
            // экспортВPDFToolStripMenuItem
            // 
            экспортВPDFToolStripMenuItem.Name = "экспортВPDFToolStripMenuItem";
            экспортВPDFToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.P;
            экспортВPDFToolStripMenuItem.Size = new Size(225, 22);
            экспортВPDFToolStripMenuItem.Text = "Экспорт в PDF";
            экспортВPDFToolStripMenuItem.Click += экспортВPDFToolStripMenuItem_Click_1;
            // 
            // удалитьБДToolStripMenuItem
            // 
            удалитьБДToolStripMenuItem.Name = "удалитьБДToolStripMenuItem";
            удалитьБДToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D;
            удалитьБДToolStripMenuItem.Size = new Size(225, 22);
            удалитьБДToolStripMenuItem.Text = "Удалить БД";
            удалитьБДToolStripMenuItem.Click += удалитьБДToolStripMenuItem_Click;
            // 
            // выходToolStripMenuItem
            // 
            выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            выходToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
            выходToolStripMenuItem.Size = new Size(225, 22);
            выходToolStripMenuItem.Text = "Выход";
            выходToolStripMenuItem.Click += выходToolStripMenuItem_Click;
            // 
            // поискФильтрToolStripMenuItem
            // 
            поискФильтрToolStripMenuItem.BackColor = Color.MistyRose;
            поискФильтрToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { поискToolStripMenuItem, сортировкаToolStripMenuItem, фильтрToolStripMenuItem });
            поискФильтрToolStripMenuItem.Name = "поискФильтрToolStripMenuItem";
            поискФильтрToolStripMenuItem.Size = new Size(100, 20);
            поискФильтрToolStripMenuItem.Text = "Поиск/Фильтр";
            // 
            // поискToolStripMenuItem
            // 
            поискToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { найтиToolStripMenuItem, отменитьПоискToolStripMenuItem });
            поискToolStripMenuItem.Name = "поискToolStripMenuItem";
            поискToolStripMenuItem.Size = new Size(140, 22);
            поискToolStripMenuItem.Text = "Поиск";
            // 
            // найтиToolStripMenuItem
            // 
            найтиToolStripMenuItem.Name = "найтиToolStripMenuItem";
            найтиToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.F;
            найтиToolStripMenuItem.Size = new Size(205, 22);
            найтиToolStripMenuItem.Text = "Найти";
            найтиToolStripMenuItem.Click += найтиToolStripMenuItem_Click;
            // 
            // отменитьПоискToolStripMenuItem
            // 
            отменитьПоискToolStripMenuItem.Name = "отменитьПоискToolStripMenuItem";
            отменитьПоискToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.R;
            отменитьПоискToolStripMenuItem.Size = new Size(205, 22);
            отменитьПоискToolStripMenuItem.Text = "Отменить поиск";
            отменитьПоискToolStripMenuItem.Click += отменитьПоискToolStripMenuItem_Click;
            // 
            // сортировкаToolStripMenuItem
            // 
            сортировкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { поФИОToolStripMenuItem, поКлассуToolStripMenuItem, поУспеваемостиToolStripMenuItem, отменитьСортировкуToolStripMenuItem });
            сортировкаToolStripMenuItem.Name = "сортировкаToolStripMenuItem";
            сортировкаToolStripMenuItem.Size = new Size(140, 22);
            сортировкаToolStripMenuItem.Text = "Сортировка";
            // 
            // поФИОToolStripMenuItem
            // 
            поФИОToolStripMenuItem.Name = "поФИОToolStripMenuItem";
            поФИОToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.F;
            поФИОToolStripMenuItem.Size = new Size(268, 22);
            поФИОToolStripMenuItem.Text = "По ФИО";
            поФИОToolStripMenuItem.Click += поФИОToolStripMenuItem_Click;
            // 
            // поКлассуToolStripMenuItem
            // 
            поКлассуToolStripMenuItem.Name = "поКлассуToolStripMenuItem";
            поКлассуToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.C;
            поКлассуToolStripMenuItem.Size = new Size(268, 22);
            поКлассуToolStripMenuItem.Text = "По классу";
            поКлассуToolStripMenuItem.Click += поКлассуToolStripMenuItem_Click;
            // 
            // поУспеваемостиToolStripMenuItem
            // 
            поУспеваемостиToolStripMenuItem.Name = "поУспеваемостиToolStripMenuItem";
            поУспеваемостиToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.Y;
            поУспеваемостиToolStripMenuItem.Size = new Size(268, 22);
            поУспеваемостиToolStripMenuItem.Text = "По успеваемости";
            поУспеваемостиToolStripMenuItem.Click += поУспеваемостиToolStripMenuItem_Click;
            // 
            // отменитьСортировкуToolStripMenuItem
            // 
            отменитьСортировкуToolStripMenuItem.Name = "отменитьСортировкуToolStripMenuItem";
            отменитьСортировкуToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.R;
            отменитьСортировкуToolStripMenuItem.Size = new Size(268, 22);
            отменитьСортировкуToolStripMenuItem.Text = "Отменить сортировку";
            отменитьСортировкуToolStripMenuItem.Click += отменитьСортировкуToolStripMenuItem_Click;
            // 
            // фильтрToolStripMenuItem
            // 
            фильтрToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { поКлассуToolStripMenuItem1, поПосещаемостиToolStripMenuItem, отменитьФильтрToolStripMenuItem });
            фильтрToolStripMenuItem.Name = "фильтрToolStripMenuItem";
            фильтрToolStripMenuItem.Size = new Size(140, 22);
            фильтрToolStripMenuItem.Text = "Фильтр";
            // 
            // поКлассуToolStripMenuItem1
            // 
            поКлассуToolStripMenuItem1.Name = "поКлассуToolStripMenuItem1";
            поКлассуToolStripMenuItem1.ShortcutKeys = Keys.Alt | Keys.F;
            поКлассуToolStripMenuItem1.Size = new Size(209, 22);
            поКлассуToolStripMenuItem1.Text = "По классу";
            поКлассуToolStripMenuItem1.Click += поКлассуToolStripMenuItem1_Click;
            // 
            // поПосещаемостиToolStripMenuItem
            // 
            поПосещаемостиToolStripMenuItem.Name = "поПосещаемостиToolStripMenuItem";
            поПосещаемостиToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.I;
            поПосещаемостиToolStripMenuItem.Size = new Size(209, 22);
            поПосещаемостиToolStripMenuItem.Text = "По посещаемости";
            поПосещаемостиToolStripMenuItem.Click += поПосещаемостиToolStripMenuItem_Click;
            // 
            // отменитьФильтрToolStripMenuItem
            // 
            отменитьФильтрToolStripMenuItem.Name = "отменитьФильтрToolStripMenuItem";
            отменитьФильтрToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.R;
            отменитьФильтрToolStripMenuItem.Size = new Size(209, 22);
            отменитьФильтрToolStripMenuItem.Text = "Отменить фильтр";
            отменитьФильтрToolStripMenuItem.Click += отменитьФильтрToolStripMenuItem_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.MistyRose;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(361, 43);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(587, 294);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellClick += dataGridView1_CellContentClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panelInput
            // 
            panelInput.BackColor = Color.MistyRose;
            panelInput.Controls.Add(label7);
            panelInput.Controls.Add(label6);
            panelInput.Controls.Add(label5);
            panelInput.Controls.Add(label4);
            panelInput.Controls.Add(label3);
            panelInput.Controls.Add(label2);
            panelInput.Controls.Add(label1);
            panelInput.Controls.Add(btnClear);
            panelInput.Controls.Add(btnUpdate);
            panelInput.Controls.Add(btnAdd);
            panelInput.Controls.Add(numGrade);
            panelInput.Controls.Add(numAttendance);
            panelInput.Controls.Add(txtParents);
            panelInput.Controls.Add(dtpBirth);
            panelInput.Controls.Add(txtClass);
            panelInput.Controls.Add(txtFIO);
            panelInput.Location = new Point(12, 43);
            panelInput.Name = "panelInput";
            panelInput.Size = new Size(331, 294);
            panelInput.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.White;
            label7.Location = new Point(268, 132);
            label7.Name = "label7";
            label7.Size = new Size(33, 15);
            label7.TabIndex = 15;
            label7.Text = "дней";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(18, 167);
            label6.Name = "label6";
            label6.Size = new Size(84, 15);
            label6.TabIndex = 14;
            label6.Text = "Успеваемость";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 132);
            label5.Name = "label5";
            label5.Size = new Size(91, 15);
            label5.TabIndex = 13;
            label5.Text = "Посещаемость";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 104);
            label4.Name = "label4";
            label4.Size = new Size(59, 15);
            label4.TabIndex = 12;
            label4.Text = "Контакты";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 80);
            label3.Name = "label3";
            label3.Size = new Size(32, 15);
            label3.TabIndex = 11;
            label3.Text = "Дата";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 51);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 10;
            label2.Text = "Класс";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 15);
            label1.Name = "label1";
            label1.Size = new Size(34, 15);
            label1.TabIndex = 9;
            label1.Text = "ФИО";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(222, 209);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(89, 47);
            btnClear.TabIndex = 8;
            btnClear.Text = "&Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(124, 209);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(89, 47);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "&Обновить";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(18, 209);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(91, 47);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "&Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // numGrade
            // 
            numGrade.Location = new Point(124, 165);
            numGrade.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            numGrade.Name = "numGrade";
            numGrade.Size = new Size(138, 23);
            numGrade.TabIndex = 5;
            // 
            // numAttendance
            // 
            numAttendance.Location = new Point(124, 130);
            numAttendance.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            numAttendance.Name = "numAttendance";
            numAttendance.Size = new Size(138, 23);
            numAttendance.TabIndex = 4;
            // 
            // txtParents
            // 
            txtParents.Location = new Point(83, 101);
            txtParents.Name = "txtParents";
            txtParents.Size = new Size(179, 23);
            txtParents.TabIndex = 3;
            // 
            // dtpBirth
            // 
            dtpBirth.Location = new Point(62, 72);
            dtpBirth.Name = "dtpBirth";
            dtpBirth.Size = new Size(200, 23);
            dtpBirth.TabIndex = 2;
            // 
            // txtClass
            // 
            txtClass.Location = new Point(62, 43);
            txtClass.Name = "txtClass";
            txtClass.Size = new Size(90, 23);
            txtClass.TabIndex = 1;
            // 
            // txtFIO
            // 
            txtFIO.Location = new Point(62, 12);
            txtFIO.Name = "txtFIO";
            txtFIO.Size = new Size(249, 23);
            txtFIO.TabIndex = 0;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.MistyRose;
            btnClose.Location = new Point(812, 353);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(136, 37);
            btnClose.TabIndex = 3;
            btnClose.Text = "&Закрыть";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(960, 393);
            Controls.Add(btnClose);
            Controls.Add(panelInput);
            Controls.Add(dataGridView1);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Школа №67";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panelInput.ResumeLayout(false);
            panelInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numGrade).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAttendance).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem создатьБДToolStripMenuItem;
        private ToolStripMenuItem открытьБДToolStripMenuItem;
        private ToolStripMenuItem сохранитьБДToolStripMenuItem;
        private ToolStripMenuItem удалитьБДToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItem;
        private ToolStripMenuItem поискФильтрToolStripMenuItem;
        private ToolStripMenuItem поискToolStripMenuItem;
        private ToolStripMenuItem сортировкаToolStripMenuItem;
        private ToolStripMenuItem фильтрToolStripMenuItem;
        private DataGridView dataGridView1;
        private Panel panelInput;
        private TextBox txtClass;
        private TextBox txtFIO;
        private DateTimePicker dtpBirth;
        private TextBox txtParents;
        private Button btnClear;
        private Button btnUpdate;
        private Button btnAdd;
        private NumericUpDown numGrade;
        private NumericUpDown numAttendance;
        private Label label1;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ToolStripMenuItem найтиToolStripMenuItem;
        private ToolStripMenuItem отменитьПоискToolStripMenuItem;
        private ToolStripMenuItem поФИОToolStripMenuItem;
        private ToolStripMenuItem поКлассуToolStripMenuItem;
        private ToolStripMenuItem поУспеваемостиToolStripMenuItem;
        private ToolStripMenuItem отменитьСортировкуToolStripMenuItem;
        private ToolStripMenuItem поКлассуToolStripMenuItem1;
        private ToolStripMenuItem поПосещаемостиToolStripMenuItem;
        private ToolStripMenuItem отменитьФильтрToolStripMenuItem;
        private Button btnClose;
        private ToolStripMenuItem экспортВPDFToolStripMenuItem;
        private Label label7;
    }
}
