using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    public class PracticalExam : Exam
    {
        public PracticalExam(string title, List<Question> questions)
            : base(title, questions)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine($"\n=== {Title} ===");
            Console.WriteLine($"Total Score: {TotalScore}");
            Console.WriteLine("Answer the following questions:\n");
        }
    }
}
