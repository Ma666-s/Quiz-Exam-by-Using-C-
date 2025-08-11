using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string header, string body, int mark, Answer[] answers, int correctAnswerId)
     : base(header, body, mark, answers, correctAnswerId)
        {
            if (answers.Length != 2)
                throw new ArgumentException("True/False questions must have exactly 2 answers.");
        }

        protected override Question CreateClone(Answer[] clonedAnswers)
        {
            return new TrueFalseQuestion(Header, Body, Mark, clonedAnswers, CorrectAnswerId);
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"[True/False] {Header}");
            Console.WriteLine(Body);
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");
        }
    }
}
