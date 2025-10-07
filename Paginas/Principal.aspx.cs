using GridViewFormsWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GridViewFormsWeb.Paginas
{
    public partial class Principal : System.Web.UI.Page
    { 
        private PersonaDAL personaDAL = new PersonaDAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarGridView();
            }
        }

        private void CargarGridView()
        {
            try
            {
                gvPersonas.DataSource = personaDAL.ObtenerTodas();
                gvPersonas.DataBind();
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al cargar datos: " + ex.Message, false);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    int id = Convert.ToInt32(hfPersonaId.Value);
                    string nombre = txtNombre.Text.Trim();
                    string email = txtEmail.Text.Trim();
                    int edad = Convert.ToInt32(txtEdad.Text);

                    if (id == 0)
                    {
                        // Agregar nueva persona
                        Persona nuevaPersona = new Persona(0, nombre, email, edad);
                        personaDAL.Insertar(nuevaPersona);

                        MostrarMensaje("Persona agregada exitosamente", true);
                    }
                    else
                    {
                        // Editar persona existente
                        Persona persona = new Persona(id, nombre, email, edad);
                        personaDAL.Actualizar(persona);

                        MostrarMensaje("Persona actualizada exitosamente", true);
                    }

                    LimpiarFormulario();
                    CargarGridView();
                }
                catch (Exception ex)
                {
                    MostrarMensaje("Error al guardar: " + ex.Message, false);
                }
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        protected void gvPersonas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Editar")
            {
                try
                {
                    Persona persona = personaDAL.ObtenerPorId(id);
                    if (persona != null)
                    {
                        hfPersonaId.Value = persona.Id.ToString();
                        txtNombre.Text = persona.Nombre;
                        txtEmail.Text = persona.Email;
                        txtEdad.Text = persona.Edad.ToString();

                        lblTituloFormulario.Text = "Editar Persona";
                        btnGuardar.Text = "Actualizar";
                        btnCancelar.Visible = true;

                        // Scroll al formulario
                        ScriptManager.RegisterStartupScript(this, GetType(), "ScrollToForm",
                            "window.scrollTo(0, 0);", true);
                    }
                }
                catch (Exception ex)
                {
                    MostrarMensaje("Error al cargar persona: " + ex.Message, false);
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                try
                {
                    personaDAL.Eliminar(id);
                    CargarGridView();
                    MostrarMensaje("Persona eliminada exitosamente", true);
                }
                catch (Exception ex)
                {
                    MostrarMensaje("Error al eliminar: " + ex.Message, false);
                }
            }
        }

        private void LimpiarFormulario()
        {
            hfPersonaId.Value = "0";
            txtNombre.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtEdad.Text = string.Empty;

            lblTituloFormulario.Text = "Agregar Nueva Persona";
            btnGuardar.Text = "Guardar";
            btnCancelar.Visible = false;

            lblMensaje.Visible = false;
        }

        private void MostrarMensaje(string mensaje, bool esExito)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = esExito ? "message message-success" : "message message-error";
            lblMensaje.Visible = true;
        }
    }
}