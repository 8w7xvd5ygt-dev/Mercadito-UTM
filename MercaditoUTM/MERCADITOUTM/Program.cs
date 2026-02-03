using MERCADITOUTM.Application;
using MERCADITOUTM.Entities;
using System;
using System.Collections.Generic;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Lista de Productos Antiguos:");

IConsultarProductos consultarProductos = new ConsultarProductos();
List<Articulo> productos = consultarProductos.Ejecutar();

foreach (var producto in productos)
{
    Console.WriteLine($"Nombre: {producto.Nombre}, Descripcion: {producto.Descripcion}, Marca: {producto.Marca}, Modelo: {producto.Modelo}, SKU: {producto.SKU}, Precio: {producto.Precio:C}, Stock: {producto.Stock}");
}

Console.WriteLine("\nAñadiendo nuevos productos...\n");

IRegistrarProductos registrarProductos = new RegistrarProductos();
var nuevosProductos = new List<Articulo>();
var random = new Random();
for (int i = 25; i < 30; i++)
{
    nuevosProductos.Add(new Articulo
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

Console.WriteLine("Lista de Nuevos Productos Añadidos:");
foreach (var producto in nuevosProductos)
{
    Console.WriteLine($"Nombre: {producto.Nombre}, Descripcion: {producto.Descripcion}, Marca: {producto.Marca}, Modelo: {producto.Modelo}, SKU: {producto.SKU}, Precio: {producto.Precio:C}, Stock: {producto.Stock}");
}

productos = registrarProductos.Ejecutar(productos, nuevosProductos);

Console.WriteLine("\nLista de Productos Actualizada:");
foreach (var producto in productos)
{
    Console.WriteLine($"Nombre: {producto.Nombre}, Descripcion: {producto.Descripcion}, Marca: {producto.Marca}, Modelo: {producto.Modelo}, SKU: {producto.SKU}, Precio: {producto.Precio:C}, Stock: {producto.Stock}");
}

Console.WriteLine($"\nTotal de productos: {productos.Count}");

