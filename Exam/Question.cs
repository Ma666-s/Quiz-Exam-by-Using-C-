using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    public abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer[] AnswerList { get; set; }
        public int CorrectAnswerId { get; set; }

        protected Question(string header, string body, int mark, Answer[] answers, int correctAnswerId)
        {
            Header = header;
            Body = body;
            Mark = mark;
            AnswerList = answers;
            CorrectAnswerId = correctAnswerId;
        }

        // ICloneable implementation
        public object Clone()
        {
            Answer[] clonedAnswers = new Answer[AnswerList.Length];
            for (int i = 0; i < AnswerList.Length; i++)
            {
                clonedAnswers[i] = (Answer)AnswerList[i].Clone();
            }
            return CreateClone(clonedAnswers);
        }

        protected abstract Question CreateClone(Answer[] clonedAnswers);

        // IComparable implementation
        public int CompareTo(Question other)
        {
            return this.Mark.CompareTo(other.Mark);
        }

        // Override ToString
        public override string ToString()
        {
            string answers = string.Join("\n", Array.ConvertAll(AnswerList, a => a.ToString()));
            return $"{Header}\n{Body}\nMarks: {Mark}\nAnswers:\n{answers}";
        }
        public int GetAndValidateAnswer(out bool isCorrect)
        {
            int userAnswer;
            int[] validIds = AnswerList.Select(a => a.AnswerId).ToArray();

            while (true)
            {
                Console.Write("Your answer (enter answer ID): ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out userAnswer))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                if (!validIds.Contains(userAnswer))
                {
                    Console.WriteLine($"Invalid answer ID. Please enter one of: {string.Join(", ", validIds)}");
                    continue;
                }

                break;
            }

            isCorrect = userAnswer == CorrectAnswerId;
            return userAnswer;
        }

        // Method to display answer feedback
        public void DisplayAnswerFeedback(int userAnswer, bool isCorrect)
        {
            Console.WriteLine();
            if (isCorrect)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ Correct!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✗ Incorrect!");
                Console.WriteLine($"The correct answer is: {CorrectAnswerId}. {GetAnswerText(CorrectAnswerId)}");
            }
            Console.ResetColor();
            Console.WriteLine();
        }

        private string GetAnswerText(int answerId)
        {
            foreach (var answer in AnswerList)
            {
                if (answer.AnswerId == answerId)
                    return answer.AnswerText;
            }
            return "Unknown answer";
        }

        public int GetValidAnswerId()
        {
            int userAnswer;
            int[] validIds = AnswerList.Select(a => a.AnswerId).ToArray();

            while (true)
            {
                Console.Write("Your answer (enter answer ID): ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out userAnswer))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                if (!validIds.Contains(userAnswer))
                {
                    Console.WriteLine($"Invalid answer ID. Please enter one of: {string.Join(", ", validIds)}");
                    continue;
                }

                break;
            }

            return userAnswer;
        }
        public abstract void DisplayQuestion();
    }
}
