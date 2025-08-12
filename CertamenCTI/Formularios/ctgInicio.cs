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
    public partial class ctgInicio : Form
    {
        private TrackBar[] rangos;
        private Label[] labels;
        private Label[] labesNumRang;
        public ctgInicio()
        {
            InitializeComponent();
            rangos = new TrackBar[] { rangoPt1, rangoPt2, rangoPt3, rangoPt4, rangoPt5 };
            labels = new Label[] { lbAspecto1, lbAspecto2, lbAspecto3, lbAspecto4, lbAspecto5 };
            labesNumRang = new Label[] { RangNum1, RangNum2, RangNum3, RangNum4, RangNum5 };

        }
        
        public string ctg = "";
        private int indice = 1;
        public string nombre = Clases.NombreJurado.NombreUsuario;
        private string NombreCandidata;
        Clases.contadorCategoriasSql contador = new Clases.contadorCategoriasSql();
        Clases.insertarPuntos puntos = new Clases.insertarPuntos();
        VariosOtros cantidadCandidatas = new VariosOtros();
        Clases.contadorCategoriasSql CandtidadAspectos = new Clases.contadorCategoriasSql();

        private void Inicio_Load(object sender, EventArgs e)
        {
            label1_Click(sender, e);
            lbJuradoNom.Visible = true;
            lbJuradoNom.Visible = true;
            for (int i = 0; i < 4; i++)
            {
                rangos[i].Value = 0;

            }
            byte[] bitImagen = contador.obtenerImagen(indice);
            string descripcionObtenida = contador.obtenerNumIndiceDescripciones(indice);
            NombreCandidata = contador.NombreCandidata(indice);
            lbNombreCand.Text = NombreCandidata;
            this.WindowState = FormWindowState.Maximized;
            using (MemoryStream ms = new MemoryStream(bitImagen))
            {
                imgCandidata.Image = Image.FromStream(ms);
                imgCandidata.SizeMode = PictureBoxSizeMode.StretchImage;
                RitchdescripCandidata.Text = descripcionObtenida;
            }
            try
            {
                if (bitImagen != null)
                {
                    lbCtg.Text = categorias[0];
                    //fantasia
                    if (lbCtg.Text == "Traje de fantasia")
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            labels[i].Text = lbDescripfantasia[i];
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
            Modific_Inicio.propiedad_Label_ctg_inicio(lbCtg, lbAspecto1, lbAspecto2, lbAspecto3, lbAspecto4, lbAspecto5,
                                                      lbNombreCand, lbJuradoNom, RangNum1, RangNum2, RangNum3,
                                                      RangNum4, RangNum5);
            //Modific_Inicio.propiedad_panel_ctg_inicio(panel_color1, panel_color2);
            Modific_Inicio.propiedad_trackbar_inicio(rangoPt1, rangoPt2, rangoPt3, rangoPt4, rangoPt5);
            Modific_Inicio.propiedad_botonConfirmar(button1);
            Modific_Inicio.propiedad_richCTG(RitchdescripCandidata);
            Modific_Inicio.propiedad_paneles_inicio(panel_ctg, panel_aspectos, panel_candidata, panel_nomJurado, panel_btn);



        }
        private int indiceCategoriasArray = 0;
        private int contadorClick = 0;
        private int CantidadCandidatasObtenidasDTB = 0;
        private int cantidadAspectos = 0;
        private int CantidadCandidatasFinales= 0;
        private string[] categorias = { "Traje de fantasia", "Traje de Deportes", "Vestido Casual", "Traje de Noche", "Traje de Epoca", "Pregunta Final", "---Completado Certamen---" };
        private string[] categoriasDTB = { "fantasia", "deportes", "vestidoCasual", "trajeNoche", "trajeEpoca", "preguntaFinal" };
        private string CtgDtb = "fantasia";
        //fantasia
        private string[] lbDescripfantasia = { "Proyección Escénica", "Elegancia", "Expresion Facial", "Modelaje", "Expresión Oral" };
        //deporte
        private string[] lbDescripdeporte = { "Proyección Escénica", "Elegancia", "Expresion Facial", "Modelaje"};
        //casual
        private string[] lbDescriptrajecasual = { "Proyección Escénica", "Elegancia", "Expresión facial", "Modelaje" };
        //noche
        private string[] lbDescriptrajenoche = { "Proyección Escénica", "Elegancia", "Expresion Facial", "Modelaje", "Mensaje" };
        //traje de epoca
        private string[] lbDescripTrajeEpoca = { "Tematica del traje","Pasarela","Tocado/Peinado","Elementos/Accesorios","Desempeño Escenico"};
        //final
        private string[] lbDescrippreguntaFinal = { "Espontaneidad", "Calidad de respuesta","Expresion facial","Dominio de Ecenario", };
        private void button1_Click(object sender, EventArgs e)
        {
            lbNombreCand.Visible = true;
            try
            {

                if (MessageBox.Show("¿Esta seguro de ese puntaje?", "CONFIRMAR", MessageBoxButtons.YesNo, MessageBoxIcon.Stop) == DialogResult.Yes)
                {

                    if (lbCtg.Text == "Traje de fantasia" || lbCtg.Text == "Traje de Deportes" || lbCtg.Text == "Vestido Casual" || lbCtg.Text == "Traje de Noche")
                    {


                        int Rpt1 = rangoPt1.Value;
                        int Rpt2 = rangoPt2.Value;
                        int Rpt3 = rangoPt3.Value;
                        int Rpt4 = rangoPt4.Value;
                        int Rpt5 = rangoPt5.Value;
                        string user = lbJuradoNom.Text;
                        contadorClick++;
                        puntos.aspectos(user, CtgDtb, NombreCandidata, Rpt1, Rpt2, Rpt3, Rpt4, Rpt5);
                        indice++;
                        NombreCandidata = contador.NombreCandidata(indice);
                        lbNombreCand.Text = NombreCandidata;


                        rangoPt1.Value = 0;
                        rangoPt2.Value = 0;
                        rangoPt3.Value = 0;
                        rangoPt4.Value = 0;
                        rangoPt5.Value = 0;
                        for (int i = 0; i < 5; i++)
                        {
                            labesNumRang[i].Text = "-";
                        }

                        //------------------------------------------------------CONTADORES-------------------------------------------------------------------------
                        CantidadCandidatasObtenidasDTB = Convert.ToInt32(cantidadCandidatas.obtenerCantidadCandidatas());
                        if (contadorClick == CantidadCandidatasObtenidasDTB)
                        {
                            indice = 1;
                            contadorClick = 0;
                            NombreCandidata = contador.NombreCandidata(indice);
                            lbNombreCand.Text = NombreCandidata;

                            indiceCategoriasArray++;

                            if (indiceCategoriasArray >= categorias.Length)
                            {
                                indiceCategoriasArray = 0;
                            }
                            lbCtg.Text = categorias[indiceCategoriasArray];
                            CtgDtb = Convert.ToString(categoriasDTB[indiceCategoriasArray]);
                            cantidadAspectos = contador.CantidadAspectos(CtgDtb);
                            // fase de pruebas
                            for (int i = 0; i < 5; i++)
                            {
                                labesNumRang[i].Visible = false;
                                rangos[i].Visible = false;
                                labels[i].Visible = false;
                            }
                            //fantasia
                            if (lbCtg.Text == "Traje de fantasia")
                            {
                                for (int i = 0; i < cantidadAspectos; i++)
                                {
                                    labesNumRang[i].Visible = true;
                                    rangos[i].Visible = true;
                                    labels[i].Visible = true;
                                    labels[i].Text = lbDescripfantasia[i];
                                }
                            }
                            //Deportes
                            if (lbCtg.Text == "Traje de Deportes")
                            {
                                for (int i = 0; i < cantidadAspectos; i++)
                                {

                                    labesNumRang[i].Visible = true;
                                    rangos[i].Visible = true;
                                    labels[i].Visible = true;
                                    labels[i].Text = lbDescripdeporte[i];
                                }
                            }
                            //Casual
                            if (lbCtg.Text == "Vestido Casual")
                            {
                                for (int i = 0; i < cantidadAspectos; i++)
                                {
                                    labesNumRang[i].Visible = true;
                                    rangos[i].Visible = true;
                                    labels[i].Visible = true;
                                    labels[i].Text = lbDescriptrajecasual[i];
                                }
                            }
                            //Noche
                            if (lbCtg.Text == "Traje de Noche")
                            {
                                for (int i = 0; i < cantidadAspectos; i++)
                                {
                                    labesNumRang[i].Visible = true;
                                    rangos[i].Visible = true;
                                    labels[i].Visible = true;
                                    labels[i].Text = lbDescriptrajenoche[i];
                                }
                            }
                            //Pin up
                            if (lbCtg.Text == "Traje de Epoca")
                            {
                                if (MessageBox.Show("Se cambiara A las Semifinales","Confirmar",MessageBoxButtons.YesNo,MessageBoxIcon.Information)==DialogResult.Yes)
                                {
                                    Formularios.SemiFinal semiFinalForm = new SemiFinal();

                                    semiFinalForm.ShowDialog();

                                    semiFinalForm.Hide();
                                }
                      
                                
                            }

                        }

                        byte[] imagenBytes = contador.obtenerImagen(indice); // Obtén la imagen en forma de arreglo de bytes
                        string descripcionObtenida = contador.obtenerNumIndiceDescripciones(indice);
                        if (imagenBytes != null && imagenBytes.Length > 0 && !string.IsNullOrEmpty(descripcionObtenida))
                        {

                            using (MemoryStream ms = new MemoryStream(imagenBytes))
                            {
                                imgCandidata.Image = Image.FromStream(ms);
                                imgCandidata.SizeMode = PictureBoxSizeMode.StretchImage;
                                RitchdescripCandidata.Text = descripcionObtenida;
                            }
                        }
                        else
                        {
                            MessageBox.Show("La imagen no pudo ser recuperada o descripcion", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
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
            RangNum1.Text = rangoPt1.Value.ToString();
        }

        private void rangoPt2_Scroll(object sender, EventArgs e)
        {
            RangNum2.Text = rangoPt2.Value.ToString();

        }

        private void rangoPt3_Scroll(object sender, EventArgs e)
        {
            RangNum3.Text = rangoPt3.Value.ToString();

        }
        private void trackBar4_Scroll(object sender, EventArgs e)
        {
            RangNum4.Text = rangoPt4.Value.ToString();

        }

        private void rangoPt5_Scroll(object sender, EventArgs e)
        {
            RangNum5.Text = rangoPt5.Value.ToString();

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