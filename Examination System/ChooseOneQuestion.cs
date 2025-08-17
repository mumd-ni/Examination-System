using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    public  class ChooseOneQuestion : Question
    {
        public List<string> Options { get; set; }
        public int OptionsNumber { get; set; } = 0;

        public ChooseOneQuestion(string Text , string Difficulty , int Mark , List<String> Options, int OptionsNumber) : base(Text, Difficulty, Mark)
        {
            this.Options = Options;
            this.OptionsNumber = OptionsNumber;
        }
        
        public override void DisplayQuestion()
        {
            Console.WriteLine($"\n{Text} (Choose One, {Difficulty}, {Mark} points)");
            for (int i = 0; i < Options.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Options[i]}");
            }
            Console.WriteLine("Enter the number of the correct option:");
        }
        public override bool CheckAnswer(object answer)
        {
            if ((int)answer == OptionsNumber)
            {
                return (int)answer == OptionsNumber;
            }
            return false; // Invalid answer type
        }
    }
}
