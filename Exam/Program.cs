using System;

namespace Exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create a subject
            Subject programming = new Subject(1, "Programming Fundamentals");

            // Create questions for a final exam
            Answer[] tfAnswers = new Answer[]
            {
            new Answer(1, "True"),
            new Answer(2, "False")
            };

            Answer[] mcqAnswers = new Answer[]
            {
            new Answer(1, "int"),
            new Answer(2, "float"),
            new Answer(3, "double"),
            new Answer(4, "decimal")
            };

            Question[] finalQuestions = new Question[]
            {
            new TrueFalseQuestion("Basic Syntax", "C# is a case-sensitive language.", 5, tfAnswers, 1),
            new FinalMCQQuestion("Data Types", "Which data type should you use for monetary calculations?", 10, mcqAnswers, 4)
            };

            // Create and assign a final exam
            FinalExam finalExam = new FinalExam(new TimeSpan(1, 30, 0), finalQuestions.Length, programming);
            finalExam.Questions = finalQuestions;
            programming.CreateExam(finalExam);

            // Show the exam
            Console.WriteLine("=== Starting Final Exam ===");
            programming.Exam.ShowExam();

            // Create questions for a practical exam
            Answer[] practicalAnswers = new Answer[]
            {
            new Answer(1, "for loop"),
            new Answer(2, "while loop"),
            new Answer(3, "do-while loop"),
            new Answer(4, "foreach loop")
            };

            Question[] practicalQuestions = new Question[]
            {
            new PracticalMCQQuestion("Loops", "Which loop is best when you know the exact number of iterations?", 8, practicalAnswers, 1)
            };

            // Create and assign a practical exam
            PracticalExam practicalExam = new PracticalExam(new TimeSpan(1, 0, 0), practicalQuestions.Length, programming);
            practicalExam.Questions = practicalQuestions;
            programming.CreateExam(practicalExam);

            // Show the exam
            Console.WriteLine("\n=== Starting Practical Exam ===");
            programming.Exam.ShowExam();

            // Demonstrate cloning
            FinalExam clonedExam = (FinalExam)finalExam.Clone();
            Console.WriteLine("\n=== Cloned Exam ===");
            Console.WriteLine(clonedExam);

            // Demonstrate comparison
            Console.WriteLine("\n=== Exam Comparison ===");
            Console.WriteLine($"Final Exam vs Practical Exam: {finalExam.CompareTo(practicalExam)}");
        }
    }
}
