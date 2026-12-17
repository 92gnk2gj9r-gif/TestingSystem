using System;
using System.Collections.Generic;

namespace TrpoLab
{
    class Person
    {
        protected string FirstName { get; set; }
        protected string MiddleName { get; set; }
        protected string LastName { get; set; }

        public Person(string lastName = "", string firstName = "", string middleName = "")
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
        }

        public string GetFIO()
        {
            return LastName + " " + FirstName + " " + MiddleName;
        }
    }

    class Subject
    {
        private string name;

        public Subject(string name = "")
        {
            this.name = name;
        }

        public string GetName()
        {
            return name;
        }
    }

    class AnswerOption
    {
        private string text;
        private bool correct;

        public AnswerOption(string text, bool correct)
        {
            if (string.IsNullOrEmpty(text))
                throw new ArgumentException("Текст варианта ответа не может быть пустым.");

            this.text = text;
            this.correct = correct;
        }

        public string GetText()
        {
            return text;
        }

        public bool IsCorrect()
        {
            return correct;
        }
    }

    class Question
    {
        public const int MinOptions = 2;

        private string text;
        private bool multiple;
        private List<AnswerOption> options;

        public Question(string text, bool multiple)
        {
            if (string.IsNullOrEmpty(text))
                throw new ArgumentException("Текст вопроса не может быть пустым.");

            this.text = text;
            this.multiple = multiple;
            options = new List<AnswerOption>();
        }

        public void AddOption(string optionText, bool correct)
        {
            options.Add(new AnswerOption(optionText, correct));
        }

        public bool IsValid()
        {
            int correctCount = 0;
            foreach (AnswerOption option in options)
            {
                if (option.IsCorrect())
                    correctCount++;
            }

            if (options.Count < MinOptions || correctCount == 0)
                return false;

            return multiple || correctCount == 1;
        }

        public bool CheckAnswer(List<int> selected)
        {
            HashSet<int> chosen = new HashSet<int>();
            foreach (int index in selected)
            {
                if (index < 1 || index > options.Count)
                    throw new ArgumentOutOfRangeException("selected", "Номер варианта ответа вне диапазона.");
                chosen.Add(index);
            }

            if (!multiple && chosen.Count > 1)
                return false;

            HashSet<int> correct = new HashSet<int>();
            for (int i = 0; i < options.Count; i++)
            {
                if (options[i].IsCorrect())
                    correct.Add(i + 1);
            }

            return chosen.SetEquals(correct);
        }

        public int GetOptionsCount()
        {
            return options.Count;
        }

        public bool IsMultiple()
        {
            return multiple;
        }

        public void Print()
        {
            Console.WriteLine(text + (multiple ? " (выберите один или несколько вариантов)" : " (выберите один вариант)"));
            for (int i = 0; i < options.Count; i++)
            {
                Console.WriteLine("  " + (i + 1) + ". " + options[i].GetText());
            }
        }
    }

    class Test
    {
        private string title;
        private string createdDate;
        private Subject subject;
        private List<Question> questions;

        public Test(string title, Subject subject)
        {
            if (string.IsNullOrEmpty(title))
                throw new ArgumentException("Название теста не может быть пустым.");
            if (subject == null)
                throw new ArgumentNullException("subject");

            this.title = title;
            this.subject = subject;
            createdDate = DateTime.Now.ToString("dd.MM.yyyy");
            questions = new List<Question>();
        }

        public void AddQuestion(Question question)
        {
            if (question == null)
                throw new ArgumentNullException("question");
            if (!question.IsValid())
                throw new ArgumentException("Вопрос заполнен некорректно.");

            questions.Add(question);
        }

        public List<Question> GetQuestions()
        {
            return questions;
        }

        public bool IsAvailable()
        {
            return questions.Count > 0;
        }

        public string GetTitle()
        {
            return title;
        }

        public string GetCreatedDate()
        {
            return createdDate;
        }

        public Subject GetSubject()
        {
            return subject;
        }
    }

    class Result
    {
        private int score;
        private string date;
        private Test test;
        private List<List<int>> answers;

        public Result(Test test, List<List<int>> answers)
        {
            if (test == null)
                throw new ArgumentNullException("test");

            this.test = test;
            this.answers = answers;
            date = DateTime.Now.ToString("dd.MM.yyyy");
            score = 0;
        }

        public void Calculate()
        {
            List<Question> questions = test.GetQuestions();
            if (answers.Count != questions.Count)
                throw new ArgumentException("Количество ответов не совпадает с количеством вопросов.");

            score = 0;
            for (int i = 0; i < questions.Count; i++)
            {
                if (questions[i].CheckAnswer(answers[i]))
                    score++;
            }
        }

        public int GetScore()
        {
            return score;
        }

        public void Print()
        {
            Console.WriteLine("Тест: " + test.GetTitle() + " (" + test.GetSubject().GetName() + ")");
            Console.WriteLine("Дата: " + date);
            Console.WriteLine("Результат: " + score + " из " + test.GetQuestions().Count);
        }
    }

    class Tutor : Person
    {
        private string position;
        private List<Test> createdTests;

        public Tutor(string lastName = "", string firstName = "", string middleName = "", string position = "")
            : base(lastName, firstName, middleName)
        {
            this.position = position;
            createdTests = new List<Test>();
        }

        public Test CreateTest(string title, Subject subject)
        {
            Test test = new Test(title, subject);
            createdTests.Add(test);
            return test;
        }

        public string About()
        {
            return GetFIO() + ", должность: " + position;
        }
    }

    class Student : Person
    {
        private string groupNumber;
        private string recordBookNumber;
        private List<Result> results;

        public Student(string lastName = "", string firstName = "", string middleName = "",
                       string groupNumber = "", string recordBookNumber = "")
            : base(lastName, firstName, middleName)
        {
            this.groupNumber = groupNumber;
            this.recordBookNumber = recordBookNumber;
            results = new List<Result>();
        }

        public List<Test> ViewTests(List<Test> allTests)
        {
            List<Test> available = new List<Test>();
            foreach (Test test in allTests)
            {
                if (test != null && test.IsAvailable())
                    available.Add(test);
            }
            return available;
        }

        public Result PassTest(Test test, List<List<int>> answers)
        {
            Result result = new Result(test, answers);
            result.Calculate();
            results.Add(result);
            return result;
        }

        public List<Result> GetResults()
        {
            return results;
        }

        public string Info()
        {
            return "группа " + groupNumber + ", зачетная книжка " + recordBookNumber;
        }
    }

    class Program
    {
        static string ReadNonEmpty(string prompt)
        {
            string value;
            do
            {
                Console.Write(prompt);
                value = Console.ReadLine() ?? "";
                if (value != null)
                    value = value.Trim();
                if (string.IsNullOrEmpty(value))
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
            }
            while (string.IsNullOrEmpty(value));
            return value;
        }

        static int ReadInt(string prompt, int min, int max)
        {
            int value = 0;
            bool correctInput = false;
            do
            {
                Console.Write(prompt);
                string line = Console.ReadLine() ?? "";
                correctInput = int.TryParse(line, out value) && value >= min && value <= max;
                if (!correctInput)
                    Console.WriteLine("Ошибка ввода! Введите число от " + min + " до " + max + ".");
            }
            while (!correctInput);
            return value;
        }

        static List<int> ReadSelection(int optionsCount, bool multiple)
        {
            List<int> selected = new List<int>();
            bool correctInput = false;
            do
            {
                Console.Write(multiple ? "Ваш ответ (номера через пробел): " : "Ваш ответ (номер варианта): ");
                string line = Console.ReadLine() ?? "";
                selected.Clear();
                correctInput = !string.IsNullOrWhiteSpace(line);
                if (correctInput)
                {
                    string[] parts = line.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string part in parts)
                    {
                        int number;
                        if (!int.TryParse(part, out number) || number < 1 || number > optionsCount || selected.Contains(number))
                        {
                            correctInput = false;
                            break;
                        }
                        selected.Add(number);
                    }
                    if (selected.Count == 0 || (!multiple && selected.Count > 1))
                        correctInput = false;
                }
                if (!correctInput)
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
            }
            while (!correctInput);
            return new List<int>(selected);
        }

        static void PrintMenu()
        {
            Console.WriteLine();
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1 - Создать тест (тьютор)");
            Console.WriteLine("2 - Добавить вопрос в тест (тьютор)");
            Console.WriteLine("3 - Просмотреть список доступных тестов (студент)");
            Console.WriteLine("4 - Пройти тест (студент)");
            Console.WriteLine("5 - Показать результаты студента");
            Console.WriteLine("6 - Выход");
            Console.Write("> ");
        }

        static byte ReadMenuItem()
        {
            byte item;
            if (!byte.TryParse(Console.ReadLine(), out item))
                return 255;
            return item;
        }

        static void PrintTests(List<Test> tests)
        {
            for (int i = 0; i < tests.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + tests[i].GetTitle() +
                                  " | предмет: " + tests[i].GetSubject().GetName() +
                                  " | вопросов: " + tests[i].GetQuestions().Count +
                                  " | создан: " + tests[i].GetCreatedDate());
            }
        }

        static void CreateTestMenu(Tutor tutor, List<Test> allTests)
        {
            string title = ReadNonEmpty("Название теста: ");
            string subjectName = ReadNonEmpty("Предмет: ");
            try
            {
                Test test = tutor.CreateTest(title, new Subject(subjectName));
                allTests.Add(test);
                Console.WriteLine("Тест создан. Добавьте в него вопросы (пункт 2).");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }

        static void AddQuestionMenu(List<Test> allTests)
        {
            if (allTests.Count == 0)
            {
                Console.WriteLine("Тестов нет. Сначала создайте тест (пункт 1).");
                return;
            }

            PrintTests(allTests);
            Test test = allTests[ReadInt("Номер теста: ", 1, allTests.Count) - 1];
            string text = ReadNonEmpty("Текст вопроса: ");
            bool multiple = ReadInt("Можно выбрать несколько вариантов? (1 - да, 2 - нет): ", 1, 2) == 1;
            int count = ReadInt("Количество вариантов ответа (от " + Question.MinOptions + " до 10): ", Question.MinOptions, 10);

            try
            {
                Question question = new Question(text, multiple);
                for (int i = 1; i <= count; i++)
                {
                    string optionText = ReadNonEmpty("Вариант " + i + ": ");
                    bool correct = ReadInt("Вариант правильный? (1 - да, 2 - нет): ", 1, 2) == 1;
                    question.AddOption(optionText, correct);
                }
                test.AddQuestion(question);
                Console.WriteLine("Вопрос добавлен.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
                Console.WriteLine("Вопрос не добавлен. Проверьте, что отмечен хотя бы один правильный вариант, а при одиночном выборе – ровно один.");
            }
        }

        static void ViewTestsMenu(Student student, List<Test> allTests)
        {
            List<Test> available = student.ViewTests(allTests);
            if (available.Count == 0)
            {
                Console.WriteLine("Доступных тестов нет.");
                return;
            }

            Console.WriteLine("Доступные тесты:");
            PrintTests(available);
        }

        static void PassTestMenu(Student student, List<Test> allTests)
        {
            List<Test> available = student.ViewTests(allTests);
            if (available.Count == 0)
            {
                Console.WriteLine("Доступных тестов нет.");
                return;
            }

            Console.WriteLine("Доступные тесты:");
            PrintTests(available);
            Test test = available[ReadInt("Номер теста: ", 1, available.Count) - 1];

            List<Question> questions = test.GetQuestions();
            List<List<int>> answers = new List<List<int>>();
            for (int i = 0; i < questions.Count; i++)
            {
                Console.WriteLine();
                Console.WriteLine("Вопрос " + (i + 1) + " из " + questions.Count);
                questions[i].Print();
                answers.Add(ReadSelection(questions[i].GetOptionsCount(), questions[i].IsMultiple()));
            }

            Result result = student.PassTest(test, answers);
            Console.WriteLine();
            result.Print();
        }

        static void ShowResultsMenu(Student student)
        {
            List<Result> results = student.GetResults();
            if (results.Count == 0)
            {
                Console.WriteLine("Результатов пока нет.");
                return;
            }

            for (int i = 0; i < results.Count; i++)
            {
                Console.WriteLine("Результат " + (i + 1) + ":");
                results[i].Print();
                Console.WriteLine();
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Система «Тестирование»");

            Console.WriteLine("Данные тьютора:");
            string tutorLast = ReadNonEmpty("Фамилия: ");
            string tutorFirst = ReadNonEmpty("Имя: ");
            string tutorMiddle = ReadNonEmpty("Отчество: ");
            string tutorPosition = ReadNonEmpty("Должность: ");
            Tutor tutor = new Tutor(tutorLast, tutorFirst, tutorMiddle, tutorPosition);

            Console.WriteLine("Данные студента:");
            string studentLast = ReadNonEmpty("Фамилия: ");
            string studentFirst = ReadNonEmpty("Имя: ");
            string studentMiddle = ReadNonEmpty("Отчество: ");
            string studentGroup = ReadNonEmpty("Номер группы: ");
            string studentBook = ReadNonEmpty("Номер зачетной книжки: ");
            Student student = new Student(studentLast, studentFirst, studentMiddle, studentGroup, studentBook);

            List<Test> allTests = new List<Test>();

            byte selectItem = 0;
            while (selectItem != 6)
            {
                switch (selectItem)
                {
                    case 0:
                        PrintMenu();
                        selectItem = ReadMenuItem();
                        break;
                    case 1:
                        CreateTestMenu(tutor, allTests);
                        selectItem = 0;
                        break;
                    case 2:
                        AddQuestionMenu(allTests);
                        selectItem = 0;
                        break;
                    case 3:
                        ViewTestsMenu(student, allTests);
                        selectItem = 0;
                        break;
                    case 4:
                        PassTestMenu(student, allTests);
                        selectItem = 0;
                        break;
                    case 5:
                        ShowResultsMenu(student);
                        selectItem = 0;
                        break;
                    default:
                        Console.WriteLine("Такого пункта меню нет. Повторите выбор.");
                        selectItem = 0;
                        break;
                }
            }

            Console.WriteLine("Работа программы завершена.");
        }
    }
}
