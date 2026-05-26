using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OleDb;

namespace Panaderiaelbotija6376149
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        string miConexion = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\MINEDUCYT\OneDrive\Escritorio\Profe Arcides\practica 5\CRUD2\Panaderia el Botija 6376149.accdb;";
        protected void Page_Load(object sender, EventArgs e)
        {
            // La primera vez que carga la página, muestra la lista de empleados
            if (!IsPostBack)
            {
                MostrarEmpleados();
            }
        }

        // Función reutilizable para llenar el GridView con los empleados reales de Access
        void MostrarEmpleados()
        {
            using (OleDbConnection con = new OleDbConnection(miConexion))
            {
                OleDbCommand cmd = new OleDbCommand("SELECT * FROM Empleado", con);
                OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvEmpleados.DataSource = dt;
                dgvEmpleados.DataBind();
            }
        }

        

        protected void btnSaveEmp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombreEmp.Text) || string.IsNullOrEmpty(txtTelefonoEmp.Text))
            {
                lblMensajeEmp.Text = "Por favor, llena los campos obligatorios.";
                return;
            }

            using (OleDbConnection con = new OleDbConnection(miConexion))
            {
                // Columnas limpias sin dos puntos según tu Access (NombreCompleto, Genero, Telefono, Cargo)
                string consulta = "INSERT INTO Empleado ([NombreCompleto:], [Genero:], [Telefono:], [Cargo:]) VALUES (?, ?, ?, ?)";
                using (OleDbCommand cmd = new OleDbCommand(consulta, con))
                {
                    cmd.Parameters.AddWithValue("?", txtNombreEmp.Text);
                    cmd.Parameters.AddWithValue("?", ddlGeneroEmp.SelectedValue);
                    cmd.Parameters.AddWithValue("?", txtTelefonoEmp.Text);
                    cmd.Parameters.AddWithValue("?", txtCargoEmp.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMensajeEmp.Text = "¡Empleado guardado con éxito!";
            MostrarEmpleados(); // Refresca la tabla automáticamente
        }

        protected void btnSearchEmp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIdEmp.Text))
            {
                lblMensajeEmp.Text = "Escribe el ID del empleado a buscar.";
                return;
            }

            using (OleDbConnection con = new OleDbConnection(miConexion))
            {
                string consulta = "SELECT * FROM Empleado WHERE [EmpleadoID:] = ?";
                using (OleDbCommand cmd = new OleDbCommand(consulta, con))
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("?", Convert.ToInt32(txtIdEmp.Text));

                    con.Open();
                    OleDbDataReader leer = cmd.ExecuteReader();

                    if (leer.Read())
                    {
                        // Asigna los valores guardados a tus cajas de texto
                        txtNombreEmp.Text = leer["NombreCompleto:"].ToString();
                        ddlGeneroEmp.SelectedValue = leer["Genero:"].ToString();
                        txtTelefonoEmp.Text = leer["Telefono:"].ToString();
                        txtCargoEmp.Text = leer["Cargo:"].ToString();

                        lblMensajeEmp.Text = "Empleado encontrado.";
                    }
                    else
                    {
                        lblMensajeEmp.Text = "No se encontró ningún empleado con ese ID.";
                    }
                }
            }
        }

        protected void btnUpdateEmp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIdEmp.Text))
            {
                lblMensajeEmp.Text = "Coloca el ID del empleado que deseas modificar.";
                return;
            }

            using (OleDbConnection con = new OleDbConnection(miConexion))
            {
                string consulta = "UPDATE Empleado SET NombreCompleto=?, Genero=?, Telefono=?, Cargo=? WHERE EmpleadoID=?";
                using (OleDbCommand cmd = new OleDbCommand(consulta, con))
                {
                    cmd.Parameters.AddWithValue("?", txtNombreEmp.Text);
                    cmd.Parameters.AddWithValue("?", ddlGeneroEmp.SelectedValue);
                    cmd.Parameters.AddWithValue("?", txtTelefonoEmp.Text);
                    cmd.Parameters.AddWithValue("?", txtCargoEmp.Text);
                    cmd.Parameters.AddWithValue("?", Convert.ToInt32(txtIdEmp.Text)); // El ID va al final por el WHERE

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMensajeEmp.Text = "¡Datos modificados correctamente!";
            MostrarEmpleados();
        }

        
        protected void btnDeleteEmp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIdEmp.Text))
            {
                lblMensajeEmp.Text = "Escribe el ID del empleado que quieres eliminar.";
                return;
            }

            using (OleDbConnection con = new OleDbConnection(miConexion))
            {
                string consulta = "DELETE FROM Empleado WHERE EmpleadoID = ?";
                using (OleDbCommand cmd = new OleDbCommand(consulta, con))
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("?", Convert.ToInt32(txtIdEmp.Text));

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMensajeEmp.Text = "Empleado eliminado de la base de datos.";
            MostrarEmpleados();
        }

        protected void btnShowEmp_Click(object sender, EventArgs e)
        
            {
                MostrarEmpleados();
                lblMensajeEmp.Text = "Lista de empleados actualizada.";
            }

        
        protected void btnNewEmp_Click(object sender, EventArgs e)
        {
            txtIdEmp.Text = "";
            txtNombreEmp.Text = "";
            ddlGeneroEmp.SelectedIndex = 0; // Regresa al "Seleccione..."
            txtTelefonoEmp.Text = "";
            txtCargoEmp.Text = "";
            lblMensajeEmp.Text = "Campos limpios listos para rellenar.";
        }
    }
    
}