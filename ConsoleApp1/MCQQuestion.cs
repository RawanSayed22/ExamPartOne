using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class MCQQuestion:Question
    {
        public MCQQuestion(string header, string body, double marks, Answer[] answers, Answer rightAnswer)
        : base(header, body, marks)
        {
            AnswerList = answers;
            RightAnswer = rightAnswer;
        }

        public override void showQuestion()
        {
            Console.WriteLine($"[MCQ Question]");
            Console.WriteLine($"Header: {header}");
            Console.WriteLine($"Body: {body}");
            Console.WriteLine($"Mark: {marks}");
            foreach (var ans in AnswerList)
                Console.WriteLine(ans);
            Console.WriteLine($"Right Answer: {RightAnswer}");
            Console.WriteLine($"Mark: {marks}");
            Console.WriteLine("--------------------");
        }
    }
}
