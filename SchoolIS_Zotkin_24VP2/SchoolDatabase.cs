using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SchoolIS_Zotkin_24VP2
{
    /// <summary>
    /// Класс, управляющий хранением и обработкой данных об учениках.
    /// </summary>
    public class SchoolDatabase
    {
        // Основной список всех учеников
        public List<Student> Students { get; set; }

        // Путь к текущему файлу базы данных
        private string currentFilePath;

        // Представление с учётом фильтра (если null - фильтр не активен)
        private List<Student> filteredView = null;

        /// <summary>
        /// Конструктор. Инициализирует пустой список учеников.
        /// </summary>
        public SchoolDatabase()
        {
            Students = new List<Student>();
            currentFilePath = "";
        }

        /// <summary>
        /// Проверка корректности формата класса.
        /// Допустимые форматы: 1-11, опционально буква А-Я или A-Z (например: 9А, 10, 11Б).
        /// Также поддерживает поиск по номеру класса без буквы.
        /// </summary>
        /// <param name="className">Строка с названием класса</param>
        /// <returns>true - класс корректен, false - не корректен</returns>
        public static bool IsValidClass(string className)
        {
            if (string.IsNullOrWhiteSpace(className)) return false;
            className = className.Trim().ToUpper();

            // Регулярное выражение для проверки формата класса
            // Допускает: 1-11, 1А-11Я, а также просто номер (1-11)
            return Regex.IsMatch(className, @"^(?:[1-9]|10|11)(?:[А-ЯЁA-Z])?$");
        }

        /// <summary>
        /// Получение номера класса (числовая часть)
        /// </summary>
        public static int GetClassNumber(string className)
        {
            if (string.IsNullOrWhiteSpace(className)) return 0;
            var match = Regex.Match(className.Trim().ToUpper(), @"^(\d+)");
            return match.Success ? int.Parse(match.Groups[1].Value) : 0;
        }

        /// <summary>
        /// Сравнение двух классов для сортировки.
        /// Сначала по номеру класса (число), затем по букве.
        /// </summary>
        /// <param name="a">Первый класс</param>
        /// <param name="b">Второй класс</param>
        /// <returns>Результат сравнения: -1, 0 или 1</returns>
        private int CompareClasses(string a, string b)
        {
            // Извлечение номера класса (числовая часть)
            var numA = int.Parse(Regex.Match(a.ToUpper(), @"^\d+").Value);
            var numB = int.Parse(Regex.Match(b.ToUpper(), @"^\d+").Value);

            // Сравнение по номеру класса
            if (numA != numB) return numA.CompareTo(numB);

            // Извлечение буквенной части
            var letterA = Regex.Match(a.ToUpper(), @"[А-ЯЁA-Z]$").Value;
            var letterB = Regex.Match(b.ToUpper(), @"[А-ЯЁA-Z]$").Value;

            // Сравнение по букве
            return string.Compare(letterA, letterB, StringComparison.Ordinal);
        }

        /// <summary>
        /// Создание новой (пустой) базы данных.
        /// </summary>
        public void CreateDatabase()
        {
            Students.Clear();      // Очистка списка
            filteredView = null;   // Сброс фильтра
            currentFilePath = "";  // Сброс пути к файлу
        }

        /// <summary>
        /// Сохранение базы данных в JSON-файл.
        /// </summary>
        /// <param name="path">Путь к файлу для сохранения</param>
        public void SaveToFile(string path)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(Students, options);
                File.WriteAllText(path, json);
                currentFilePath = path; // Запоминаем путь к файлу
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка сохранения: " + ex.Message);
            }
        }

        /// <summary>
        /// Загрузка базы данных из JSON-файла.
        /// </summary>
        /// <param name="path">Путь к файлу для загрузки</param>
        public void LoadFromFile(string path)
        {
            try
            {
                string json = File.ReadAllText(path);
                Students = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
                filteredView = null;    // Сброс фильтра при загрузке
                currentFilePath = path; // Запоминаем путь к файлу
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка загрузки: " + ex.Message);
            }
        }

        /// <summary>
        /// Удаление файла базы данных с диска.
        /// </summary>
        public void DeleteDatabaseFile()
        {
            if (!string.IsNullOrEmpty(currentFilePath) && File.Exists(currentFilePath))
            {
                File.Delete(currentFilePath);   // Удаление файла
                Students.Clear();               // Очистка списка
                filteredView = null;            // Сброс фильтра
                currentFilePath = "";           // Сброс пути
            }
        }

        /// <summary>
        /// Добавление нового ученика в базу данных.
        /// </summary>
        /// <param name="student">Объект ученика</param>
        public void AddStudent(Student student)
        {
            // Валидация формата класса перед добавлением
            if (!IsValidClass(student.ClassRoom))
                throw new ArgumentException("Неверный формат класса! Пример: 9А, 10, 11Б");

            Students.Add(student);
            filteredView = null; // Сброс фильтра при изменении данных
        }

        /// <summary>
        /// Удаление ученика по индексу.
        /// </summary>
        /// <param name="index">Индекс в основном списке</param>
        public void RemoveStudent(int index)
        {
            if (index >= 0 && index < Students.Count)
            {
                Students.RemoveAt(index);
                filteredView = null; // Сброс фильтра
            }
        }

        /// <summary>
        /// Обновление данных ученика по индексу.
        /// </summary>
        /// <param name="index">Индекс в основном списке</param>
        /// <param name="updatedStudent">Объект с обновлёнными данными</param>
        public void UpdateStudent(int index, Student updatedStudent)
        {
            if (index >= 0 && index < Students.Count)
            {
                // Валидация нового формата класса
                if (!IsValidClass(updatedStudent.ClassRoom))
                    throw new ArgumentException("Неверный формат класса! Пример: 9А, 10, 11Б");

                Students[index] = updatedStudent;
                filteredView = null; // Сброс фильтра
            }
        }

        /// <summary>
        /// Поиск учеников по подстроке в ФИО или классе.
        /// </summary>
        /// <param name="text">Поисковый запрос</param>
        /// <returns>Список учеников, удовлетворяющих поиску</returns>
        public List<Student> Search(string text)
        {
            // Поиск ведётся либо по основному списку, либо по отфильтрованному
            var source = filteredView ?? Students;
            return source.Where(s =>
                s.FullName.ToLower().Contains(text.ToLower()) ||
                s.ClassRoom.ToLower().Contains(text.ToLower())
            ).ToList();
        }

        /// <summary>
        /// Применение фильтра по классу (поддерживает поиск по номеру класса)
        /// </summary>
        /// <param name="className">Название класса для фильтрации</param>
        public void ApplyClassFilter(string className)
        {
            if (string.IsNullOrWhiteSpace(className))
                throw new ArgumentException("Название класса не может быть пустым!");

            className = className.Trim().ToUpper();

            // Проверяем, является ли введённое значение просто номером класса
            if (Regex.IsMatch(className, @"^(?:[1-9]|10|11)$"))
            {
                // Если ввели только номер (например "9"), показываем все классы с этим номером
                int classNumber = int.Parse(className);
                filteredView = Students.Where(s =>
                    GetClassNumber(s.ClassRoom) == classNumber
                ).ToList();
            }
            else
            {
                // Полная проверка формата класса с буквой
                if (!IsValidClass(className))
                    throw new ArgumentException("Неверный формат класса! Пример: 9А, 10, 11Б");

                filteredView = Students.Where(s =>
                    s.ClassRoom.Equals(className, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }
        }

        /// <summary>
        /// Применение фильтра по минимальной посещаемости.
        /// </summary>
        /// <param name="minDays">Минимальное количество дней посещения</param>
        public void ApplyAttendanceFilter(int minDays)
        {
            filteredView = Students.Where(s => s.AttendanceDays >= minDays).ToList();
        }

        /// <summary>
        /// Сброс текущего фильтра.
        /// </summary>
        public void ClearFilter()
        {
            filteredView = null;
        }

        /// <summary>
        /// Получение списка для отображения (с учётом фильтра).
        /// </summary>
        /// <returns>Список учеников с учётом активного фильтра</returns>
        public List<Student> GetDisplayList()
        {
            return filteredView ?? Students;
        }

        /// <summary>
        /// Сортировка по классу.
        /// </summary>
        /// <param name="ascending">true - по возрастанию, false - по убыванию</param>
        public void SortByClass(bool ascending = true)
        {
            var source = filteredView ?? Students;
            var sorted = source.ToList();

            // Использование собственного компаратора CompareClasses
            sorted.Sort((a, b) => CompareClasses(a.ClassRoom, b.ClassRoom));

            // Применение сортировки к нужному представлению
            if (filteredView != null)
                filteredView = sorted;
            else
                Students = sorted;
        }

        /// <summary>
        /// Сортировка по успеваемости (среднему баллу).
        /// </summary>
        /// <param name="ascending">true - по возрастанию, false - по убыванию</param>
        public void SortByGrade()
        {
            var source = filteredView ?? Students;
            var sorted = source.OrderBy(s => s.AverageGrade).ToList();

            if (filteredView != null)
                filteredView = sorted;
            else
                Students = sorted;
        }

        /// <summary>
        /// Сортировка по ФИО.
        /// </summary>
        /// <param name="ascending">true - по возрастанию (А-Я), false - по убыванию (Я-А)</param>
        public void SortByName()
        {
            var source = filteredView ?? Students;
            var sorted = source.OrderBy(s => s.FullName).ToList();

            if (filteredView != null)
                filteredView = sorted;
            else
                Students = sorted;
        }
    }
}