//using System;
//using System.Collections.Generic;

//namespace HelloWorld
//{
//    class Program
//    {
//        static void Main(string[] args)
//        {
//            List<string> questions = new List<string>();
//            List<List<string>> allChoices = new List<List<string>>();
//            List<int> correctAnswers = new List<int>();
//            List<int> userAnswers = new List<int>();
//            int score = 0;

//            int i = 0;
//            Console.WriteLine("Welcome to the Quiz Creator!");
//            Console.WriteLine("To add a question, just type it in.");
//            Console.WriteLine("To stop adding questions, type 'q' and press Enter.\n");

//            while (true)
//            {
//                Console.WriteLine($"\nEnter question {i + 1} (or type 'q' to quit):");
//                string question = Console.ReadLine();

//                if (question.Trim().ToLower() == "q")
//                {
//                    Console.WriteLine("Exiting question input...\n");
//                    break;
//                }

//                questions.Add(question);

//                List<string> choices = new List<string>();
//                for (int j = 0; j < 3; j++)
//                {
//                    Console.WriteLine($"Enter choice {j + 1} for this question:");
//                    string choice = Console.ReadLine();
//                    choices.Add(choice);
//                }
//                allChoices.Add(choices);

//                Console.WriteLine("Enter the number of the correct choice (1, 2, or 3):");
//                int correct = Convert.ToInt32(Console.ReadLine());
//                correctAnswers.Add(correct);

//                i++;
//            }

//            Console.WriteLine("\n--- Quiz Time! ---\n");

//            for (int q = 0; q < questions.Count; q++)
//            {
//                Console.WriteLine($"Q{q + 1}: {questions[q]}");
//                List<string> choices = allChoices[q];

//                for (int c = 0; c < choices.Count; c++)
//                {
//                    Console.WriteLine($"{c + 1}. {choices[c]}");
//                }

//                Console.Write("Enter your answer (1-3): ");
//                int userAnswer = Convert.ToInt32(Console.ReadLine());
//                userAnswers.Add(userAnswer);

//                if (userAnswer == correctAnswers[q])
//                {
//                    Console.WriteLine("Correct!\n");
//                    score++;
//                }
//                else
//                {
//                    Console.WriteLine($"Wrong! Correct answer was: {correctAnswers[q]}\n");
//                }
//            }

//            Console.WriteLine($"Quiz finished! Your score: {score} / {questions.Count}");
//        }
//    }
//}
