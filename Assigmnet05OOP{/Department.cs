using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Assigmnet05OOP_
{
    internal class Department
    {

        public string Name { get; set; }

        public Department(string name)
        {
            Name = name;
        }
        public override string ToString() => $"{Name}";
    }
}
