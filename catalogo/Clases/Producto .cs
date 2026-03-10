using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace catalogo.productos
{
    /// <summary>
    /// GUTIERREZ RUIZ EVELYN PAMELA  2026/02/10
    /// Esta clase representa un producto en el catalogo, con propiedades como codigo, nombre, precio y stock.
    /// </summary>
    public class Producto
    {
        public int Codigo { get; set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public int Stock { get; set; }

        public Producto(int codigo, string nombre, double precio, int stock)
        {
            this.Codigo = codigo;
            this.Nombre = nombre;
            this.Precio = precio;
            this.Stock = stock;
        }
    }
}
