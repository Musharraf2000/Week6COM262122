using System;
using System.Collections.Generic;
using System.Text;

namespace Week6COM262122
{
    internal class Bird
    {
        private string name;
        private int age;
        private string featherColor;
        private string species;

        public string Name { get => name; set => name = value; }
        public int Age { get => age; set => age = value; }
        public string FeatherColor { get => featherColor; set => featherColor = value; }
        public string Species { get => species; set => species = value; }

        public Bird(string name, int age, string featherColor, string species)
        {
            this.name = name;
            this.age = age;
            this.featherColor = featherColor;
            this.species = species;
        }

        public void fly()
        {
            Console.WriteLine($"{name} is flying.");
        }

        public void chirp()
        {
            Console.WriteLine($"{name} is chirping.");
        }
    }
}
