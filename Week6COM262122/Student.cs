using System;
using System.Collections.Generic;
using System.Text;

namespace Week6COM262122
{
    internal class Student
    {
        private string name;
        private int age;
        private int marks;
        private Book studentBook;

        public Student(string name, int age, int marks)
        {
            this.name = name;
            this.age = age;
            this.marks = marks;
        }

        public Student(string name, int age, int marks, Book studentBook)
        {
            this.name = name;
            this.age = age;
            this.marks = marks;
            this.studentBook = studentBook;
        }

        public string Name { get => name; set => name = value; }
        public int Age { get => age; set => age = value; }
        public int Marks { get => marks; set => marks = value; }
        internal Book StudentBook { get => studentBook; set => studentBook = value; }
    }
}
