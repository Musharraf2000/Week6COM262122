using System;
using System.Collections.Generic;
using System.Text;

namespace Week6COM262122
{
    internal class Person
    {
        private string name;
        private int age;
        private Pet ownedPet;

        public Person(string name, int age, Pet ownedPet)
        {
            this.name = name;
            this.age = age;
            this.ownedPet = ownedPet;
        }

        public string Name { get => name; set => name = value; }
        public int Age { get => age; set => age = value; }
        internal Pet OwnedPet { get => ownedPet; set => ownedPet = value; }
    }
}
