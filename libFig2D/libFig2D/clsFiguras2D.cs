using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libFig2D
{
    public abstract class clsFiguras2D
    {
        #region Atributos
        protected float fltArea;
        protected float fltPerimetro;
        protected string strError;
        #endregion

        #region Propiedades
        /// <summary>
        ///     Contiene el valor del area
        /// </summary>
        public float Area
        {
            get { return fltArea; }
        }
        /// <summary>
        ///     Contiene el valor del perimetro
        /// </summary>

        public float Perimetro
        {
            get { return fltPerimetro; }
        }
        /// <summary>
        ///     Contiene el mensaje de error
        /// </summary>
        public string StrError
        {
            get { return strError; }
        }
        #endregion

        #region Metodos publicos 
        /// <summary>
        ///     Para hallar el area, metodo es abstracto, implemetar
        /// </summary>
        /// <returns>Retorna el area de la figura</returns>
        public abstract bool HallarArea();
        public abstract bool HallarPerimetro();
        #endregion
    }
}
