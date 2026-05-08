using System;
using System.Collections.Generic;

namespace pr16_2_v8_Laptev
{
    public class Students
    {
        public string Name { get; set; }
        public string Specialty { get; set; }
        public DateTime AddedDate { get; set; }
        public DateTime Deadline { get; set; }
        public Dictionary<string, string> SubjectGrades { get; set; }

        public Students()
        {
            SubjectGrades = new Dictionary<string, string>();
        }

        public override string ToString()
        {
            string grades = "";
            if (SubjectGrades.Count == 0)
            {
                grades = "нет оценок";
            }
            else
            {
                foreach (var pair in SubjectGrades)
                {
                    grades += pair.Key + "=" + pair.Value + " ";
                }
            }

            string spec = "";
            if (string.IsNullOrEmpty(Specialty))
            {
                spec = "—";
            }
            else
            {
                spec = Specialty;
            }

            string result = Name +
                            " специальность: " + spec +
                            " добавлен: " + AddedDate.ToString("dd.MM.yyyy") +
                            " дедлайн: " + Deadline.ToString("dd.MM.yyyy") +
                            "\nоценки: " + grades;
            return result;
        }
    }
}