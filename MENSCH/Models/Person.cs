using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MENSCH.Models
{
    class Person // Basisklasse 
    {
        // Eingenschaften für alle Personen:
        public string Vorname {get; set;}
        public string Name {get; set;}
        public string Wohnsitz {get; set;}
        public string Arbeitsort {get; set;}
        public string Status {get; set;}

        // Konstruktor für Basisclass Personen:
        public Person(string vorname, string name, string wohnsitz, string arbeitsort, string status)
        {
            Vorname = vorname;
            Name = name;
            Wohnsitz = wohnsitz;
            Arbeitsort = arbeitsort;
            Status = status;
        }

        // Methode zur Ausgabe der Personendaten
        public void PrintInfo()
        {
            Console.WriteLine($"Name: {Vorname} {Name}");
            Console.WriteLine($"Wohnsitz: {Wohnsitz}");
            Console.WriteLine($"Arbeitsort: {Arbeitsort}");
            Console.WriteLine($"Status: {Status}");
            Console.WriteLine();
        }
    }

    // Abgeleitete Klassen (die Klasse Dozent vererbt von der Klasse Person)
    class Dozent: Person
    {
        public string Fachgebiet {get; set;}

        public Dozent(string vorname, string name, string wohnsitz, string arbeitsort, string status, string fachgebiet): base(vorname, name, wohnsitz, arbeitsort, status)
        {
            Fachgebiet = fachgebiet;
        }
    }

    class Student: Person
    {
        public int Matrikelnummer {get; set;}

        // Konstruktor für Studenten:
        public Student(string vorname, string name, string wohnsitz, string arbeitsort, string status, int matrikelnummer)
            : base(vorname, name, wohnsitz, arbeitsort, status)
        {
            Matrikelnummer = matrikelnummer;
        }
    }

    internal class Stadtbewohner: Person
    {
        public string Stadt {get; set;}

        public Stadtbewohner(string vorname, string name, string wohnsitz, string arbeitsort, string status, string stadt)
            : base(vorname, name, wohnsitz, arbeitsort, status)
        {
            Stadt = stadt;
        }
    }

    internal class Laendbewohner : Person
    {
        public string Dorf {get; set;}

        public Laendbewohner(string vorname, string name, string wohnsitz, string arbeitsort, string status, string dorf)
            : base(vorname, name, wohnsitz, arbeitsort, status)
        {
            Dorf = dorf;
        }
    }
}

