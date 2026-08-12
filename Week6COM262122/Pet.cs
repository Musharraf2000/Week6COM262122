using System;
using System.Collections.Generic;
using System.Text;

namespace Week6COM262122
{
    internal class Pet
    {
        private string petName;
        private int petAge;
        private string petSpecies;

        public Pet(string petName, int petAge, string petSpecies)
        {
            this.petName = petName;
            this.petAge = petAge;
            this.petSpecies = petSpecies;
        }

        public string PetName { get => petName; set => petName = value; }
        public int PetAge { get => petAge; set => petAge = value; }
        public string PetSpecies { get => petSpecies; set => petSpecies = value; }
    }
}
