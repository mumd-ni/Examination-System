using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    public class MultipleChoiceQuestion : Question
    {
        public List<string> Options { get; set; }
        public List<int> CorrectOptionIndices { get; set; }

        public MultipleChoiceQuestion() { } // Parameterless constructor for XML serialization

        public MultipleChoiceQuestion(string text, string difficulty, int score, List<string> options, List<int> correctOptionIndices)
            : base(text, difficulty, score)
        {
            Options = options;
            CorrectOptionIndices = correctOptionIndices;
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"\n{Text} (Multiple Choice, {Difficulty}, {Mark} points)");
            for (int i = 0; i < Options.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Options[i]}");
            }
            Console.WriteLine("Enter the numbers of the correct options (comma-separated, e.g., 1,2):");
        }

        public override bool CheckAnswer(object answer)
        {
            if (answer is List<int> userAnswers)
            {
                if (userAnswers.Count != CorrectOptionIndices.Count)
                {
                    return false;
                }

                // Sort both lists manually
                List<int> sortedUserAnswers = new List<int>(userAnswers);
                List<int> sortedCorrectAnswers = new List<int>(CorrectOptionIndices);
                sortedUserAnswers.Sort();
                sortedCorrectAnswers.Sort();

                // Compare sorted lists
                for (int i = 0; i < sortedUserAnswers.Count; i++)
                {
                    if (sortedUserAnswers[i] != sortedCorrectAnswers[i])
                    {
                        return false;
                    }
                }
                return true;
            }
            return false;
        }
    }
    }
