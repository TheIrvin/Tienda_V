using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionRestauranteApp
{
    public class Producto
    {
        public int ID { get; set; }
        public string Descripcion { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }

        public Producto(int id, string descripcion, int cantidad, decimal precio)
        {
            ID = id;
            Descripcion = descripcion;
            Cantidad = cantidad;
            Precio = precio;
        }
    }
}
