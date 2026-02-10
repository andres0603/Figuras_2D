using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using libClasifFiguras;
using libFig2D;

namespace webFig2D
{
    public partial class frmHerencia : System.Web.UI.Page
    {
       
        static int idFig;
#region metodos personalizados

private void mensaje(string txt)
{
   this.lblMsj.Text=txt;
}

private void cargarImagen(string nFig)
{
   string dir = "../Imagenes/";
   dir += nFig + ".jpg";
   this.imgFigura.ImageUrl=dir;
}

private void limpiar()
{
 //  this.rblFiguras.selectedIndex = 0;
   this.txtLadoA.Text = string.Empty;
   this.txtLadoB.Text = string.Empty;
   this.txtAngulo.Text = string.Empty;
   this.txtLado1.Text = string.Empty;
   this.txtLado2.Text = string.Empty;
   this.txtDiagMy.Text = string.Empty;
   this.txtDiagMn.Text = string.Empty;
   this.txtLado.Text = string.Empty;
   mensaje(string.Empty);
}


#endregion
protected void Page_Load(object sender, EventArgs e)
{
   if (!this.IsPostBack)
   {
       idFig = 1;
       cargarImagen("triangulo");
       this.pnlRpta.Visible = true;
       this.rblFiguras.SelectedIndex = 0;
   }

            if (this.IsPostBack)
                this.pnlRpta.Visible = true;
   

   }



        protected void rblFiguras_SelectedIndexChanged(object sender, EventArgs e)
        {



            this.pnlTriangulo.Visible = false;
            this.pnlRectangulo.Visible = false;
            this.pnlRombo.Visible = false;
            this.pnlRpta.Visible = false;
            limpiar();

            idFig = this.rblFiguras.SelectedIndex + 1;
            switch (idFig)
            {
                case 1:
                    cargarImagen("triangulo");
                    this.pnlTriangulo.Visible = true;
                    this.txtLadoA.Focus();
                    break;
                case 2:
                    cargarImagen("rectangulo");
                    this.pnlRectangulo.Visible = true;
                    this.txtLado1.Focus();
                    break;
                default:
                    cargarImagen("rombo");
                    this.pnlRombo.Visible = true;
                    this.txtDiagMy.Focus();
                    break;
            }
        }

        //click a limpiar
        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiar();
            this.rblFiguras.SelectedIndex = 0;
            this.pnlRpta.Visible = true;
        }



//click a calcular
//Referenciar todas las dll y usar



        protected void Calcular_click(object sender, EventArgs e)
        {
            try
            {
                float dat1, dat2, dat3;
                switch (idFig)
                {
                    case 1:

                        dat1 = Convert.ToSingle(this.txtLadoA.Text);
                        dat2 = Convert.ToSingle(this.txtLadoB.Text);
                        dat3 = Convert.ToSingle(this.txtAngulo.Text);
                        clsTriangulo ot = new clsTriangulo(dat1, dat2, dat3);


                        //invocar
                        if (!ot.HallarArea() || !ot.HallarPerimetro())

                        {
                            mensaje(ot.StrError);
                            ot = null;
                            return;
                        }
                        //recuperar info
                        this.lblArea.Text = Convert.ToString(ot.Area);
                        this.lblPerimetro.Text = Convert.ToString(ot.Perimetro);


                        break;
                    case 2:
                        dat1 = Convert.ToSingle(this.txtLado1.Text);
                        dat2 = Convert.ToSingle(this.txtLado2.Text);
                        clsRectangulo oR = new clsRectangulo(dat1, dat2);


                        //invocar
                        if (!oR.HallarArea() || !oR.HallarPerimetro())

                        {
                            mensaje(oR.StrError);
                            ot = null;
                            return;
                        }
                        //recuperar info
                        this.lblArea.Text = Convert.ToString(oR.Area);
                        this.lblPerimetro.Text = Convert.ToString(oR.Perimetro);
                        break;
                    default:
                        dat1 = Convert.ToSingle(this.txtDiagMy.Text);
                        dat2 = Convert.ToSingle(this.txtDiagMn.Text);
                        dat3 = Convert.ToSingle(this.txtLado.Text);
                        clsRombo oRo = new clsRombo(dat1, dat2, dat3);


                        //invocar
                        if (!oRo.HallarArea() || !oRo.HallarPerimetro())

                        {
                            mensaje(oRo.StrError);
                            ot = null;
                            return;
                        }
                        //recuperar info
                        this.lblArea.Text = Convert.ToString(oRo.Area);
                        this.lblPerimetro.Text = Convert.ToString(oRo.Perimetro);

                        //mostrar panel
                        this.pnlRpta.Visible = true;

                        break;
                }



            } catch (Exception ex) { 
                mensaje(ex.Message);
            }

   }

        protected void ImgFigura_Click(object sender, ImageClickEventArgs e)
        {

        }

       
    }
}