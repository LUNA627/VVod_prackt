using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Вводная_ЕпимаховДенис_ПР_31
{
    internal class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }

        
        public Student(string name, int  age)
        {
            Name = name; 
            Age = age;
        } 

        public override string ToString()
        {
            return $"{Name} - {Age}";
        }
    }
}
