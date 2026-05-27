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
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
     
        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string con = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(con))
            {
                cn.Open();

                
                SqlCommand cmdEmp = new SqlCommand("SELECT * FROM Empleado WHERE usuario=@u AND password=@p", cn);
                cmdEmp.Parameters.AddWithValue("@u", txtUsuario.Text);
                cmdEmp.Parameters.AddWithValue("@p", txtPassword.Text);

                SqlDataReader dr = cmdEmp.ExecuteReader();

                if (dr.Read())
                {
                    Session["rol"] = "empleado";
                    Response.Redirect("Datos.aspx");
                    return;
                }
                dr.Close();

              
                SqlCommand cmdCli = new SqlCommand("SELECT * FROM Cliente WHERE usuario=@u AND password=@p", cn);
                cmdCli.Parameters.AddWithValue("@u", txtUsuario.Text);
                cmdCli.Parameters.AddWithValue("@p", txtPassword.Text);

                dr = cmdCli.ExecuteReader();

                if (dr.Read())
                {
                    Session["rol"] = "cliente";
                    Session["idCliente"] = dr["idCliente"];
                    Response.Redirect("Default.aspx");
                }
                else
                {
                    lblMensaje.Text = "Usuario no válido";
                }
            }
        }
    }
}