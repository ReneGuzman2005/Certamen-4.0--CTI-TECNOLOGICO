using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Linq.Expressions;
using CertamenCTI.Clases;
using CertamenCTI.Clases.Clases_Propiedades;

namespace CertamenCTI.Formularios
{
    public partial class SemiFinal : Form
    {
        private TrackBar[] rangos;
        private Label[] labels;
        private Label[] labesNumRang;
        public SemiFinal()
        {
            InitializeComponent();
            rangos = new TrackBar[] { rangoPt12, rangoPt22, rangoPt32, rangoPt42, rangoPt52 };
            labels = new Label[] { lbAspecto12, lbAspecto22, lbAspecto32, lbAspecto42, lbAspecto52 };
            labesNumRang = new Label[] { RangNum12, RangNum22, RangNum32, RangNum42, RangNum52 };

        }
        
        public string ctg = "";
        private int indice = 1;
        public string nombre = Clases.NombreJurado.NombreUsuario;
        private string NombreCandidata;
        Clases.contadorCategoriasSql contador = new Clases.contadorCategoriasSql();
        Clases.insertarPuntos puntos = new Clases.insertarPuntos();
        VariosOtros cantidadCandidatas = new VariosOtros();
        private void Inicio_Load(object sender, EventArgs e)
        {
            label1_Click(sender, e);
            lbJuradoNom.Visible = true;
            lbJuradoNom.Visible = true;
            for (int i = 0; i < 4; i++)
            {
                rangos[i].Value = 0;

            }
            byte[] bitImagen = contador.obtenerImagenFinalistas(indice);
            string descripcionObtenida = contador.ObtenerDescripFinalistas(indice);
            NombreCandidata = contador.NombreCandidataFinalistas(indice);
            lbNombreCand2.Text = NombreCandidata;
            this.WindowState = FormWindowState.Maximized;
            using (MemoryStream ms = new MemoryStream(bitImagen))
            {
                imgCandidata2.Image = Image.FromStream(ms);
                imgCandidata2.SizeMode = PictureBoxSizeMode.StretchImage;
                RitchdescripCandidata2.Text = descripcionObtenida;
            }
            try
            {
                if (bitImagen != null)
                {
                    lbCtg2.Text = categorias[0];
                    if (lbCtg2.Text == "Traje de Epoca")
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            labels[i].Text = lbDescripTrajeEpoca[i];
                        }
                    }
                }
                else
                {
                    // Manejo de la situación cuando no se encuentra la imagen
                    MessageBox.Show("La imagen no pudo ser recuperada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la imagen: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //----------------------------------------------------
            string rutaDirectorio = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "usuario");
            string rutaTxtNombreJurado = Path.Combine(rutaDirectorio, "usuario");

            if (File.Exists(rutaTxtNombreJurado))
            {
                string contenidoArchivo;
                using (StreamReader reader = new StreamReader(rutaTxtNombreJurado))
                {
                    contenidoArchivo = reader.ReadToEnd();
                    lbJuradoNom.Text = contenidoArchivo;
                }

            }
            else
            {
                MessageBox.Show("El archivo no existe.");
            }

            //PASO DE ARGUMENTOS A LA CLASE Modific_Inicio

            Modific_Inicio.propiedad_form_inicio(this);
            Modific_Inicio.propiedad_Label_ctg_inicio(lbCtg2, lbAspecto12, lbAspecto22, lbAspecto32, lbAspecto42, lbAspecto52,
                                                      lbNombreCand2, lbJuradoNom, RangNum12, RangNum22, RangNum32,
                                                      RangNum42, RangNum52);
            //Modific_Inicio.propiedad_panel_ctg_inicio(panel_color1, panel_color2);
            Modific_Inicio.propiedad_trackbar_inicio(rangoPt12, rangoPt22, rangoPt32, rangoPt42, rangoPt52);
            Modific_Inicio.propiedad_botonConfirmar(button12);
            Modific_Inicio.propiedad_richCTG(RitchdescripCandidata2);
            Modific_Inicio.propiedad_paneles_inicio(panel_ctg2, panel_aspectos2, panel_candidata2, panel_nomJurado2, panel_btn2);



        }
        private int indiceCategoriasArray = 0;
        private int contadorClick = 0;
        private int CantidadCandidatasObtenidasDTB = 0;
        private int cantidadAspectos = 0;
        private string[] categorias = {"Traje de Epoca", "Pregunta Final", "---Completado Certamen---" };
        private string[] categoriasDTB = {"trajeEpoca", "preguntaFinal" };
        private string CtgDtb = "trajeEpoca";
        //traje de epoca
        private string[] lbDescripTrajeEpoca = { "Tematica del traje","Pasarela","Tocado/Peinado","Elementos/Accesorios","Desempeño Escenico"};
        //final
        private string[] lbDescrippreguntaFinal = { "Espontaneidad", "Calidad de respuesta","Expresion facial","Dominio de Ecenario", };
        private void button1_Click(object sender, EventArgs e)
        {
            lbNombreCand2.Visible = true;
            try
            {

                if (MessageBox.Show("¿Esta seguro de ese puntaje?", "CONFIRMAR", MessageBoxButtons.YesNo, MessageBoxIcon.Stop) == DialogResult.Yes)
                {
                        int Rpt1 = rangoPt12.Value;
                        int Rpt2 = rangoPt22.Value;
                        int Rpt3 = rangoPt32.Value;
                        int Rpt4 = rangoPt42.Value;
                        int Rpt5 = rangoPt52.Value;
                        string user = lbJuradoNom.Text;
                        contadorClick++;
                        puntos.aspectos(user, CtgDtb, NombreCandidata, Rpt1, Rpt2, Rpt3, Rpt4, Rpt5);
                        indice++;
                        NombreCandidata = contador.NombreCandidataFinalistas(indice);
                        lbNombreCand2.Text = NombreCandidata;


                        rangoPt12.Value = 0;
                        rangoPt22.Value = 0;
                        rangoPt32.Value = 0;
                        rangoPt42.Value = 0;
                        rangoPt52.Value = 0;
                        for (int i = 0; i < 5; i++)
                        {
                            labesNumRang[i].Text = "-";
                        }

                        //------------------------------------------------------CONTADORES-------------------------------------------------------------------------
                        CantidadCandidatasObtenidasDTB = Convert.ToInt32(cantidadCandidatas.obtenerCantidadFinalistas());
                        if (contadorClick == CantidadCandidatasObtenidasDTB)
                        {
                            indice = 1;
                            contadorClick = 0;
                            NombreCandidata = contador.NombreCandidataFinalistas(indice);
                            lbNombreCand2.Text = NombreCandidata;

                            indiceCategoriasArray++;

                            if (indiceCategoriasArray >= categorias.Length)
                            {
                                indiceCategoriasArray = 0;
                            }
                            lbCtg2.Text = categorias[indiceCategoriasArray];
                            CtgDtb = Convert.ToString(categoriasDTB[indiceCategoriasArray]);
                            cantidadAspectos = contador.CantidadAspectos(CtgDtb);
                            // fase de pruebas
                            for (int i = 0; i < 5; i++)
                            {
                                labesNumRang[i].Visible = false;
                                rangos[i].Visible = false;
                                labels[i].Visible = false;
                            }
                            //Pin up
                            if (lbCtg2.Text == "Traje de Epoca")
                            {
                                for (int i = 0; i < cantidadAspectos; i++)
                                {
                                    labesNumRang[i].Visible = true;
                                    rangos[i].Visible = true;
                                    labels[i].Visible = true;
                                    labels[i].Text = lbDescripTrajeEpoca[i];
                                }
                            }
                            //Pregunta final
                            if (lbCtg2.Text == "Pregunta Final")
                            {
                                for (int i = 0; i < cantidadAspectos; i++)
                                {
                                    labesNumRang[i].Visible = true;
                                    rangos[i].Visible = true;
                                    labels[i].Visible = true;
                                    labels[i].Text = lbDescrippreguntaFinal[i];
                                }
                            }

                        }

                        byte[] imagenBytes = contador.obtenerImagenFinalistas(indice); // Obtén la imagen en forma de arreglo de bytes
                        string descripcionObtenida = contador.ObtenerDescripFinalistas(indice);
                        if (imagenBytes != null && imagenBytes.Length > 0 && !string.IsNullOrEmpty(descripcionObtenida))
                        {

                            using (MemoryStream ms = new MemoryStream(imagenBytes))
                            {
                                imgCandidata2.Image = Image.FromStream(ms);
                                imgCandidata2.SizeMode = PictureBoxSizeMode.StretchImage;
                                RitchdescripCandidata2.Text = descripcionObtenida;
                            }
                        }
                        else
                        {
                            MessageBox.Show("La imagen no pudo ser recuperada o descripcion", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    
                }

            }
            catch (Exception error)
            {
                MessageBox.Show($"Error inicio Meter puntos: {error.Message}. ", "Error Codificacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        void EsconderAspectos()
        {
            for (int i = 0; i < 5; i++)
            {
                labesNumRang[i].Visible = false;
                rangos[i].Visible = false;
                labels[i].Visible = false;
            }
        }
        private void pbx_salida_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
        private void lbNoJurado_Click(object sender, EventArgs e)
        {

        }
        private void descripCandidata_TextChanged(object sender, EventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void rangoPt1_Scroll(object sender, EventArgs e)
        {
            RangNum12.Text = rangoPt12.Value.ToString();
        }

        private void rangoPt2_Scroll(object sender, EventArgs e)
        {
            RangNum22.Text = rangoPt22.Value.ToString();

        }

        private void rangoPt3_Scroll(object sender, EventArgs e)
        {
            RangNum32.Text = rangoPt32.Value.ToString();

        }
        private void trackBar4_Scroll(object sender, EventArgs e)
        {
            RangNum42.Text = rangoPt42.Value.ToString();

        }

        private void rangoPt5_Scroll(object sender, EventArgs e)
        {
            RangNum52.Text = rangoPt52.Value.ToString();

        }

        private void ctgInicio_Resize(object sender, EventArgs e)
        {


        }

        private void imgCandidata_Click(object sender, EventArgs e)
        {

        }

        private void panel_candidata_Paint(object sender, PaintEventArgs e)
        {

        }

    }

}