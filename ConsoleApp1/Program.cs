namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Subject subject = new Subject(101, "Programming Fundamentals");
            Console.WriteLine(subject);

            
            Answer[] mcqAnswers = {
                new Answer(1, "C#"),
                new Answer(2, "Python"),
                new Answer(3, "Java")
            };

            Answer[] tfAnswers = {
                new Answer(1, "True"),
                new Answer(2, "False")
            };

            
            Question q1 = new MCQQuestion(
                "Q1",
                "Which language runs on .NET?",
                10,
                mcqAnswers,
                mcqAnswers[0]   // C# is the right answer
            );

            Question q2 = new TrueFalseQuestion(
                "Q2",
                "C# supports Object-Oriented Programming concepts.",
                5,
                tfAnswers,
                tfAnswers[0]    // True is the right answer
            );

            
            Exam exam = new FinalExam(60, new Question[] { q1, q2 });

           
            subject.CreateExam(exam);

            
         
            subject.Exam.ShowExam();

            
            Exam clonedExam = (Exam)exam.Clone();
            Console.WriteLine("\nCloned Exam -> " + clonedExam);

            Console.WriteLine("\nComparing Exams by Time: " + exam.CompareTo(clonedExam));

            Console.ReadKey();
        }
    }

}
