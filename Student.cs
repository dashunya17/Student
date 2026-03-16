using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormsStudent
{
    internal class Student
    {
        public string Name;
        public int Age;

        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public Student(string name) : this (name,18) {
        }
        public Student(): this("Иван", 18)
        {

        }
        public string PrintInfo()
        {
            return $"Имя: {Name}, Возраст: {Age}";
        }
    }
}
