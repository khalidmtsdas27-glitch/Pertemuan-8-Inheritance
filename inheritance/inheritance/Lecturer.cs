using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inheritance
{
    internal class Lecturer : Person
    {
        private string TeacherId;
        private string Subject;

        public Lecturer(string name, int age, string teacherId, string subject) : base(name, age)
        {
            this.TeacherId = teacherId;
            this.Subject = subject;
        }

        public string TeacherID
        {
            get { return TeacherId; }
            set { TeacherId = value; }
        }

       

    }
}
