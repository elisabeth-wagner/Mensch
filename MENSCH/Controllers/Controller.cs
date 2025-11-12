using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MENSCH.Models;
using MENSCH.Views;

namespace MENSCH.Controllers
{
    internal static class Controller
    {
        public static void Start()
        {
            // Model: Student erstellen
            Student max = new Student(
                vorname: "Max",
                name: "Mustermann",
                wohnsitz: "Musterstadt",
                arbeitsort: "Universität Muster",
                status: "aktiv",
                matrikelnummer: 123456
            );

            // Model: Dozent erstellen
            Dozent prof = new Dozent(
                vorname: "Anna",
                name: "Professorin",
                wohnsitz: "Musterstadt",
                arbeitsort: "Universität Muster",
                status: "aktiv",
                fachgebiet: "Mathematik"
            );

            // View aufrufen, um die Daten auszugeben
            View.Show(max);
            View.Show(prof);
        }
    }
}

