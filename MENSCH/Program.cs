using MENSCH.Controllers;

class Program
{
    static void Main(string[] args)
    {
        Controller.Start();
    }
}

/* using System;
using MENSCH.Models;

namespace MENSCH
{
    class Program
    {
        static void Main(string[] args)
        {
            // Einen Student erstellen
            Student max = new Student("Max", "Mustermann", "Musterstadt", "Universität Muster", "aktiv", 123456);
            Dozent herrWeise = new Dozent("Sen", "Weise", "Berlin", "Universität Muster", "aktiv", "Mathe");

            // Informationen ausgeben
            max.PrintInfo();
            Console.WriteLine($"Matrikelnummer: {max.Matrikelnummer}\n");

            herrWeise.PrintInfo();
            Console.WriteLine($"Fachgebiet: {herrWeise.Fachgebiet}\n");

            // View
            // Controller.start
            // show ausgabe
            // view.show()



        }
    }
}
*/
