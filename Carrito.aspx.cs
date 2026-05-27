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
    public partial class Carrito : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarProductos();
                Session["carrito"] = new List<ItemCarrito>();
            }
            else if (Session["rol"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (Session["rol"].ToString() != "cliente")
            {
                Response.Redirect("Datos.aspx"); // o panel admin
                return;
            }
        }

        protected void btnComprar_Click(object sender, EventArgs e)
        {
            
            string con = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(con))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand("INSERT INTO Pedido(idCliente,fecha) VALUES(@id,GETDATE())", cn);
                cmd.Parameters.AddWithValue("@id", Session["idCliente"]);
                cmd.ExecuteNonQuery();
            }
        }
        public class ItemCarrito
        {
            public int idProducto { get; set; }
            public string nombre { get; set; }
            public decimal precio { get; set; }
            public int cantidad { get; set; }
            public decimal subtotal { get; set; }
        }
        void CargarProductos()
        {
            string con = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(con))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM dbo.Producto", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvProductos.DataSource = dt;
                gvProductos.DataBind();
            }
        }
        protected void gvProductos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Agregar")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                int idProducto = Convert.ToInt32(gvProductos.DataKeys[index].Value);
                GridViewRow row = gvProductos.Rows[index];

                string nombre = row.Cells[0].Text;
                decimal precio = Convert.ToDecimal(row.Cells[1].Text);

                TextBox txtCantidad = (TextBox)row.FindControl("txtCantidad");
                int cantidad = int.Parse(txtCantidad.Text);

                List<ItemCarrito> carrito = (List<ItemCarrito>)Session["carrito"];

                carrito.Add(new ItemCarrito
                {
                    idProducto = idProducto,
                    nombre = nombre,
                    precio = precio,
                    cantidad = cantidad,
                    subtotal = precio * cantidad
                });

                Session["carrito"] = carrito;

                MostrarCarrito();
            }
        }
        void MostrarCarrito()
        {
            List<ItemCarrito> carrito = (List<ItemCarrito>)Session["carrito"];

            gvCarrito.DataSource = carrito;
            gvCarrito.DataBind();

            decimal total = carrito.Sum(x => x.subtotal);
            lblTotal.Text = "TOTAL: $" + total;
        }
        protected void btnFinalizar_Click(object sender, EventArgs e)
        {
            List<ItemCarrito> carrito = (List<ItemCarrito>)Session["carrito"];
            int idCliente = Convert.ToInt32(Session["idCliente"]);

            string con = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(con))
            {
                cn.Open();

              
                SqlCommand cmdFactura = new SqlCommand(
                    "INSERT INTO Factura(idCliente,fecha) OUTPUT INSERTED.idFactura VALUES(@id,GETDATE())", cn);

                cmdFactura.Parameters.AddWithValue("@id", idCliente);

                int idFactura = (int)cmdFactura.ExecuteScalar();

              
                foreach (var item in carrito)
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO dbo.DetalleFactura(idFactura,idProducto,cantidad,precio,subtotal) VALUES(@f,@p,@c,@pr,@s)", cn);

                    cmd.Parameters.AddWithValue("@f", idFactura);
                    cmd.Parameters.AddWithValue("@p", item.idProducto);
                    cmd.Parameters.AddWithValue("@c", item.cantidad);
                    cmd.Parameters.AddWithValue("@pr", item.precio);
                    cmd.Parameters.AddWithValue("@s", item.subtotal);

                    cmd.ExecuteNonQuery();
                }
            }

            Session["carrito"] = null;
            Response.Redirect("Default.aspx");
        }

    }
}