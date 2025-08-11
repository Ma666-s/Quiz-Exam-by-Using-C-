using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    public class Answer : ICloneable,IComparable<Answer>
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }

        public Answer(int id, string text)
        {
            AnswerId = id;
            AnswerText = text;
        }

        // ICloneable implementation
        public object Clone()
        {
            return new Answer(this.AnswerId, this.AnswerText);
        }

        // IComparable implementation
        public int CompareTo(Answer other)
        {
            return this.AnswerId.CompareTo(other.AnswerId);
        }

        // Override ToString
        public override string ToString()
        {
            return $"{AnswerId}. {AnswerText}";
        }
    }

  
}
