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

namespace CertamenCTI
{
    public class Modific
    {
       
        public static readonly Color celeste_palido = Color.FromArgb(229, 235, 240);
        public static readonly Color azul_oscuro = Color.FromArgb(18, 33, 63);
        public static readonly Color amarillo = Color.FromArgb(255, 210, 63);
        public static readonly Color celeste_acua = Color.FromArgb(70, 207, 220);
        public static readonly Color blanco = Color.FromArgb(255, 255, 255);
        public static readonly Color negro = Color.FromArgb(0, 0, 0);
        public static readonly Color fucsia = Color.FromArgb(244, 83, 138);

        public static void propiedad_form_login(System.Windows.Forms.Form Form1)
        {
            Image imagenDeFondo = Resources.fondo_login;
            Form1.BackgroundImage = imagenDeFondo;

            // Ajustar la forma en que la imagen se muestra en el fondo
            Form1.BackgroundImageLayout = ImageLayout.Stretch;
            Form1.BackColor = Color.FromArgb(229, 235, 240);
            Form1.Size = new Size(626, 390); // ancho y largo del formulario
            Form1.StartPosition = FormStartPosition.CenterScreen;
        }

        public static void propiedad_Label(Label label_señoritaCTI)
        {
            Font nuevaFuente = new Font("Gabriola", 37);

            label_señoritaCTI.ForeColor = azul_oscuro;
            label_señoritaCTI.BackColor = Color.Transparent;
            label_señoritaCTI.Font = nuevaFuente;
            label_señoritaCTI.Location = new Point(243, 15);
            label_señoritaCTI.Text = "Señorita CTI";
        }

        public static void insertar_logos(Form formulario)
        {
            PictureBox pbx_logo_cti = new PictureBox();
            PictureBox pbx_cerrar = new PictureBox();
    
            Image imagenDeFondo_logo = Resources.logocti_removebg_preview;
            Image imagenDeFondo_cerrar = Resources.cruz;

            pbx_logo_cti.Location = new Point(145, 20);
            pbx_logo_cti.Size = new Size(110, 85);
            pbx_logo_cti.Image = imagenDeFondo_logo;
            pbx_logo_cti.SizeMode = PictureBoxSizeMode.Zoom;
            pbx_logo_cti.BackColor = Color.Transparent;


            pbx_cerrar.Location = new Point(600, 10);
            pbx_cerrar.Size = new Size(13, 13);
            pbx_cerrar.Image = imagenDeFondo_cerrar;
            pbx_cerrar.SizeMode = PictureBoxSizeMode.Zoom;
            pbx_cerrar.BackColor = Color.Transparent;

            formulario.Controls.Add(pbx_logo_cti);
            formulario.Controls.Add(pbx_cerrar);
            pbx_cerrar.Click += cerrar_programa;
         
        }

        private static void cerrar_programa(object sender, EventArgs e)
        {
            // Cerrar la aplicación
            Application.Exit();
        }


        public static void propiedad_txt_usuario(TextBox txt_user)
        {
            Font fuente_txtuser = new Font("Segoe Print", 10);
            txt_user.ForeColor = Color.FromArgb(18, 33, 63);
            txt_user.BackColor = Color.FromArgb(229, 235, 240);
            txt_user.Font = fuente_txtuser;
            txt_user.Location = new Point(240, 120);
            txt_user.Size = new Size(178, 29);
            txt_user.Text = "Usuario";
            txt_user.BorderStyle = BorderStyle.None;
        }

        public static void propiedad_txt_contra(TextBox txt_contra)
        {
            Font fuente_txtuser = new Font("Segoe Print", 10);
            txt_contra.ForeColor = Color.FromArgb(18, 33, 63);
            txt_contra.BackColor = Color.FromArgb(229, 235, 240);
            txt_contra.Font = fuente_txtuser;
            txt_contra.Location = new Point(240, 170);
            txt_contra.Size = new Size(178, 29);
            txt_contra.Text = "Contraseña";
            txt_contra.BorderStyle = BorderStyle.None;
        }

        public static void crear_panel(Form nombre_form)
        {
            Panel panel_user = new Panel();
            Panel panel_contra = new Panel();

            panel_user.BackColor = Color.FromArgb(70, 207, 220);
            panel_user.Size = new Size (178, 3);
            panel_user.Location = new Point(241, 147);
            panel_contra.BackColor = Color.FromArgb(70, 207, 220);
            panel_contra.Size = new Size(178, 3);
            panel_contra.Location = new Point(241, 197);

            nombre_form.Controls.Add(panel_user);
            nombre_form.Controls.Add(panel_contra);

        }

        public static void propiedad_botonEntrar(Button btnEntrar)
        {
            Font fuente_btn = new Font("HP Simplified Hans", 14);
            btnEntrar.Font = fuente_btn;
            btnEntrar.ForeColor = Color.FromArgb(255, 255, 255);
            btnEntrar.BackColor = Color.FromArgb(18, 33, 63);
            btnEntrar.Size = new Size (178, 30);
            btnEntrar.Location = new Point(242, 225);
            btnEntrar.FlatStyle = FlatStyle.Popup;

        }

    }
}
