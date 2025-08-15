using System;
using System.Collections.Generic;
using task5;

namespace task5
{
    /// <summary>
    /// Base class for all types of questions.
    /// </summary>
    class Question
    {
        /// <summary>
        /// The header or title of the question.
        /// </summary>
        public string Header { get; set; }

        /// <summary>
        /// The mark value of the question.
        /// </summary>
        public int Mark { get; set; }

        /// <summary>
        /// The main text/body of the question.
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// The correct answer for the question.
        /// </summary>
        public string Answer { get; set; }

        /// <summary>
        /// The difficulty level of the question.
        /// </summary>
        public string Difficulty { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Question"/> class.
        /// </summary>
        public Question(string header, int mark, string body, string answer, string difficulty)
        {
            Header = header;
            Mark = mark;
            Body = body;
            Answer = answer;
            Difficulty = difficulty;
        }

        /// <summary>
        /// Displays the question on the console.
        /// </summary>
        public virtual void AskQuestion()
        {
            Console.WriteLine($"{Header} ({Mark} mark) - dificulty: {Difficulty}");
            Console.WriteLine(Body);
        }
    }

    /// <summary>
    /// Represents a True/False type question.
    /// </summary>
    class TfQuestion : Question
    {
        public TfQuestion(string header, int mark, string body, string answer, string difficulty)
            : base(header, mark, body, answer, difficulty) { }

        /// <inheritdoc/>
        public override void AskQuestion()
        {
            base.AskQuestion();
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");
        }
    }

    /// <summary>
    /// Represents a single-choice question.
    /// </summary>
    class CQ : Question
    {
        public string Choice1 { get; set; }
        public string Choice2 { get; set; }
        public string Choice3 { get; set; }
        public string Choice4 { get; set; }

        public CQ(string header, int mark, string body, string answer, string difficulty,
                  string choice1, string choice2, string choice3, string choice4)
            : base(header, mark, body, answer, difficulty)
        {
            Choice1 = choice1;
            Choice2 = choice2;
            Choice3 = choice3;
            Choice4 = choice4;
        }

        /// <inheritdoc/>
        public override void AskQuestion()
        {
            base.AskQuestion();
            Console.WriteLine($"1. {Choice1}");
            Console.WriteLine($"2. {Choice2}");
            Console.WriteLine($"3. {Choice3}");
            Console.WriteLine($"4. {Choice4}");
        }
    }

    /// <summary>
    /// Represents a multiple-choice question with two correct answers.
    /// </summary>
    class MCQ : Question
    {
        public string Choice1 { get; set; }
        public string Choice2 { get; set; }
        public string Choice3 { get; set; }
        public string Choice4 { get; set; }

        public MCQ(string header, int mark, string body, string answer, string difficulty, string choice1, string choice2, string choice3, string choice4)
       : base(header, mark, body, answer, difficulty)
        {
            Choice1 = choice1;
            Choice2 = choice2;
            Choice3 = choice3;
            Choice4 = choice4;
        }

        /// <inheritdoc/>
        public override void AskQuestion()
        {
            base.AskQuestion();
            Console.WriteLine($"1. {Choice1}");
            Console.WriteLine($"2. {Choice2}");
            Console.WriteLine($"3. {Choice3}");
            Console.WriteLine($"4. {Choice4}");
            Console.WriteLine("Choose two answers (separate with comma, ex. 1,3):");
        }
    }
}

internal class Program
{
    /// <summary>
    /// Holds all added questions.
    /// </summary>
    static List<Question> questionList = new List<Question>();

    /// <summary>
    /// Entry point of the program.
    /// </summary>
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n1. add question(doctor)");
            Console.WriteLine("2. take practical quiz(student)");
            Console.WriteLine("3. take final exam(student)");
            Console.WriteLine("4. exit");
            Console.Write("choose option: ");
            int option = Convert.ToInt32(Console.ReadLine());

            if (option == 1)
            {
                AddQuestion();
            }
            else if (option == 2)
            {
                PracticalQuiz();
            }
            else if (option == 3)
            {
                FinalExam();
            }
            else if (option == 4)
            {
                break;
            }
            else
            {
                Console.WriteLine("invalid choice.");
            }
        }
    }

    /// <summary>
    /// Adds a new question to the list.
    /// </summary>
    static void AddQuestion()
    {
        string difficulty;
        int type;
        string header;
        int mark;
        string body;
        string answer;
        Question newQuestion = null;

        Console.WriteLine("enter type (1=true/false, 2=CQ, 3=MCQ):");
        type = Convert.ToInt32(Console.ReadLine());

        if (type == 1)
        {
            Console.WriteLine("enter difficulty (1->easy, 2->medium, 3->hard)");
            difficulty = Console.ReadLine();

            Console.WriteLine("enter question header:");
            header = Console.ReadLine();

            Console.WriteLine("enter mark:");
            mark = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("enter question body:");
            body = Console.ReadLine();

            Console.WriteLine("1 for True, 2 for False");
            answer = Console.ReadLine();

            newQuestion = new TfQuestion(header, mark, body, answer, difficulty);
        }
        else if (type == 2)
        {
            Console.WriteLine("enter difficulty (1->easy, 2->medium, 3->hard):");
            difficulty = Console.ReadLine();

            Console.WriteLine("enter question header:");
            header = Console.ReadLine();

            Console.WriteLine("enter mark:");
            mark = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("enter question body:");
            body = Console.ReadLine();

            Console.WriteLine("enter correct choice (enter number for option):");
            answer = Console.ReadLine();

            Console.WriteLine("enter choice 1:");
            string choice1 = Console.ReadLine();
            Console.WriteLine("enter choice 2:");
            string choice2 = Console.ReadLine();
            Console.WriteLine("enter choice 3:");
            string choice3 = Console.ReadLine();
            Console.WriteLine("enter choice 4:");
            string choice4 = Console.ReadLine();

            newQuestion = new CQ(header, mark, body, answer, difficulty, choice1, choice2, choice3, choice4);
        }
        else if (type == 3)
        {
            Console.WriteLine("write the 2 correct choices like this(1,3)");
            Console.WriteLine("enter difficulty (1->easy, 2->medium, 3->hard):");
            difficulty = Console.ReadLine();

            Console.WriteLine("enter question header:");
            header = Console.ReadLine();

            Console.WriteLine("enter mark:");
            mark = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("enter question body:");
            body = Console.ReadLine();

            Console.WriteLine("enter correct choice (like 1,3):");
            answer = Console.ReadLine();

            Console.WriteLine("enter choice 1:");
            string choice1 = Console.ReadLine();
            Console.WriteLine("enter choice 2:");
            string choice2 = Console.ReadLine();
            Console.WriteLine("enter choice 3:");
            string choice3 = Console.ReadLine();
            Console.WriteLine("enter choice 4:");
            string choice4 = Console.ReadLine();

            newQuestion = new MCQ(header, mark, body, answer, difficulty, choice1, choice2, choice3, choice4);
        }
        else
        {
            Console.WriteLine("invalid type.");
            return;
        }

        questionList.Add(newQuestion);
        Console.WriteLine("question added successfully!");
    }

    /// <summary>
    /// Runs a practice quiz showing correctness after each question.
    /// </summary>
    static void PracticalQuiz()
    {
        int score = 0;

        for (int i = 0; i < questionList.Count; i++)
        {
            Question q = questionList[i];
            Console.WriteLine($"\nQuestion {i + 1}:");
            q.AskQuestion();

            Console.Write("Your answer: ");
            string userAnswer = Console.ReadLine();

            if (q is MCQ)
            {
                string[] correct = q.Answer.Split(',');
                string[] given = userAnswer.Split(',');

                Array.Sort(correct);
                Array.Sort(given);

                if (string.Join(",", correct).Trim() == string.Join(",", given).Trim())
                {
                    Console.WriteLine("correct!");
                    score += q.Mark;
                }
                else
                {
                    Console.WriteLine($"wrong! correct answers: {q.Answer}");
                }
            }
            else
            {
                if (userAnswer.Trim().ToLower() == q.Answer.Trim().ToLower())
                {
                    Console.WriteLine("correct!");
                    score += q.Mark;
                }
                else
                {
                    Console.WriteLine($"wrong! correct answer: {q.Answer}");
                }
            }
        }

        Console.WriteLine($"\nquiz finished! total score: {score}");
    }

    /// <summary>
    /// Runs the final exam without showing correctness after each question.
    /// </summary>
    static void FinalExam()
    {
        int score = 0;

        for (int i = 0; i < questionList.Count; i++)
        {
            Question q = questionList[i];
            Console.WriteLine($"\nQuestion {i + 1}:");
            q.AskQuestion();

            Console.Write("Your answer: ");
            string userAnswer = Console.ReadLine();

            if (q is MCQ)
            {
                string[] correct = q.Answer.Split(',');
                string[] given = userAnswer.Split(',');

                Array.Sort(correct);
                Array.Sort(given);

                if (string.Join(",", correct).Trim() == string.Join(",", given).Trim())
                {
                    score += q.Mark;
                }
            }
            else
            {
                if (userAnswer.Trim().ToLower() == q.Answer.Trim().ToLower())
                {
                    score += q.Mark;
                }
            }
        }

        Console.WriteLine($"\nquiz finished! total score: {score}");
    }
}
