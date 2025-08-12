using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CertamenCTI
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new Form1());
            //Application.Run(new Formularios.SemiFinal());

           //Application.Run(new Formularios.administracion ()); 
            //Application.Run(new Formularios.formAgregarJurado());

            //Application.Run(new IMPRIMIR.IMPRIMIR1());
            //Application.Run(new Formularios.controlpicturesCTG());
             //Application.Run(new Formularios.FormPuntos());


        }
    }
}
