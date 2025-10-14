using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class FinalExam : Exam
    {
        public FinalExam(int time, Question[] questions)
            : base(time, questions)
        {
            ExamType = "Final Exam";
        }

        public override void ShowExam()
        {
            Console.WriteLine(ToString());
            Console.WriteLine("=== Final Exam ===");

            double totalGrade = 0;

            foreach (var q in Questions)
            {
                q.showQuestion();
                Console.WriteLine($"Right Answer: {q.RightAnswer.AnswerText}");
                totalGrade += q.marks; 
                Console.WriteLine("--------------------");
            }

            Console.WriteLine($"Total Grade: {totalGrade}");
        }
            
        

        public override string ToString()
        {
            return $"[Final Exam] {base.ToString()}";
        }
        private double GetMark(Question q)
        {
            return q.marks;
        }
    }



}

