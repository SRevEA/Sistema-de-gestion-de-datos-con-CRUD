using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace P2ASPNet
{
    public partial class Facturas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["rol"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (Session["rol"].ToString() != "empleado")
            {
                Response.Redirect("Default.aspx");
                return;
            }
        }
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            int idFactura;

            if (!int.TryParse(txtIdFactura.Text, out idFactura))
            {
                lblCliente.Text = "Ingrese un número válido";
                return;
            }

            string con = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(con))
            {
                cn.Open();

               
                SqlCommand cmd = new SqlCommand(
                    "SELECT f.idFactura, c.nombre, f.fecha " +
                    "FROM Factura f INNER JOIN Cliente c ON f.idCliente = c.idCliente " +
                    "WHERE f.idFactura = @id", cn);

                cmd.Parameters.AddWithValue("@id", idFactura);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    lblCliente.Text = "Cliente: " + dr["nombre"].ToString();
                    lblFecha.Text = "Fecha: " + dr["fecha"].ToString();
                }
                else
                {
                    lblCliente.Text = "Factura no encontrada";
                    gvDetalleFactura.DataSource = null;
                    gvDetalleFactura.DataBind();
                    return;
                }

                dr.Close();

                
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT p.nombre AS Producto, d.cantidad, d.precio, d.subtotal " +
                    "FROM DetalleFactura d INNER JOIN Producto p ON d.idProducto = p.idProducto " +
                    "WHERE d.idFactura = @id", cn);

                da.SelectCommand.Parameters.AddWithValue("@id", idFactura);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gvDetalleFactura.DataSource = dt;
                gvDetalleFactura.DataBind();

              
                SqlCommand cmdTotal = new SqlCommand(
                    "SELECT SUM(subtotal) FROM DetalleFactura WHERE idFactura = @id", cn);

                cmdTotal.Parameters.AddWithValue("@id", idFactura);

                object total = cmdTotal.ExecuteScalar();

                lblTotal.Text = "TOTAL: $" + total.ToString();
            }
        }
    }
}