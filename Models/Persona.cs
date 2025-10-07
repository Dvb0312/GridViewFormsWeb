using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GridViewFormsWeb.Models
{
    [Serializable]
    public class Persona
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public int Edad { get; set; }

        public Persona()
        {
        }

        public Persona(int id, string nombre, string email, int edad)
        {
            Id = id;
            Nombre = nombre;
            Email = email;
            Edad = edad;
        }
    }
}