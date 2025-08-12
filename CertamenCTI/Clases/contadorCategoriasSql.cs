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
namespace CertamenCTI.Clases
{
    class contadorCategoriasSql
    {
        conexionBaseDatos instanciaConn = new conexionBaseDatos();
        public int CantidadAspectos(string ctg)
        {
            try
            {
                using (MySqlConnection conn = instanciaConn.entrarDB())
                {
                    string consultaObtenerCantdidadAspectos =
                        $"SELECT COUNT(*) AS CantidadAspectos " +
                        $"FROM information_schema.columns " +
                        $"WHERE table_name = 'puntos_ctg_As_{ctg}' " +
                        $"AND column_name LIKE 'aspecto%'";

                    MySqlCommand commad = new MySqlCommand(consultaObtenerCantdidadAspectos, conn);
                    int cantidadAspectos = Convert.ToInt32(commad.ExecuteScalar());
                    // Haces algo con la cantidad de aspectos obtenida
                    return cantidadAspectos;
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Error en el método CantidadAspectos: {ex.Message}. ", "Error de codificación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }
        public byte[] obtenerImagen(int indice)
        {
            try
            {
                MySqlConnection conn = null;
                using (conn = instanciaConn.entrarDB())
                {
                    string consulta = $"SELECT Imagen FROM Img_ctg_general WHERE nombre = @Nombre LIMIT 1";
                    string nombreImagen = obtenerNumIndiceIMG(indice);
                    using (MySqlCommand command = new MySqlCommand(consulta, conn))
                    {
                        command.Parameters.AddWithValue("@Nombre", nombreImagen);
                        using (MySqlDataReader leerImg = command.ExecuteReader(CommandBehavior.SequentialAccess))
                        {
                            if (leerImg.Read())
                            {
                                if (!leerImg.IsDBNull(leerImg.GetOrdinal("imagen")))
                                {
                                    int indiceImg = leerImg.GetOrdinal("imagen");
                                    byte[] bitImagen = (byte[])leerImg.GetValue(indiceImg);
                                    if (bitImagen != null || bitImagen.Length > 0)
                                    {
                                        return bitImagen;
                                    }
                                    else
                                    {
                                        return null;
                                    }

                                }
                                else
                                {
                                    MessageBox.Show($"imagen no encontrada", "Error Codificacion", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                    return null;
                                }
                            }
                            else
                            {
                                return null;
                            }
                        }
                    }
                }
            }
            catch (MySqlException error)
            {
                MessageBox.Show($"Error Metho buscarIndiceactual: {error.Message}. ", "Error Codificacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
        private string obtenerNumIndiceIMG(int indice)
        {
            try
            {
                MySqlConnection conn = null;
                using (conn = instanciaConn.entrarDB())
                {
                    string consultaNombreNumero = $"SELECT nombre FROM Img_ctg_general WHERE nombre LIKE @Nombre ORDER BY nombre LIMIT 1";

                    using (MySqlCommand command = new MySqlCommand(consultaNombreNumero, conn))
                    {
                        command.Parameters.AddWithValue("@Nombre", $"{indice}%");
                        object resultado = command.ExecuteScalar();
                        return resultado != null ? resultado.ToString() : string.Empty;

                    }
                }
            }
            catch (MySqlException Error)
            {
                MessageBox.Show($"Error Metho obtenerNumIndice: {Error.Message}. ", "Error Codificacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }
        public string obtenerDescripciones(int indice)
        {
            MySqlConnection conn = null;
            try
            {
                conexionBaseDatos instaciaConn = new conexionBaseDatos();
                string descripcionObtenida = "";
                using (conn = instanciaConn.entrarDB())
                {

                    string consultaObtenerDescripciones = "SELECT descripcion FROM descrip_ctg_general WHERE nombre_candidata = @nombre LIMIT 1";
                    string obtenerNombreOrdenado = obtenerNumIndiceDescripciones(indice);
                    using (MySqlCommand command = new MySqlCommand(consultaObtenerDescripciones, conn))
                    {
                        command.Parameters.AddWithValue("@nombre", obtenerNombreOrdenado);
                        using (MySqlDataReader leerDescripcion = command.ExecuteReader(CommandBehavior.SequentialAccess))
                        {
                            if (leerDescripcion.Read())
                            {
                                if (leerDescripcion.IsDBNull(0))
                                {
                                    descripcionObtenida = leerDescripcion.GetString(0);
                                    return descripcionObtenida;
                                }
                                else
                                {
                                    return null;
                                }
                            }
                            else
                            {
                                Console.WriteLine("erro al obtener la descripcion de la base de datos ");
                                return null;
                            }
                        }
                    }
                }

            }
            catch (MySqlException error)
            {
                MessageBox.Show($"Error Metho buscarIndiceactual descricipciones : {error.Message}. ", "Error Codificacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            finally
            {

                conn?.Close();

            }
        }
        public string obtenerNumIndiceDescripciones(int indiceNom)
        {
            MySqlConnection conn = null;

            try
            {
                using (conn = instanciaConn.entrarDB())
                {
                    string ConsultaNombreNumeroDescrip = $"SELECT descripcion FROM descrip_ctg_general WHERE nombre_candidata LIKE @nombre ORDER BY nombre_candidata LIMIT 1";
                    using (MySqlCommand command = new MySqlCommand(ConsultaNombreNumeroDescrip, conn))
                    {
                        command.Parameters.AddWithValue("@nombre", $"{indiceNom}%");
                        object resultado = command.ExecuteScalar();
                        return resultado != null ? resultado.ToString() : string.Empty;
                    }
                }
            }
            catch (MySqlException Error)
            {
                MessageBox.Show($"Error Metho obtenerNumIndice descrpciones : {Error.Message}. ", "Error Codificacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }
        public string NombreCandidata(int indice)
        {
            try
            {
                string nomCand;
                MySqlConnection conn = null;
                using (conn = instanciaConn.entrarDB())
                {
                    string consulta = "SELECT nombre FROM nombreCandidatas WHERE nombre LIKE @Nom ORDER BY nombre LIMIT 1";
                    using (MySqlCommand command = new MySqlCommand(consulta, conn))
                    {
                        command.Parameters.AddWithValue("@Nom", $"{indice}%");
                        using (MySqlDataReader leer = command.ExecuteReader())
                        {
                            if (leer.Read())
                            {
                                nomCand = leer.GetString(0);
                                return nomCand;
                            }
                            else
                            {
                                return null;
                            }
                        }
                    }
                }
            }
            catch (MySqlException Error)
            {
                MessageBox.Show($"Error: nombre candidatas contador {Error}");
                return null;
            }
        }
        public string NombreCandidataFinalistas(int indice)
        {
            string nombreCAnd = "";
            try
            {
                MySqlConnection Conn = null;
                using (Conn = instanciaConn.entrarDB())
                {
                    string consulta = "SELECT nombre, lugarContador FROM nombreCandidatas WHERE semiFinal ='si' AND lugarContador = @contador LIMIT 1 ";
                    using (MySqlCommand command = new MySqlCommand(consulta, Conn))
                    {
                        command.Parameters.AddWithValue("@contador", indice);
                        using (MySqlDataReader leer = command.ExecuteReader())
                        {
                            if (leer.Read())
                            {
                                nombreCAnd = leer.GetString(0);
                                return nombreCAnd;
                            }
                            else
                            {
                                return null;
                            }
                        }
                    }
                }
            }
            catch (MySqlException Error)
            {
                MessageBox.Show("Error en el metodo ObtenerFinalistas class: contadorCategoriasSql" + Error);
                return null;
            }
        }
        public string ObtenerDescripFinalistas(int indice)
        {
            string nombreCandidata = NombreCandidataFinalistas(indice);
            string descripcion = "";
            try
            {
                MySqlConnection Conn = null;
                using (Conn = instanciaConn.entrarDB())
                {
                    string consulta = "SELECT descripcion FROM descrip_ctg_general WHERE semiFinal = 'si' AND lugarContador = @indice LIMIT 1";
                    using (MySqlCommand command = new MySqlCommand(consulta, Conn))
                    {
                        command.Parameters.AddWithValue("@indice", indice);
                        using (MySqlDataReader leer = command.ExecuteReader())
                        {
                            if (leer.Read())
                            {
                                descripcion = leer.GetString(0); // Obtener la descripción
                                return descripcion;
                            }
                            else
                            {
                                return null; // No se encontró ninguna descripción para el índice especificado
                            }
                        }
                    }
                }
            }
            catch (MySqlException Error)
            {
                MessageBox.Show($" Error en el metodo ObtenerDescripFinalistas class: contadorCategoriasSql{Error}");
                return null;
            }
        }
        public byte[] obtenerImagenFinalistas(int indice)
        {
            try
            {
                byte[] bitImagen = null;
                using (MySqlConnection Conn = instanciaConn.entrarDB())
                {
                    string consulta = "SELECT Imagen FROM Img_ctg_general WHERE semiFinal = 'si' AND lugarContador = @indice LIMIT 1";

                    using (MySqlCommand command = new MySqlCommand(consulta, Conn))
                    {
                        command.Parameters.AddWithValue("@indice", indice);
                        using (MySqlDataReader leerImg = command.ExecuteReader(CommandBehavior.SequentialAccess))
                        {
                            if (leerImg.Read())
                            {
                                if (!leerImg.IsDBNull(leerImg.GetOrdinal("imagen")))
                                {
                                    int indiceImg = leerImg.GetOrdinal("imagen");
                                    if (!leerImg.IsDBNull(indiceImg))
                                    {
                                        bitImagen = (byte[])leerImg.GetValue(indiceImg);
                                    }
                                }
                            }
                        }
                    }
                }
                return bitImagen;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Error al obtener la imagen: {ex.Message}");
                return null;
            }

        }
    }
}


