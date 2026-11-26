using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice_POO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Personne personne = new Personne(); // Instance de class personne
            personne.nom = "Aina";
            personne.age = 12;
            personne.manger();
            personne.parler();

        }
    }
    class Personne
    {
        // Attribut
        public string nom;
        public int age;
        //Methodes
        public void manger()
        {
            Console.WriteLine($"Bonjour {nom}, vous etes {age} ans");
        }
        public void parler()
        {
            Console.WriteLine($"{nom}, parler en haute voix !");
        }
    }
}
