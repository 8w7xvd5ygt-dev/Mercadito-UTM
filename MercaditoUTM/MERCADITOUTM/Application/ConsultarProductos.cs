using MERCADITOUTM.Application;
using MERCADITOUTM.Entities;
using System;
using System.Collections.Generic;

namespace MERCADITOUTM.Application
{
    public class ConsultarProductos : IConsultarProductos
    {
        public List<Articulo> Ejecutar()
        {
            var random = new Random();
            var productos = new List<Articulo>();
            for (int i = 0; i < 30; i++)
            {
                productos.Add(new Articulo
                {
                    Nombre = "Producto " + i,
                    Descripcion = "Descripción del producto " + i,
                    Marca = "Marca " + random.Next(1, 5),
                    Modelo = "Modelo " + random.Next(1, 3),
                    SKU = "SKU-" + random.Next(1000, 9999),
                    Precio = (decimal)(random.NextDouble() * 1000),
                    Stock = random.Next(1, 100)
                });
            }
            return productos;
        }
    }
}
