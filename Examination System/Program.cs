
using Examination_System;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace ExaminationManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            // Load existing question bank from XML, if available
            QuestionList questionList = QuestionList.LoadFromXml("Questions.xml");
            DoctorMode(questionList);
            // Save question bank to XML after Doctor mode
            questionList.SaveToXml("Questions.xml");
            StudentMode(questionList);
        }

        static void DoctorMode(QuestionList questionList)
        {
            Console.WriteLine("=== Doctor Mode: Create Question Bank ===");
            while (true)
            {
                Console.WriteLine("\nEnter question type (1: True/False, 2: Choose One, 3: Multiple Choice, 0: Finish):");
                if (!int.TryParse(Console.ReadLine(), out int type) || type < 0 || type > 3)
                {
                    Console.WriteLine("Invalid choice. Try again.");
                    continue;
                }
                if (type == 0) break;

                Console.WriteLine("Enter question text:");
                string text = Console.ReadLine();

                Console.WriteLine("Enter difficulty (Easy, Medium, Hard):");
                string difficulty = Console.ReadLine();

                Console.WriteLine("Enter score:");
                if (!int.TryParse(Console.ReadLine(), out int score) || score <= 0)
                {
                    Console.WriteLine("Invalid score. Defaulting to 10.");
                    score = 10;
                }

                switch (type)
                {
                    case 1: // True/False
                        Console.WriteLine("Enter correct answer (true/false):");
                        if (bool.TryParse(Console.ReadLine()?.ToLower(), out bool correctAnswer))
                        {
                            questionList.AddQuestion(new TrueFalseQuestion(text, difficulty, score, correctAnswer));
                        }
                        else
                        {
                            Console.WriteLine("Invalid input. Question not added.");
                        }
                        break;

                    case 2: // Choose One
                        Console.WriteLine("Enter number of options (minimum 2):");
                        if (int.TryParse(Console.ReadLine(), out int numOptions) && numOptions >= 2)
                        {
                            List<string> options = new List<string>();
                            for (int i = 0; i < numOptions; i++)
                            {
                                Console.WriteLine($"Enter option {i + 1}:");
                                options.Add(Console.ReadLine());
                            }
                            Console.WriteLine("Enter the number of the correct option:");
                            if (int.TryParse(Console.ReadLine(), out int correctIndex) && correctIndex >= 1 && correctIndex <= numOptions)
                            {
                                questionList.AddQuestion(new ChooseOneQuestion(text, difficulty, score, options, correctIndex - 1));
                            }
                            else
                            {
                                Console.WriteLine("Invalid correct option. Question not added.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid number of options. Question not added.");
                        }
                        break;

                    case 3: // Multiple Choice
                        Console.WriteLine("Enter number of options (minimum 2):");
                        if (int.TryParse(Console.ReadLine(), out numOptions) && numOptions >= 2)
                        {
                            List<string> options = new List<string>();
                            for (int i = 0; i < numOptions; i++)
                            {
                                Console.WriteLine($"Enter option {i + 1}:");
                                options.Add(Console.ReadLine());
                            }
                            Console.WriteLine("Enter the numbers of the correct options (comma-separated, e.g., 1,2):");
                            try
                            {
                                List<int> correctIndices = new List<int>();
                                string[] parts = Console.ReadLine().Split(',');
                                bool valid = true;
                                for (int i = 0; i < parts.Length; i++)
                                {
                                    if (int.TryParse(parts[i], out int num) && num >= 1 && num <= numOptions)
                                    {
                                        correctIndices.Add(num - 1);
                                    }
                                    else
                                    {
                                        valid = false;
                                        break;
                                    }
                                }
                                if (valid && correctIndices.Count > 0)
                                {
                                    questionList.AddQuestion(new MultipleChoiceQuestion(text, difficulty, score, options, correctIndices));
                                }
                                else
                                {
                                    Console.WriteLine("Invalid correct options. Question not added.");
                                }
                            }
                            catch
                            {
                                Console.WriteLine("Invalid input format. Question not added.");
                            }
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid number of options. Question not added.");
                        }
                        break;
                }
            }
        }

        static void StudentMode(QuestionList questionList)
        {
            if (questionList.GetQuestions().Count == 0)
            {
                Console.WriteLine("\nNo questions available. Exiting.");
                return;
            }

            Console.WriteLine("\n=== Student Mode: Taking Exam ===");
            PracticalExam exam = new PracticalExam("Practical Exam", questionList.GetQuestions());
            exam.ShowExam();
            int score = exam.CalculateScore();
            Console.WriteLine($"\nExam completed! Your score: {score}/{exam.TotalScore}");
        }
    }
}
