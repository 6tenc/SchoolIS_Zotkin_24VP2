using System;
using System.Text.RegularExpressions;

namespace SchoolIS_Zotkin_24VP2
{
    /// <summary>
    /// Класс, представляющий ученика школы.
    /// Содержит все необходимые атрибуты: ФИО, класс, дату рождения,
    /// контакты родителей, посещаемость и успеваемость.
    /// </summary>
    public class Student
    {
        //
        // ПОЛЯ КЛАССА
        //

        /// <summary>ФИО ученика (Фамилия Имя Отчество)</summary>
        public string FullName { get; set; }

        /// <summary>Номер и буква класса (например: 9А, 10, 11Б)</summary>
        public string ClassRoom { get; set; }

        /// <summary>Дата рождения ученика</summary>
        public DateTime BirthDate { get; set; }

        /// <summary>Контактная информация родителей (телефон, адрес)</summary>
        public string ParentContacts { get; set; }

        /// <summary>Количество дней посещения (за период)</summary>
        public int AttendanceDays { get; set; }

        /// <summary>Средний балл успеваемости</summary>
        public double AverageGrade { get; set; }


        /// <summary>
        /// Конструктор с параметрами для создания полного объекта Student.
        /// </summary>
        /// <param name="fullName">ФИО ученика</param>
        /// <param name="classRoom">Класс</param>
        /// <param name="birthDate">Дата рождения</param>
        /// <param name="parentContacts">Контакты родителей</param>
        /// <param name="attendanceDays">Посещаемость (дни)</param>
        /// <param name="averageGrade">Средний балл</param>
        public Student(string fullName, string classRoom, DateTime birthDate,
                       string parentContacts, int attendanceDays, double averageGrade)
        {
            FullName = fullName;
            ClassRoom = classRoom;
            BirthDate = birthDate;
            ParentContacts = parentContacts;
            AttendanceDays = attendanceDays;
            AverageGrade = averageGrade;
        }

        /// <summary>
        /// Пустой конструктор (необходим для JSON-сериализации/десериализации).
        /// </summary>
        public Student() { }

        /// <summary>
        /// Проверка корректности российского номера телефона
        /// </summary>
        /// <param name="phone">Номер телефона</param>
        /// <returns>true - номер корректен, false - не корректен</returns>
        public static bool IsValidRussianPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;

            // Удаляем все пробелы, дефисы, скобки и другие разделители
            string cleaned = Regex.Replace(phone, @"[\s\-\(\)\+]", "");

            // Регулярное выражение для российских номеров:
            // 1. 11 цифр (начиная с 7 или 8)
            // 2. Или 10 цифр (начиная с 9)
            return Regex.IsMatch(cleaned, @"^(7|8)?\d{10}$");
        }

        /// <summary>
        /// Форматирование номера телефона в читаемый вид
        /// </summary>
        public static string FormatRussianPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return phone;

            string cleaned = Regex.Replace(phone, @"[\s\-\(\)\+]", "");

            if (Regex.IsMatch(cleaned, @"^(\+?7|8)?\d{10}$"))
            {
                // Извлекаем последние 10 цифр
                string numbers = cleaned.Length == 11 ? cleaned.Substring(1) : cleaned;
                if (numbers.Length == 10)
                {
                    return $"+7 ({numbers.Substring(0, 3)}) {numbers.Substring(3, 3)}-{numbers.Substring(6, 2)}-{numbers.Substring(8, 2)}";
                }
            }
            return phone;
        }
    }
}