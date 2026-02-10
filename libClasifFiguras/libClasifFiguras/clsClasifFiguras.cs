using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libFig2D;

namespace libClasifFiguras
{
    public abstract class clsPoligono : clsFiguras2D
    {
        #region Atributos
        protected float fltLado1;

        #endregion

        #region Propiedades
        public float Lado1
        {
            set { fltLado1 = value; }
        }
        #endregion
    }
    public abstract class clsCuadrilatero : clsPoligono
    {

    }
    public class clsTriangulo : clsPoligono
    {
        #region Atributos
        float fltLado2;
        float fltAngulo;
        #endregion

        #region Constructor
        public clsTriangulo()
        {
            fltLado1 = 0;
            fltLado2 = 0;
            fltAngulo = 0;
            fltPerimetro = 0;
            strError = string.Empty;
            fltArea = 0;

        }

        public clsTriangulo(float lado1, float lado2, float angulo)
        {
            fltLado1 = lado1;
            fltLado2 = lado2;
            fltAngulo = angulo;
            fltPerimetro = 0;
            strError = string.Empty;
            fltArea = 0;

        }
        #endregion

        #region Propiedades
        public float lado2
        {
            set { fltLado2 = value; }
        }

        public float Angulo
        {
            set { fltAngulo = value; }
        }
        #endregion

        #region Metodos privados
        private bool validar()
        {
           

            if (fltLado1 <= 0)
            {
                strError = "Error, valor del lado 1 no es válido";
                return false;
            }

            if (fltLado2 <= 0)
            {
                strError = "Error, valor del lado no es valido";
                return false;
            }

            if (fltAngulo <= 0)
            {
                strError = "Error, valor del ángulo no es valido";
                return false;
            }
            return true;
        }
        #endregion

        #region Metodos publicos  //polimorfismo
        public override bool HallarArea()
        {
            if (!validar())
                return false;

            fltArea = 0;
            
            //BC/2 sen(A)
            fltArea = fltLado1 * fltLado2 / 2 * (float)Math.Sin(fltAngulo*Math.PI/180);//math.pi;
                                                                           // return fltArea;
            return true;
        }
        public override bool HallarPerimetro()
        {
            if (!validar())
                return false;

            fltPerimetro = 0;
            float lado3;
            lado3 = (float)Math.Sqrt(Math.Pow(fltLado1, 2) + Math.Pow(fltLado2, 2) - 2 * fltLado1 * fltLado2 *Math.Cos(fltAngulo*Math.PI/180));
            fltPerimetro = fltLado1 + fltLado2+ lado3;
            //return fltPerimetro
            return true;
        }
        #endregion
    }
    public class clsRombo : clsCuadrilatero
    {
        #region Atributos
        float fltDiagMy;
        float fltDiagMn;
        #endregion

        #region Constructor
        public clsRombo()
        {
            fltLado1 = 0;
            fltDiagMy = 0;
            fltDiagMn = 0;
            fltPerimetro = 0;
            strError = string.Empty;
            fltArea = 0;

        }

        public clsRombo(float lado, float diagMy, float diagMn)
        {
            fltLado1 = lado;
            fltDiagMy = diagMy;
            fltDiagMn = diagMn;
            fltPerimetro = 0;
            strError = string.Empty;
            fltArea = 0;

        }
        #endregion

        #region Propiedades
        public float diag_Mayor
        {
            set { fltDiagMy = value; }
        }

        public float diag_Menor
        {
            set { fltDiagMn = value; }
        }
        #endregion

        #region Metodos privados
        private bool validar()
        {
            if (fltLado1 <= 0)
            {
                strError = "Error, valor del lado no es valido";
                return false;
            }

            if (fltDiagMy <= 0)
            {
                strError = "Error, valor de la diagonal mayor no es valido";
                return false;
            }

            if (fltDiagMn <= 0)
            {
                strError = "Error, valor de la diagonal menor no es valido";
                return false;
            }
            return true;
        }
        #endregion

        #region Metodos publicos  //polimorfismo
        public override bool HallarArea()
        {
            fltArea = 0;
            if (!validar())
                return false;
            try
            {
                fltArea = (fltDiagMy * fltDiagMn) / 2;
                return true;
            }
            catch 
            {
                strError="Error en el proceso";
                return false;
            }
       
        }
        public override bool HallarPerimetro()
        {
            if (!validar())
                return false;
            try
            {
                fltPerimetro = 0;

                fltPerimetro = fltLado1 * 4;
                return true;
            }
            catch 
            {

                strError = "Error en el proceso";
                return false; 
            }
           
        }
        #endregion
    }

    public class clsRectangulo : clsCuadrilatero
    {
        #region Atributos
        float fltLado2;
        #endregion

        #region Constructor
        public clsRectangulo()
        {
            fltLado1 = 0;
            fltLado2 = 0;
            fltPerimetro = 0;
            strError = string.Empty;
            fltArea = 0;

        }

        public clsRectangulo(float lado1, float lado2)
        {
            fltLado1 = lado1;
            fltLado2 = lado2;
            fltPerimetro = 0;
            strError = string.Empty;
            fltArea = 0;

        }
        #endregion

        #region Propiedades
        public float lado2
        {
            set { fltLado2 = value; }
        }

        
        #endregion

        #region Metodos privados
        private bool validar()
        {
            if (fltLado1 <= 0)
            {
                strError = "Error, valor del lado no es valido";
                return false;
            }

            if (fltLado2 <= 0)
            {
                strError = "Error, valor del lado no es valido";
                return false;
            }
            return true;
        }
        #endregion

        #region Metodos publicos  //polimorfismo
        public override bool HallarArea()
        {
            fltArea = 0;
            if (!validar())
                return false;
            try
            {
                fltArea = 0;
                fltArea = fltLado1 * fltLado2;
                return true;
            }
            catch (Exception)
            {

                strError = "Error en el proceso";
                return false;
            }
        }
        public override bool HallarPerimetro()
        {
            if (!validar())
                return false;
            try
            {
                fltPerimetro = 0;

                fltPerimetro = 2 * fltLado1 + 2 * fltLado2;
                return true;
            }
            catch 
            {
                strError = "Error en el proceso";
                return false;
            }
          
        }
        #endregion
    }

}
