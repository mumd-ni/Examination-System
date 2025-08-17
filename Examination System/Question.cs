using ExaminationManagementSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Examination_System
{
    // Abstract Question class
    [XmlInclude(typeof(TrueFalseQuestion))]
    [XmlInclude(typeof(ChooseOneQuestion))]
    [XmlInclude(typeof(MultipleChoiceQuestion))]
    public abstract  class Question
    {
        public string Text { get; set; }
        public string Difficulty { get; set; }
        public int Mark { get; set; }

        public Question() { } // Parameterless constructor for XML serialization
        public Question(string Text , string Difficulty ,int Mark )
        {
            this.Text = Text;
            this.Difficulty = Difficulty;
            this.Mark = Mark;
        }

        public abstract void DisplayQuestion();
        public abstract bool CheckAnswer(object answer);
    }
}
