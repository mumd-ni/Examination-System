using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Examination_System
{
    public class QuestionList
    {
        public List<Question> Questions { get; set; }

        public QuestionList()
        {
            Questions = new List<Question>();
        }

        public void AddQuestion(Question question)
        {
            Questions.Add(question);
        }

        public List<Question> GetQuestions()
        {
            return Questions;
        }

        public void SaveToXml(string filePath)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(QuestionList));
                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    serializer.Serialize(stream, this);
                }
                Console.WriteLine($"Question bank saved to {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving to XML: {ex.Message}");
            }
        }

        public static QuestionList LoadFromXml(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(QuestionList));
                    using (FileStream stream = new FileStream(filePath, FileMode.Open))
                    {
                        return (QuestionList)serializer.Deserialize(stream);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading from XML: {ex.Message}");
            }
            return new QuestionList(); // Return empty list if file doesn't exist or fails to load
        }
    }
}
