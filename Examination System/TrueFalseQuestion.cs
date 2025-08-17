using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    public class TrueFalseQuestion : Question
    {
        public bool CorrectAnswer { get; set; }

        public TrueFalseQuestion(string Text, string Difficulty, int Mark, bool correctAnswer)

            : base(Text, Difficulty, Mark)
       {
           CorrectAnswer = correctAnswer;
        }


        public override void DisplayQuestion()
        {
            Console.WriteLine($"Question: {Text}");
            Console.WriteLine("Answer: True or False");

        }
        public override bool CheckAnswer(object answer)
        {
            if ((bool)answer ==  CorrectAnswer)
            {
                return true;
            }
            return false; // Invalid answer type
        }
    } 
}

