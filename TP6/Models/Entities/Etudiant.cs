using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfficherListeEtudiant.Models.Entities
{
    public class Etudiant
    {
        private string nom;
        private string prenom;
        private int age;

        public string Nom { get => nom; set => nom = value; }
        public string Prenom { get => prenom; set => prenom = value; }
        public int Age { get => age; set => age = value; }

       public Etudiant(string nom , string prenom , int age)
        {
            this.nom = nom;
            this.prenom = prenom;
            this.age = age;
        }
        public override string ToString()
        {
            return $"Nom : {Nom} | Prenom : {Prenom} | Age : {Age}";
        }



    }
}
