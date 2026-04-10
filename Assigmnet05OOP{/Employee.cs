using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Assigmnet05OOP_
{
    internal class Employee
    {
        public string Title { get; set; }
        public Department Dept { get; set; }

        public Employee(string title,Department dept)
        {
            Title = title;
            Dept = dept;
        }

        public Employee ShallowCopy()
        {
            return (Employee)this.MemberwiseClone();
        }

    }
}
