using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;

namespace P2ASPNet
{
    public partial class Registro : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            string con = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(con))
            {
                cn.Open();

                string tipo = ddlTipo.SelectedValue;

                SqlCommand cmd;

                if (tipo == "cliente")
                {
                    cmd = new SqlCommand("INSERT INTO Cliente(nombre,usuario,password) VALUES(@n,@u,@p)", cn);
                }
                else
                {
                    cmd = new SqlCommand("INSERT INTO Empleado(nombre,usuario,password) VALUES(@n,@u,@p)", cn);
                }

                SqlCommand check = new SqlCommand("SELECT COUNT(*) FROM Cliente WHERE usuario=@u", cn);
                check.Parameters.AddWithValue("@u", txtUsuario.Text);

                int existe = (int)check.ExecuteScalar();

                if (existe > 0)
                {
                    lblMensaje.Text = "El usuario ya existe";
                    return;
                }
                cmd.Parameters.AddWithValue("@n", txtNombre.Text);
                cmd.Parameters.AddWithValue("@u", txtUsuario.Text);
                cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                cmd.ExecuteNonQuery();
            }

            lblMensaje.Text = "Usuario registrado correctamente";

            
            Response.Redirect("Login.aspx");
        }
    }
}