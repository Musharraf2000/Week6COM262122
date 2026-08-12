using System;
using System.Collections.Generic;
using System.Text;

namespace Week6COM262122
{
    internal class Bird
    {
        public string name;
        public int age;
        public string featherColor;
        public string species;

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
