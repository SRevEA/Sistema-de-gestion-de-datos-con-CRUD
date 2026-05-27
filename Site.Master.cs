using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace P2ASPNet
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            pnlPublico.Visible = false;
            pnlCliente.Visible = false;
            pnlEmpleado.Visible = false;
            btnLogout.Visible = false;

            if (Session["rol"] == null)
            {
               
                pnlPublico.Visible = true;
                lblUsuario.Text = "";
            }
            else
            {
                string rol = Session["rol"].ToString().ToLower();

                btnLogout.Visible = true;
                lblUsuario.Text = "Usuario: " + rol;

                if (rol == "cliente")
                {
                    pnlCliente.Visible = true;
                }
                else if (rol == "empleado")
                {
                    pnlEmpleado.Visible = true;
                }
            }
        }
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
    }
}