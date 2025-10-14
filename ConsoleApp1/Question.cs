using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public abstract class Question
    {
        public string header { get; set; }
        public string body { get; set; }
        public double marks { get; set; }
        public Answer[] AnswerList { get; set; }
        public Answer RightAnswer { get; set; }

        protected Question(string header, string body,double marks)
        {
            this.header = header;
            this.body = body;
            this.marks = marks;
        }
        public abstract void showQuestion();

      
    }
}
