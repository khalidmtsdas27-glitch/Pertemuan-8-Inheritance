using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inheritance
{
    internal class Student : Person
    {
        private string studentId;
        private string email;

        public Student(string name, int age, string studentId, string email) : base(name, age)
        {
            this.studentId = studentId;
            this.email = email;
        }
        

        public string StudentId
        {
            get { return studentId; }
            set { studentId = value; }
        }

        

    }
}
