using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Net;
using System.Windows.Forms;
using System.Media;
using System.ComponentModel;
using System.Reflection;
using System.IO;
using MySql.Data.MySqlClient;
using Mysqlx;
using System.Drawing;
using CertamenCTI.Properties;
using System.Runtime.CompilerServices;
using CertamenCTI.Formularios;

namespace CertamenCTI.Clases.Clases_Propiedades
{
    class Modific_Inicio
    {
        public static readonly Color celeste_palido = Color.FromArgb(229, 235, 240);
        public static readonly Color azul_oscuro = Color.FromArgb(18, 33, 63);
        public static readonly Color amarillo = Color.FromArgb(255, 210, 63);
        public static readonly Color celeste_acua = Color.FromArgb(70, 207, 220);
        public static readonly Color blanco = Color.FromArgb(255, 255, 255);
        public static readonly Color negro = Color.FromArgb(0, 0, 0);
        public static readonly Color fucsia = Color.FromArgb(244, 83, 138);
        public static readonly Color naranja = Color.FromArgb(239, 153, 13);
        public static readonly Color amarillo_palido = Color.FromArgb(246, 241, 147);
        public static readonly Color gris = Color.FromArgb(53, 55, 75);
        public static readonly Color verde = Color.FromArgb(89, 163, 137);
        public static readonly Color oscuro = Color.FromArgb(52, 73, 85);
        public static readonly Color otro_azul = Color.FromArgb(26, 48, 91);
        public static readonly Color colorRich = Color.FromArgb(21, 92, 108);

        public static void propiedad_form_inicio(Form name_form)
        {
            Image imagenDeFondo = Resources.fondoDEFI3;
            name_form.BackgroundImage = imagenDeFondo;
            // Ajustar la forma en que la imagen se muestra en el fondo
            name_form.BackgroundImageLayout = ImageLayout.Stretch;
        }

        public static void propiedad_paneles_inicio(Panel panel_ctg, Panel panel_aspectos,
                                                    Panel panel_candidata, Panel panelJurado, Panel panel_btn)
        {
            Image fondoPanel = Resources.panelInfoCTI;
            panel_ctg.BackColor = Color.Transparent;
            panel_aspectos.BackColor = Color.Transparent;
            panel_candidata.BackgroundImage = fondoPanel;
            panel_candidata.BackgroundImageLayout = ImageLayout.Stretch;
            panelJurado.BackColor = Color.Transparent;
            panel_btn.BackColor = Color.Transparent;

            panel_aspectos.Location = new Point(100, 100);
            panelJurado.Location = new Point(990, 15);
            panel_ctg.Location = new Point(290, -35);

        }
        public static void propiedad_Label_ctg_inicio(Label label_ctg,
       Label lbAspecto1, Label lbAspecto2, Label lbAspecto3, Label lbAspecto4,
       Label lbAspecto5, Label lbCandidata, Label lbNOjurado,
       Label lbr1, Label lbr2, Label lbr3, Label lbr4, Label lbr5)
        {
            Font fuente_titulos = new Font("Gabriola", 30);
            Font fuente_subt = new Font("Gabriola", 25);
            Font fuente_t = new Font("Gabriola", 15);
            Font fuente_candidata = new Font("Gabriola", 23);
            Font fuente_ctg = new Font("Gabriola", 40);


            label_ctg.Font = fuente_ctg;
            label_ctg.ForeColor = blanco;
            label_ctg.BackColor = Color.Transparent;



            lbAspecto1.Font = fuente_titulos;
            lbAspecto1.ForeColor = otro_azul;
            lbAspecto1.BackColor = Color.Transparent;



            lbAspecto2.Font = fuente_titulos;
            lbAspecto2.ForeColor = otro_azul;
            lbAspecto2.BackColor = Color.Transparent;


            lbAspecto3.Font = fuente_titulos;
            lbAspecto3.ForeColor = otro_azul;
            lbAspecto3.BackColor = Color.Transparent;


            lbAspecto4.Font = fuente_titulos;
            lbAspecto4.ForeColor = otro_azul;
            lbAspecto4.BackColor = Color.Transparent;


            lbAspecto5.Font = fuente_titulos;
            lbAspecto5.ForeColor = otro_azul;
            lbAspecto5.BackColor = Color.Transparent;


            lbCandidata.Font = fuente_candidata;
            lbCandidata.ForeColor = Color.White;

            lbNOjurado.Font = fuente_t;
            lbNOjurado.ForeColor = blanco;
            lbNOjurado.BackColor = Color.Transparent;


            lbr1.Font = fuente_subt;
            lbr1.BackColor = celeste_palido;


            lbr2.Font = fuente_subt;
            lbr2.BackColor = celeste_palido;

            lbr3.Font = fuente_subt;
            lbr3.BackColor = celeste_palido;

            lbr4.Font = fuente_subt;
            lbr4.BackColor = celeste_palido;

            lbr5.Font = fuente_subt;
            lbr5.BackColor = celeste_palido;

        }

        public static void propiedad_trackbar_inicio(TrackBar nom_track, TrackBar nom_track2, TrackBar nom_track3, TrackBar nom_track4, TrackBar nom_track5)
        {
            nom_track.BackColor = oscuro;
            nom_track.Size = new Size(215, 45);

            nom_track2.BackColor = oscuro;
            nom_track2.Size = new Size(215, 45);

            nom_track3.BackColor = oscuro;
            nom_track3.Size = new Size(215, 45);

            nom_track4.BackColor = oscuro;
            nom_track4.Size = new Size(215, 45);

            nom_track5.BackColor = oscuro;
            nom_track5.Size = new Size(215, 45);
        }

        public static void propiedad_botonConfirmar(Button btnC)
        {
            Font fuente_btn = new Font("HP Simplified Hans", 14);
            btnC.Font = fuente_btn;
            btnC.ForeColor = blanco;
            btnC.BackColor = gris;
            btnC.Size = new Size(178, 30);
            btnC.FlatStyle = FlatStyle.Popup;

        }

        public static void propiedad_richCTG(RichTextBox name_rich)
        {
            Font fuente_rich = new Font("HP Simplified Hans", 12);
            name_rich.BackColor = colorRich;
            name_rich.Font = fuente_rich;
            name_rich.ForeColor = Color.White;

        }




    }
}

