using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p = new Person("Mike", 20);
            p.GetNameAndAge();

            Lecturer l = new Lecturer("Thomas", 35, "190302", "Math");
            l.GetNameAndAge();

            Student s = new Student("Sara", 19, "10506", "sara1234@gmail.com.ac.id");
            s.GetNameAndAge();

            Console.ReadKey();
        }
    }
}
