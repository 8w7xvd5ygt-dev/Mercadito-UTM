using MERCADITOUTM.Entities;
using System.Collections.Generic;

namespace MERCADITOUTM.Application
{
    public interface IRegistrarProductos
    {
        List<Articulo> Ejecutar(List<Articulo> productos, List<Articulo> nuevosProductos);
    }
}
