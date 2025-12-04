using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void fUpload_DataBinding(object sender, EventArgs e)
        {
            if(fUpload.HasFile)
            {
                string nombre = Path.GetFileName(fUpload.FileName);
                string ruta = Server.MapPath("~/Uploads/" + nombre);

                fUpload.SaveAs(ruta);

                lblMensaje.Text = "Archivo subido correctamente: " + nombre;
            }
            else
            {
                lblMensaje.Text = "Debe seleccionar un archivo";
            }
        }
    }
}