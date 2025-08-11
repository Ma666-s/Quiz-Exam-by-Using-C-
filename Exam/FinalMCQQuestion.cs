using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    public class FinalMCQQuestion : Question
    {
        public FinalMCQQuestion(string header, string body, int mark, Answer[] answers, int correctAnswerId)
        : base(header, body, mark, answers, correctAnswerId)
        {
        }

        protected override Question CreateClone(Answer[] clonedAnswers)
        {
            return new FinalMCQQuestion(Header, Body, Mark, clonedAnswers, CorrectAnswerId);
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"[MCQ - Final Exam] {Header}");
            Console.WriteLine(Body);
            foreach (var answer in AnswerList)
            {
                Console.WriteLine(answer);
            }
        }
    }
}
