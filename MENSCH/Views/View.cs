using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using MENSCH.Models;

namespace MENSCH.Views
{
    internal static class View
    {
        // Methode zur Ausgabe eines Studenten
        public static void Show(Student student)
        {
            Console.WriteLine("---- Studentendaten ----");
            Console.WriteLine($"Name: {student.Vorname} {student.Name}");
            Console.WriteLine($"Wohnsitz: {student.Wohnsitz}");
            Console.WriteLine($"Arbeitsort: {student.Arbeitsort}");
            Console.WriteLine($"Status: {student.Status}");
            Console.WriteLine($"Matrikelnummer: {student.Matrikelnummer}");
            Console.WriteLine("------------------------");
            Console.WriteLine();
        }

        // Methode zur Ausgabe eines Dozenten (optional)
        public static void Show(Dozent dozent)
        {
            Console.WriteLine("---- Dozentendaten ----");
            Console.WriteLine($"Name: {dozent.Vorname} {dozent.Name}");
            Console.WriteLine($"Wohnsitz: {dozent.Wohnsitz}");
            Console.WriteLine($"Arbeitsort: {dozent.Arbeitsort}");
            Console.WriteLine($"Status: {dozent.Status}");
            Console.WriteLine($"Fachgebiet: {dozent.Fachgebiet}");
            Console.WriteLine("------------------------");
            Console.WriteLine();
        }
    }
}
