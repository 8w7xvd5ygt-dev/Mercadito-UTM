using MERCADITOUTM.Entities;
using System.Collections.Generic;

namespace MERCADITOUTM.Application
{
    public class RegistrarProductos : IRegistrarProductos
    {
        public List<Articulo> Ejecutar(List<Articulo> productos, List<Articulo> nuevosProductos)
        {
            productos.AddRange(nuevosProductos);
            return productos;
        }
    }
}
