using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    public class FinalExam : Exam
    {
        public FinalExam(TimeSpan time, int numberOfQuestions, Subject subject)
        : base(time, numberOfQuestions, subject)
        {
        }

        protected override Exam CreateClone(Question[] clonedQuestions)
        {
            var exam = new FinalExam(Time, NumberOfQuestions, AssociatedSubject);
            exam.Questions = clonedQuestions;
            return exam;
        }

        public override void ShowExam()
        {
            Console.WriteLine($"=== Final Exam for {AssociatedSubject.SubjectName} ===");
            Console.WriteLine($"Duration: {Time.TotalMinutes} minutes");
            Console.WriteLine($"Number of Questions: {NumberOfQuestions}\n");

            int totalMarks = 0;
            int earnedMarks = 0;
            List<string> results = new List<string>();

            // Exam questions
            for (int i = 0; i < Questions.Length; i++)
            {
                var question = Questions[i];
                Console.WriteLine($"Question {i + 1} of {Questions.Length}:");
                question.DisplayQuestion();

                bool isCorrect;
                int userAnswer = question.GetAndValidateAnswer(out isCorrect);

                totalMarks += question.Mark;
                if (isCorrect)
                {
                    earnedMarks += question.Mark;
                }

                question.DisplayAnswerFeedback(userAnswer, isCorrect);

                // Store result for summary
                results.Add($"Q{i + 1}: {(isCorrect ? "Correct" : "Incorrect")} (Your answer: {userAnswer}, Correct answer: {question.CorrectAnswerId})");
            }

            // Results summary only (no question repetition)
            Console.WriteLine("\n=== Exam Results Summary ===");
            foreach (var result in results)
            {
                Console.WriteLine(result);
            }

            Console.WriteLine("\n=== Final Results ===");
            Console.WriteLine($"Total Marks: {totalMarks}");
            Console.WriteLine($"Your Score: {earnedMarks}");
            Console.WriteLine($"Grade: {(double)earnedMarks / totalMarks * 100:F2}%");
        }
    }
}
