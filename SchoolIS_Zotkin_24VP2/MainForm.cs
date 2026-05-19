using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing.Printing;

namespace SchoolIS_Zotkin_24VP2
{
    /// <summary>
    /// Класс главной формы приложения.
    /// Обрабатывает события кнопок, меню и таблицы.
    /// </summary>
    public partial class MainForm : Form
    {
        // Поле для хранения экземпляра базы данных
        private SchoolDatabase db;

        // Индекс выбранной строки в таблице (-1 означает "ничего не выбрано")
        private int selectedIndex = -1;

        // Документ для печати отчётов
        private PrintDocument printDocument;

        /// <summary>
        /// Конструктор главной формы.
        /// Инициализирует компоненты, подписывает события печати, создаёт БД и настраивает таблицу.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            // Инициализация документа печати и подписка на событие рисования страницы
            printDocument = new PrintDocument();
            printDocument.PrintPage += printDoc_PrintPage;

            // Создание экземпляра базы данных
            db = new SchoolDatabase();

            // Настройка внешнего вида таблицы
            InitializeGrid();

            // Очистка полей ввода
            ClearInputs();
        }

        /// <summary>
        /// Настройка таблицы DataGridView: создание колонок, режимы отображения.
        /// </summary>
        private void InitializeGrid()
        {
            // Очистка существующих колонок
            dataGridView1.Columns.Clear();

            // Создание колонок таблицы
            dataGridView1.Columns.Add("FIO", "ФИО");
            dataGridView1.Columns.Add("Class", "Класс");
            dataGridView1.Columns.Add("Birth", "Дата рождения");
            dataGridView1.Columns.Add("Parents", "Контакты");
            dataGridView1.Columns.Add("Attendance", "Посещаемость");
            dataGridView1.Columns.Add("Grade", "Успеваемость");

            // Настройка внешнего вида таблицы
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;      // Запрет ручного добавления строк
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Выделение всей строки
        }

        /// <summary>
        /// Обновление таблицы на основе текущих данных из базы (с учётом фильтрации).
        /// </summary>
        private void RefreshGrid()
        {
            // Очистка всех строк таблицы
            dataGridView1.Rows.Clear();

            // Цикл по списку учеников, полученному из базы данных
            foreach (var s in db.GetDisplayList())
            {
                // Добавление строки с данными ученика
                dataGridView1.Rows.Add(
                    s.FullName,
                    s.ClassRoom,
                    s.BirthDate.ToShortDateString(),
                    s.ParentContacts,
                    s.AttendanceDays,
                    s.AverageGrade
                );
            }
        }

        /// <summary>
        /// Очистка полей ввода и сброс выбранного индекса.
        /// </summary>
        private void ClearInputs()
        {
            txtFIO.Clear();
            txtClass.Clear();
            txtParents.Clear();

            numAttendance.Value = 0;
            numGrade.Value = 0;
            dtpBirth.Value = DateTime.Now;
            selectedIndex = -1; // Сброс индекса выбранной записи
        }

        /// <summary>
        /// Формирование объекта Student из данных, введённых пользователем в поля формы.
        /// </summary>
        /// <returns>Объект Student с данными из полей ввода</returns>
        private Student GetStudentFromInputs()
        {
            return new Student(
                txtFIO.Text.Trim(),
                txtClass.Text.Trim().ToUpper(), // Приведение класса к верхнему регистру
                dtpBirth.Value,
                txtParents.Text.Trim(),
                (int)numAttendance.Value,
                (double)numGrade.Value
            );
        }

        /// <summary>
        /// Заполнение полей ввода данными из выбранной строки таблицы.
        /// </summary>
        /// <param name="index">Индекс выбранной строки</param>
        private void FillInputsFromRow(int index)
        {
            // Получение актуального списка учеников (с учётом фильтра)
            var list = db.GetDisplayList();

            // Проверка корректности индекса
            if (index < 0 || index >= list.Count) return;

            var s = list[index];

            // Заполнение полей формы
            txtFIO.Text = s.FullName;
            txtClass.Text = s.ClassRoom;
            dtpBirth.Value = s.BirthDate;
            txtParents.Text = s.ParentContacts;
            numAttendance.Value = s.AttendanceDays;
            numGrade.Value = (decimal)s.AverageGrade;
        }

        /// <summary>
        /// Проверка корректности введённого класса по формату.
        /// </summary>
        /// <returns>true - если класс корректен, false - в противном случае</returns>
        private bool ValidateClassInput()
        {
            if (!SchoolDatabase.IsValidClass(txtClass.Text.Trim()))
            {
                // Вывод сообщения об ошибке
                MessageBox.Show(
                    "Неверный формат класса!\nИспользуйте формат: 1-11 + опционально буква (пример: 9А, 10, 11Б)",
                    "Ошибка валидации",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtClass.Focus(); // Установка фокуса на поле класса
                return false;
            }
            return true;
        }

        /// <summary>
        /// Проверка корректности введённого номера телефона
        /// </summary>
        private bool ValidatePhoneInput()
        {
            string phone = txtParents.Text.Trim();

            if (string.IsNullOrWhiteSpace(phone))
            {
                // Если поле пустое, это допустимо (необязательное поле)
                return true;
            }

            if (!Student.IsValidRussianPhone(phone))
            {
                MessageBox.Show(
                    "Неверный формат номера телефона!\n\n" +
                    "Допустимые форматы:\n" +
                    "- 89123456789\n" +
                    "- 9123456789\n" +
                    "- +79123456789\n" +
                    "- 8 (912) 345-67-89\n" +
                    "- +7 (912) 345-67-89",
                    "Ошибка валидации",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtParents.Focus();
                return false;
            }

            // Автоматическое форматирование номера
            txtParents.Text = Student.FormatRussianPhone(phone);
            return true;
        }

        //
        // ОБРАБОТЧИКИ КНОПОК (ДОБАВЛЕНИЕ, ИЗМЕНЕНИЕ, УДАЛЕНИЕ)
        //

        /// <summary>
        /// Обработчик нажатия кнопки "Добавить".
        /// Добавляет нового ученика в базу данных.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Проверка: ФИО не должно быть пустым
            if (string.IsNullOrWhiteSpace(txtFIO.Text))
            {
                MessageBox.Show("Введите ФИО ученика!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка формата класса
            if (!ValidateClassInput()) return;

            // Проверка формата телефона
            if (!ValidatePhoneInput()) return;

            try
            {
                // Добавление ученика в БД
                db.AddStudent(GetStudentFromInputs());
                RefreshGrid();   // Обновление таблицы
                ClearInputs();   // Очистка формы
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Изменить".
        /// Обновляет данные выбранного ученика.
        /// </summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Проверка: выбрана ли запись
            if (selectedIndex == -1)
            {
                MessageBox.Show("Сначала выберите запись в таблице!", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка: ФИО не пустое
            if (string.IsNullOrWhiteSpace(txtFIO.Text))
            {
                MessageBox.Show("ФИО не может быть пустым!", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка формата класса
            if (!ValidateClassInput()) return;

            // Проверка формата телефона
            if (!ValidatePhoneInput()) return;

            try
            {
                // Обновление записи в БД
                db.UpdateStudent(selectedIndex, GetStudentFromInputs());
                RefreshGrid();   // Обновление таблицы
                ClearInputs();   // Очистка формы
                MessageBox.Show("Запись обновлена!", "Успех",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Удалить".
        /// Удаляет выбранного ученика после подтверждения.
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Проверка: выбрана ли запись
            if (selectedIndex == -1)
            {
                MessageBox.Show("Выберите запись для удаления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Диалог подтверждения удаления
            if (MessageBox.Show("Удалить запись?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                db.RemoveStudent(selectedIndex); // Удаление из БД
                RefreshGrid();   // Обновление таблицы
                ClearInputs();   // Очистка формы
            }
        }

        //
        // ПОИСК И ОТОБРАЖЕНИЕ РЕЗУЛЬТАТОВ
        //

        /// <summary>
        /// Обработчик пункта меню "Найти". Открывает диалог ввода поискового запроса.
        /// </summary>
        private void найтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Ввод текста для поиска через диалоговое окно
            string text = Microsoft.VisualBasic.Interaction.InputBox("Введите текст для поиска (ФИО или класс):", "Поиск", "");

            if (!string.IsNullOrWhiteSpace(text))
            {
                var result = db.Search(text); // Поиск в БД
                ShowResults(result);          // Отображение результатов
            }
        }

        /// <summary>
        /// Отображение результатов поиска в таблице.
        /// </summary>
        /// <param name="results">Список учеников, найденных по запросу</param>
        private void ShowResults(System.Collections.Generic.List<Student> results)
        {
            dataGridView1.Rows.Clear(); // Очистка таблицы

            // Цикл по результатам поиска
            foreach (var s in results)
            {
                dataGridView1.Rows.Add(s.FullName, s.ClassRoom, s.BirthDate.ToShortDateString(),
                                       s.ParentContacts, s.AttendanceDays, s.AverageGrade);
            }
        }

        /// <summary>
        /// Обработчик пункта меню "Отменить поиск". Возвращает полный список учеников.
        /// </summary>
        private void отменитьПоискToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RefreshGrid(); // Обновление таблицы без фильтрации
        }

        /// <summary>
        /// Обработчик клика по ячейке таблицы. Запоминает выбранный индекс и заполняет поля формы.
        /// </summary>
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedIndex = e.RowIndex;          // Сохранение индекса выбранной строки
                FillInputsFromRow(selectedIndex);    // Заполнение полей формы
            }
        }

        //
        // ОБРАБОТЧИКИ МЕНЮ "ФАЙЛ"
        //

        /// <summary>
        /// Создание новой базы данных (очистка текущей).
        /// </summary>
        private void создатьБДToolStripMenuItem_Click(object sender, EventArgs e)
        {
            db.CreateDatabase();
            RefreshGrid();
            MessageBox.Show("Новая база данных создана.");
        }

        /// <summary>
        /// Сохранение базы данных в JSON-файл.
        /// </summary>
        private void сохранитьБДToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "JSON Files|*.json",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                db.SaveToFile(sfd.FileName);
                MessageBox.Show($"База сохранена в:\n{sfd.FileName}");
            }
        }

        /// <summary>
        /// Загрузка базы данных из JSON-файла.
        /// </summary>
        private void открытьБДToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "JSON Files|*.json",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                db.LoadFromFile(ofd.FileName);
                RefreshGrid();
                MessageBox.Show("База загружена.");
            }
        }

        /// <summary>
        /// Удаление файла базы данных с диска.
        /// </summary>
        private void удалитьБДToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Удалить файл БД?", "Вопрос", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                db.DeleteDatabaseFile();
                RefreshGrid();
            }
        }

        /// <summary>
        /// Экспорт данных в PDF (через печать с выбором принтера Microsoft Print to PDF).
        /// </summary>
        private void экспортВPDFToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            // Проверка наличия данных
            if (db.GetDisplayList().Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта!", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Настройка диалога печати
            PrintDialog printDialog = new PrintDialog
            {
                Document = printDocument,
                UseEXDialog = true
            };

            // Установка принтера по умолчанию - Microsoft Print to PDF
            printDialog.PrinterSettings.PrinterName = "Microsoft Print to PDF";

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    printDocument.Print();
                    MessageBox.Show("Отчёт успешно создан!\n\nЕсли выбран принтер 'Microsoft Print to PDF', " +
                                  "вам будет предложено указать место сохранения файла.",
                                  "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка печати: {ex.Message}", "Ошибка",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Обработчик события печати. Формирует графическое представление отчёта на странице.
        /// </summary>
        private void printDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Получение данных для печати с учётом текущего фильтра
            var students = db.GetDisplayList();

            // Базовые отступы и высота строки
            int yOffset = 50;
            int xOffset = 50;
            int rowHeight = 30;

            // Использование системных шрифтов через using для автоматического освобождения ресурсов
            using (Font headerFont = new Font(FontFamily.GenericSansSerif, 8, FontStyle.Bold))
            using (Font dataFont = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Regular))
            using (Font italicFont = new Font(FontFamily.GenericSansSerif, 8, FontStyle.Italic))
            {
                // --- Заголовок отчёта ---
                e.Graphics.DrawString("ОТЧЁТ ПО УЧЕНИКАМ", headerFont, Brushes.Black, xOffset, yOffset);
                yOffset += 40;

                // --- Информационная строка ---
                e.Graphics.DrawString($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}",
                                     dataFont, Brushes.Gray, xOffset, yOffset);
                yOffset += 30;
                e.Graphics.DrawString($"Всего учеников: {students.Count}",
                                     dataFont, Brushes.Gray, xOffset, yOffset);
                yOffset += 50;

                // --- Шапка таблицы ---
                string[] headers = { "№", "ФИО", "Класс", "Дата рождения", "Контакты", "Посещаемость", "Успеваемость" };
                int[] colWidths = { 40, 200, 60, 100, 150, 100, 100 };

                int x = xOffset;

                // Цикл отрисовки заголовков колонок
                foreach (string header in headers)
                {
                    int idx = Array.IndexOf(headers, header);
                    e.Graphics.FillRectangle(Brushes.LightGray, x, yOffset, colWidths[idx], rowHeight);
                    e.Graphics.DrawString(header, headerFont, Brushes.Black, x + 5, yOffset + 7);
                    x += colWidths[idx];
                }
                yOffset += rowHeight;

                // --- Данные таблицы (построчный вывод) ---
                int rowNum = 1;
                foreach (var s in students)
                {
                    x = xOffset;
                    string[] rowData = {
                rowNum.ToString(),
                s.FullName,
                s.ClassRoom,
                s.BirthDate.ToShortDateString(),
                s.ParentContacts,
                s.AttendanceDays.ToString(),
                s.AverageGrade.ToString("F2")
            };

                    // Цикл отрисовки ячеек строки
                    for (int i = 0; i < rowData.Length; i++)
                    {
                        e.Graphics.DrawRectangle(Pens.Black, x, yOffset, colWidths[i], rowHeight);
                        e.Graphics.DrawString(rowData[i], dataFont, Brushes.Black, x + 5, yOffset + 7);
                        x += colWidths[i];
                    }

                    yOffset += rowHeight;
                    rowNum++;

                    // Проверка: не вышли ли за пределы страницы
                    if (yOffset > e.PageBounds.Height - 100)
                    {
                        e.HasMorePages = true; // Требуется ещё одна страница
                        return;
                    }
                }

                // --- Подвал отчёта ---
                yOffset += 20;
                e.Graphics.DrawString("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━",
                                     dataFont, Brushes.Gray, xOffset, yOffset);
                yOffset += 25;
                e.Graphics.DrawString($"Отчёт сформирован в системе SchoolISZotkin",
                                     italicFont, Brushes.Gray, xOffset, yOffset);
            }
        }

        /// <summary>
        /// Выход из приложения.
        /// </summary>
        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //
        // ОБРАБОТЧИКИ МЕНЮ "СОРТИРОВКА"
        //

        private void поФИОToolStripMenuItem_Click(object sender, EventArgs e)
        {
            db.SortByName();
            RefreshGrid();
        }

        private void поКлассуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            db.SortByClass();
            RefreshGrid();
        }

        private void поУспеваемостиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            db.SortByGrade();
            RefreshGrid();
        }

        private void отменитьСортировкуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        //
        // ОБРАБОТЧИКИ МЕНЮ "ФИЛЬТР"
        //

        private void поКлассуToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string className = Microsoft.VisualBasic.Interaction.InputBox("Введите класс (пример: 9А, 10, 11Б):", "Фильтр", "");
            if (!string.IsNullOrWhiteSpace(className))
            {
                try
                {
                    db.ApplyClassFilter(className);
                    RefreshGrid();
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка фильтра", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void поПосещаемостиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox("Минимальная посещаемость (дни):", "Фильтр", "");
            if (int.TryParse(input, out int minDays) && minDays >= 0)
            {
                db.ApplyAttendanceFilter(minDays);
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Введите корректное число дней!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void отменитьФильтрToolStripMenuItem_Click(object sender, EventArgs e)
        {
            db.ClearFilter();
            RefreshGrid();
            MessageBox.Show("Фильтр снят.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}