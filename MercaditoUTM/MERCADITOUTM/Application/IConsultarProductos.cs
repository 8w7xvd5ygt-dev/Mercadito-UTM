using MERCADITOUTM.Entities;
using System.Collections.Generic;

namespace MERCADITOUTM.Application
{
    public interface IConsultarProductos
    {
        List<Articulo> Ejecutar();
    }
}