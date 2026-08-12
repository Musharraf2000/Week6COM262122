using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Week6COM262122
{
    internal class Person
    {
        private string name;
        private int age;
        private List<Pet> ownedPets;

        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
            ownedPets = new List<Pet>();
        }

        public string Name { get => name; set => name = value; }
        public int Age { get => age; set => age = value; }
        internal List<Pet> OwnedPets { get => ownedPets; set => ownedPets = value; }

        public void AddPet(Pet pet)
        {
            ownedPets.Add(pet);
        }

        public void RemovePet()
        {
            Console.WriteLine("Enter Pet Name:");
            string petName = Console.ReadLine();
            int indexToRemove = -1;
            foreach (Pet pet in ownedPets)
            {
                if (pet.PetName == petName)
                {
                    indexToRemove = ownedPets.IndexOf(pet);
                    Console.WriteLine($"Pet {petName} removed.");
                }
            }
            if (indexToRemove != -1)
            {
                ownedPets.RemoveAt(indexToRemove);

            }
            else
            {
                Console.WriteLine($"Pet {petName} not found.");
            }
        }

        public void DisplayPets()
        {
            if (ownedPets.Count == 0)
            {
                Console.WriteLine("No pets owned.");
                return;
            }
            Console.WriteLine("Owned Pets:");
            foreach (Pet pet in ownedPets)
            {
                Console.WriteLine($"Name: {pet.PetName}, Age: {pet.PetAge}, Species: {pet.PetSpecies}");
            }
        }
    }
}
