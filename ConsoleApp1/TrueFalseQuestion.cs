using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class TrueFalseQuestion:Question
    {
        public TrueFalseQuestion(string header, string body, double mark, Answer[] answers, Answer rightAnswer)
     : base(header, body, mark)
        {
            AnswerList = answers;
            RightAnswer = rightAnswer;
        }
              public override void showQuestion()
        {
            Console.WriteLine($"[True/False Question]");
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

