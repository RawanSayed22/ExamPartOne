using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class PracticalExam : Exam
    {
        public PracticalExam(int Time, Question[] questions)
            : base(Time, questions)
        {
            ExamType = "Practical Exam";
        }

        public override void ShowExam()
        {
            Console.WriteLine("=== Practical Exam ===");

            foreach (var q in Questions)
            {
                q.showQuestion();
                Console.WriteLine("--------------------");
            }

            Console.WriteLine("=== Showing Right Answers ===");
            foreach (var q in Questions)
            {
                Console.WriteLine($"{q.body} → {q.RightAnswer.AnswerText}");
            }
        }

        public override string ToString()
        {
            return $"[Practical Exam] {base.ToString()}";
        }
    }

}

