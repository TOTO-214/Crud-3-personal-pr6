using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CRUD_3_PR6
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        string connString = @"Data Source=LAPTOP-TIVKQT5I\SQLEXPRESS01;Initial Catalog=INDEL;Integrated Security=True;";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MostrarDatos();
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(txtCodigoViaje.Text) || string.IsNullOrEmpty(txtDestino.Text) || string.IsNullOrEmpty(txtCantidadAlumnos.Text))
            {
                lblMensaje.Text = "Error: Todos los campos son obligatorios.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (Convert.ToInt32(txtCantidadAlumnos.Text) <= 0)
            {
                lblMensaje.Text = "Error: La cantidad de alumnos debe ser mayor a cero.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            return true;
        }

        private void MostrarDatos()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM ViajeEstudio", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridViewViajes.DataSource = dt;
                GridViewViajes.DataBind();
            }
        }

        private void CalcularViaje(int alumnos, out decimal costoPorAlumno, out decimal costoTotal)
        {
            if (alumnos >= 100)
            {
                costoPorAlumno = 65.00m;
                costoTotal = alumnos * costoPorAlumno;
            }
            else if (alumnos >= 50 && alumnos <= 99)
            {
                costoPorAlumno = 70.00m;
                costoTotal = alumnos * costoPorAlumno;
            }
            else if (alumnos >= 30 && alumnos <= 49)
            {
                costoPorAlumno = 95.00m;
                costoTotal = alumnos * costoPorAlumno;
            }
            else // Menos de 30 alumnos
            {
                costoTotal = 4000.00m;
                costoPorAlumno = costoTotal / alumnos;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCodigoViaje.Text)) return;

            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = "SELECT * FROM ViajeEstudio WHERE CodigoViaje = @Codigo";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Codigo", txtCodigoViaje.Text);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtDestino.Text = dr["Destino"].ToString();
                    txtCantidadAlumnos.Text = dr["CantidadAlumnos"].ToString();
                    txtCostoAlumno.Text = string.Format("{0:C}", dr["CostoPorAlumno"]);
                    txtCostoTotal.Text = string.Format("{0:C}", dr["CostoTotalViaje"]);

                    lblMensaje.Text = "Viaje localizado con éxito.";
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblMensaje.Text = "No existe registro de viaje con ese código.";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            txtCodigoViaje.Text = "";
            txtDestino.Text = "";
            txtCantidadAlumnos.Text = "";
            txtCostoAlumno.Text = "";
            txtCostoTotal.Text = "";
            lblMensaje.Text = "Formulario limpio listo para ingresar datos.";
            lblMensaje.ForeColor = System.Drawing.Color.Blue;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            int alumnos = Convert.ToInt32(txtCantidadAlumnos.Text);
            CalcularViaje(alumnos, out decimal costoAlumno, out decimal totalViaje);

            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = "INSERT INTO ViajeEstudio (CodigoViaje, Destino, CantidadAlumnos, CostoPorAlumno, CostoTotalViaje) " +
                               "VALUES (@Codigo, @Destino, @Alumnos, @CostoAlumno, @CostoTotal)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Codigo", txtCodigoViaje.Text);
                cmd.Parameters.AddWithValue("@Destino", txtDestino.Text);
                cmd.Parameters.AddWithValue("@Alumnos", alumnos);
                cmd.Parameters.AddWithValue("@CostoAlumno", costoAlumno);
                cmd.Parameters.AddWithValue("@CostoTotal", totalViaje);

                con.Open();
                cmd.ExecuteNonQuery();

                txtCostoAlumno.Text = costoAlumno.ToString("F2");
                txtCostoTotal.Text = totalViaje.ToString("F2");

                lblMensaje.Text = "Viaje registrado y calculado exitosamente.";
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                MostrarDatos();
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            int alumnos = Convert.ToInt32(txtCantidadAlumnos.Text);
            CalcularViaje(alumnos, out decimal costoAlumno, out decimal totalViaje);

            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = "UPDATE ViajeEstudio SET Destino = @Destino, CantidadAlumnos = @Alumnos, " +
                               "CostoPorAlumno = @CostoAlumno, CostoTotalViaje = @CostoTotal WHERE CodigoViaje = @Codigo";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Destino", txtDestino.Text);
                cmd.Parameters.AddWithValue("@Alumnos", alumnos);
                cmd.Parameters.AddWithValue("@CostoAlumno", costoAlumno);
                cmd.Parameters.AddWithValue("@CostoTotal", totalViaje);
                cmd.Parameters.AddWithValue("@Codigo", txtCodigoViaje.Text);

                con.Open();
                cmd.ExecuteNonQuery();

                txtCostoAlumno.Text = costoAlumno.ToString("F2");
                txtCostoTotal.Text = totalViaje.ToString("F2");

                lblMensaje.Text = "Registro de viaje actualizado con recálculos aplicados.";
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                MostrarDatos();
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCodigoViaje.Text)) return;

            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = "DELETE FROM ViajeEstudio WHERE CodigoViaje = @Codigo";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Codigo", txtCodigoViaje.Text);

                con.Open();
                cmd.ExecuteNonQuery();

                lblMensaje.Text = "Viaje eliminado correctamente.";
                lblMensaje.ForeColor = System.Drawing.Color.Orange;
                btnNew_Click(sender, e);
                MostrarDatos();
            }
        }
    }
}