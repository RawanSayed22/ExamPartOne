using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public abstract class Exam : ICloneable, IComparable<Exam>
    {
        public string ExamType { get; set; }
        public Question[] Questions { get; set; }
        public int Time { get; set; }         
        public int NumberOfQuestions { get; set; }
        public Subject Subject { get; set; }

        public Exam(string type, Question[] questions)
        {
            ExamType = type;
            Questions = questions;
        }
        protected Exam(int time, int numberOfQuestions)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;

        }
        protected Exam(int time, Question[] questions) {
            Time = time;
            Questions = questions;
            NumberOfQuestions = questions.Length;
        }

        public object Clone()
        {
           
            return this.MemberwiseClone();
        }

        
        public int CompareTo(Exam other)
        {
            if (other == null) return 1;
            return this.Time.CompareTo(other.Time);
        }

        public override string ToString()
        {
            return $"Exam Time: {Time} minutes, Number of Questions: {NumberOfQuestions}";
        }

        public abstract void ShowExam();
    }
}

