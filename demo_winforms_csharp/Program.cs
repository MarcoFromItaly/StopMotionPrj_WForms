using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace demo_winforms_csharp
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string percorsoProgetto;

            using (var start = new StartWin())
            {
                // Se l'utente chiude la start page con la X, esci senza aprire nulla
                if (start.ShowDialog() != DialogResult.OK)
                    return;

                percorsoProgetto = start.PercorsoSelezionato;
            } // qui StartForm è già chiusa e distrutta

            Application.Run(new App());
        }
    }
}
//