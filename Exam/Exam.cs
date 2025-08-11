using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    public abstract class Exam : ICloneable, IComparable<Exam>
    {
        public TimeSpan Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Question[] Questions { get; set; }
        public Subject AssociatedSubject { get; set; }

        protected Exam(TimeSpan time, int numberOfQuestions, Subject subject)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            AssociatedSubject = subject;
        }

        // ICloneable implementation
        public object Clone()
        {
            var clonedQuestions = new Question[Questions.Length];
            for (int i = 0; i < Questions.Length; i++)
            {
                clonedQuestions[i] = (Question)Questions[i].Clone();
            }
            return CreateClone(clonedQuestions);
        }

        protected abstract Exam CreateClone(Question[] clonedQuestions);

        // IComparable implementation
        public int CompareTo(Exam other)
        {
            return this.Time.CompareTo(other.Time);
        }

        // Abstract method to show exam
        public abstract void ShowExam();

        public override string ToString()
        {
            return $"{GetType().Name} for {AssociatedSubject.SubjectName} - Duration: {Time.TotalMinutes} mins, Questions: {NumberOfQuestions}";
        }
    }
}
