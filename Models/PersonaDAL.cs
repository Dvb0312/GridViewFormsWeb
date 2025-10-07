using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace GridViewFormsWeb.Models
{
    /// <summary>
    /// Capa de Acceso a Datos para la entidad Persona
    /// </summary>
    public class PersonaDAL
    {
        private readonly string connectionString;

        public PersonaDAL()
        {
            connectionString = ConfigurationManager.ConnectionStrings["CRUDPersonasDB"].ConnectionString;
        }

        /// <summary>
        /// Obtiene todas las personas de la base de datos
        /// </summary>
        public List<Persona> ObtenerTodas()
        {
            List<Persona> personas = new List<Persona>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "sp_ObtenerPersonas";//"SELECT Id, Nombre, Email, Edad FROM Personas ORDER BY Id";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        personas.Add(new Persona(
                            Convert.ToInt32(reader["Id"]),
                            reader["Nombre"].ToString(),
                            reader["Email"].ToString(),
                            Convert.ToInt32(reader["Edad"])
                        ));
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener personas: " + ex.Message);
                }
            }
            return personas;
        }

        /// <summary>
        /// Obtiene una persona por su ID
        /// </summary>
        public Persona ObtenerPorId(int id)
        {
            Persona persona = null;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "sp_ObtenerPersonasPorId"; //" SELECT Id, Nombre, Email, Edad FROM Personas WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.CommandType= System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        persona = new Persona(
                            Convert.ToInt32(reader["Id"]),
                            reader["Nombre"].ToString(),
                            reader["Email"].ToString(),
                            Convert.ToInt32(reader["Edad"])
                        );
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener persona: " + ex.Message);
                }
            }

            return persona;
        }

        /// <summary>
        /// Inserta una nueva persona en la base de datos
        /// </summary>
        public int Insertar(Persona persona)
        {
            int filasAfectadas = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "sp_InsertarPersona";//@"INSERT INTO Personas (Nombre, Email, Edad) VALUES (@Nombre, @Email, @Edad)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", persona.Nombre);
                cmd.Parameters.AddWithValue("@Email", persona.Email);
                cmd.Parameters.AddWithValue("@Edad", persona.Edad);

                try
                {
                    conn.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627) // Violación de constraint UNIQUE
                    {
                        throw new Exception("El email ya existe en la base de datos");
                    }
                    throw new Exception("Error al insertar persona: " + ex.Message);
                }
            }

            return filasAfectadas;
        }

        /// <summary>
        /// Actualiza una persona existente
        /// </summary>
        public int Actualizar(Persona persona)
        {
            int filasAfectadas = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "sp_ActualizarPersona";//@"UPDATE Personas SET Nombre = @Nombre, Email = @Email, Edad = @Edad  WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", persona.Id);
                cmd.Parameters.AddWithValue("@Nombre", persona.Nombre);
                cmd.Parameters.AddWithValue("@Email", persona.Email);
                cmd.Parameters.AddWithValue("@Edad", persona.Edad);

                try
                {
                    conn.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627) // Violación de constraint UNIQUE
                    {
                        throw new Exception("El email ya existe en la base de datos");
                    }
                    throw new Exception("Error al actualizar persona: " + ex.Message);
                }
            }

            return filasAfectadas;
        }

        /// <summary>
        /// Elimina una persona por su ID
        /// </summary>
        public int Eliminar(int id)
        {
            int filasAfectadas = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "sp_EliminarPersona";//"DELETE FROM Personas WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                try
                {
                    conn.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al eliminar persona: " + ex.Message);
                }
            }

            return filasAfectadas;
        }

        /// <summary>
        /// Verifica si existe un email en la base de datos (excluyendo un ID específico)
        /// </summary>
        public bool ExisteEmail(string email, int idExcluir = 0)
        {
            bool existe = false;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Personas WHERE Email = @Email AND Id != @IdExcluir";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@IdExcluir", idExcluir);

                try
                {
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    existe = count > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al verificar email: " + ex.Message);
                }
            }

            return existe;
        }
    }
}
