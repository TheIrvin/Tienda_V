using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionRestauranteApp
{
    class productoReabastecido
    {
        public int IDProducto { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
        public decimal Total { get; set; }

        public productoReabastecido(int idProducto, string descripcion, decimal precio, int cantidad)
        {
            IDProducto = idProducto;
            Descripcion = descripcion;
            Precio = precio;
            Cantidad = cantidad;
            Total = precio * cantidad;
        }

        public void ActualizarTotal()
        {
            Total = Precio * Cantidad;
        }
    }
}
