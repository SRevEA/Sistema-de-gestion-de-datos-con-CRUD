using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace P2ASPNet
{
    public partial class WebForm2 : System.Web.UI.Page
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
        protected void btnAgregarEmp_Click(object sender, EventArgs e)
        {
            dsEmpleados.InsertParameters["nombre"].DefaultValue = txtNombreEmp.Text;
            dsEmpleados.InsertParameters["usuario"].DefaultValue = txtUserEmp.Text;
            dsEmpleados.InsertParameters["password"].DefaultValue = txtPassEmp.Text;

            dsEmpleados.Insert();
            gvEmpleados.DataBind();
        }
    }
}