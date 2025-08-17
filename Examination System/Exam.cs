using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    public abstract class Exam
    {
        public string Title { get; private set; }
        public List<Question> Questions { get; private set; }
        public int TotalScore { get; private set; }

        public Exam(string title, List<Question> questions)
        {
            Title = title;
            Questions = questions;
            TotalScore = 0;
            for (int i = 0; i < questions.Count; i++)
            {
                TotalScore += questions[i].Mark;
            }
        }

        public abstract void ShowExam();

        public int CalculateScore()
        {
            int score = 0;
            for (int i = 0; i < Questions.Count; i++)
            {
                Questions[i].DisplayQuestion();
                object answer = GetStudentAnswer(Questions[i]);
                if (Questions[i].CheckAnswer(answer))
                {
                    score += Questions[i].Mark;
                }
            }
            return score;
        }

        private object GetStudentAnswer(Question question)
        {
            if (question is TrueFalseQuestion)
            {
                while (true)
                {
                    string input = Console.ReadLine()?.ToLower();
                    if (input == "true" || input == "false")
                    {
                        return bool.Parse(input);
                    }
                    Console.WriteLine("Invalid input. Please enter 'true' or 'false':");
                }
            }
            else if (question is ChooseOneQuestion chooseOne)
            {
                while (true)
                {
                    if (int.TryParse(Console.ReadLine(), out int answer) && answer >= 1 && answer <= chooseOne.Options.Count)
                    {
                        return answer;
                    }
                    Console.WriteLine($"Invalid input. Please enter a number between 1 and {chooseOne.Options.Count}:");
                }
            }
            else if (question is MultipleChoiceQuestion multiChoice)
            {
                while (true)
                {
                    string input = Console.ReadLine();
                    try
                    {
                        List<int> answers = new List<int>();
                        string[] parts = input.Split(',');
                        bool valid = true;
                        for (int i = 0; i < parts.Length; i++)
                        {
                            if (int.TryParse(parts[i], out int num) && num >= 1 && num <= multiChoice.Options.Count)
                            {
                                answers.Add(num - 1);
                            }
                            else
                            {
                                valid = false;
                                break;
                            }
                        }
                        if (valid)
                        {
                            return answers;
                        }
                    }
                    catch
                    {
                        // Invalid input, continue loop
                    }
                    Console.WriteLine($"Invalid input. Please enter comma-separated numbers between 1 and {multiChoice.Options.Count}:");
                }
            }
            return null;
        }
    }
}
