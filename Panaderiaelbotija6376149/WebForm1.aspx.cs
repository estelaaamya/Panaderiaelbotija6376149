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
    public partial class WebForm1 : System.Web.UI.Page
    {
        // AQUÍ DEBES PONER TU VARIABLE CON TU RUTA REAL
        string miConexion = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\MINEDUCYT\OneDrive\Escritorio\Profe Arcides\practica 5\CRUD2\Panaderia el Botija 6376149.accdb;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MostrarInventario();
            }
        }

        void MostrarInventario()
        {
            using (OleDbConnection con = new OleDbConnection(miConexion))
            {
                OleDbCommand cmd = new OleDbCommand("SELECT * FROM Producto", con);
                OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProductos.DataSource = dt;
                dgvProductos.DataBind();
            }
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtPrecio.Text) || string.IsNullOrEmpty(txtStock.Text))
            {
                lblMensaje.Text = "Por favor, llena todos los campos.";
                return;
            }

            using (OleDbConnection con = new OleDbConnection(miConexion))
            {
                
                string consulta = "INSERT INTO Producto ([Nombre:], [TipoPan:], [Precio:], [Stock:]) VALUES (?, ?, ?, ?)";

                using (OleDbCommand cmd = new OleDbCommand(consulta, con))
                {
                    cmd.Parameters.AddWithValue("@NombreProducto", txtNombre.Text);

                    string tipo = rbDulce.Checked ? "Dulce" : "Salado";
                    cmd.Parameters.AddWithValue("@TipoPan", tipo);

                    cmd.Parameters.AddWithValue("@Precio", Convert.ToDecimal(txtPrecio.Text));
                    cmd.Parameters.AddWithValue("@Stock", Convert.ToInt32(txtStock.Text));

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMensaje.Text = "¡Producto guardado con éxito!";
            MostrarInventario();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            // 1. Validar que no dejen el ID vacío
            if (string.IsNullOrEmpty(txtId.Text))
            {
                lblMensaje.Text = "Escribe un ID para buscar.";
                return;
            }

            using (OleDbConnection con = new OleDbConnection(miConexion))
            {
                // 2. Consulta limpia usando el signo '?' para el parámetro
                string consulta = "SELECT * FROM Producto WHERE [ProductoID:] = ?";

                using (OleDbCommand cmd = new OleDbCommand(consulta, con))
                {
                    // 3. Limpiamos parámetros previos para evitar conflictos y agregamos el ID
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("?", Convert.ToInt32(txtId.Text));

                    con.Open();
                    OleDbDataReader leer = cmd.ExecuteReader();

                    // 4. Si encuentra el registro, rellena los controles usando los nombres de tu Access
                    if (leer.Read())
                    {
                        txtNombre.Text = leer["Nombre:"].ToString();
                        txtPrecio.Text = leer["Precio:"].ToString();
                        txtStock.Text = leer["Stock:"].ToString(); // Cambiado a Stock tal como está tu tabla
                        

                        // Configura los RadioButtons según el tipo de pan
                        if (leer["TipoPan:"].ToString() == "Dulce")
                        {
                            rbDulce.Checked = true;
                            rbSalado.Checked = false;
                        }
                        else
                        {
                            rbSalado.Checked = true;
                            rbDulce.Checked = false;
                        }

                        lblMensaje.Text = "Producto encontrado con éxito.";
                    }
                    else
                    {
                        lblMensaje.Text = "No existe ningún producto con ese ID.";
                    }
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                lblMensaje.Text = "Coloca el ID del producto que deseas modificar.";
                return;
            }

            using (OleDbConnection con = new OleDbConnection(miConexion))
            {
                // Ajustados los nombres con dos puntos para que coincidan con tu Access
                string consulta = "UPDATE Producto SET [Nombre:]=?, [TipoPan:]=?, Precio=?, Stock=? WHERE ProductoID=?";
                using (OleDbCommand cmd = new OleDbCommand(consulta, con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                    string tipo = rbDulce.Checked ? "Dulce" : "Salado";
                    cmd.Parameters.AddWithValue("@TipoPan", tipo);
                    cmd.Parameters.AddWithValue("@Precio", Convert.ToDecimal(txtPrecio.Text));
                    cmd.Parameters.AddWithValue("@Stock", Convert.ToInt32(txtStock.Text));
                    cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtId.Text));

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMensaje.Text = "¡Producto modificado correctamente!";
            MostrarInventario();
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                lblMensaje.Text = "Escribe el ID que quieres eliminar.";
                return;
            }

            using (OleDbConnection con = new OleDbConnection(miConexion))
            {
                string consulta = "DELETE FROM Producto WHERE ProductoID = ?";
                using (OleDbCommand cmd = new OleDbCommand(consulta, con))
                {
                    cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtId.Text));
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMensaje.Text = "Producto eliminado correctamente.";
            MostrarInventario();
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            {
                MostrarInventario();
                lblMensaje.Text = "Lista de productos actualizada.";
            }
        }

        // BOTÓN NEW: Limpia todas las cajas del formulario
        protected void btnNew_Click(object sender, EventArgs e)
        {
            txtId.Text = "";
            txtNombre.Text = "";
            txtPrecio.Text = "";
            txtStock.Text = "";
            rbDulce.Checked = false;
            rbSalado.Checked = false;
            lblMensaje.Text = "Campos limpios.";
        }
    }
    
}