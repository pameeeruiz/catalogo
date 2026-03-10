using catalogo.productos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace catalogo
{
    internal class Program
    {
        /// <summary>
        /// GUTIERREZ RUIZ EVELYN PAMELA  2026/02/10
        /// Este programa permite gestionar un catalogo de productos, permitiendo agregar productos, mostrar el producto mas caro, el producto con mayor stock, el valor total del inventario y mostrar todos los productos registrados.
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Producto[] productos = new Producto[5];
            int contador = 0;
            int opcion;

            do
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1. Agregar producto");
                Console.WriteLine("2. Producto mas caro");
                Console.WriteLine("3. Producto con mayor stock");
                Console.WriteLine("4. Valor total del inventario");
                Console.WriteLine("5. Mostrar productos");
                Console.WriteLine("6. Salir");
                Console.Write("Opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Ingresa solo numeros del menu");
                    opcion = 0;
                }


                switch (opcion)
                {
                    case 1:
                        try
                        {
                            if (contador < 5)
                            {
                                Console.Write("Codigo: ");
                                int codigo = int.Parse(Console.ReadLine());

                                Console.Write("Nombre: ");
                                string nombre = Console.ReadLine();

                                Console.Write("Precio: ");
                                double precio = double.Parse(Console.ReadLine());

                                Console.Write("Stock: ");
                                int stock = int.Parse(Console.ReadLine());

                                productos[contador] = new Producto(codigo, nombre, precio, stock);
                                contador++;

                                Console.WriteLine("Producto agregado.");
                            }
                            else
                            {
                                Console.WriteLine("Arreglo lleno.");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case 2:
                        if (contador == 0)
                        {
                            Console.WriteLine("Primero debes agregar productos.");
                            break;
                        }

                        Producto caro = productos[0];

                        for (int i = 1; i < contador; i++)
                        {
                            if (productos[i].Precio > caro.Precio)
                            {
                                caro = productos[i];
                            }
                        }

                        Console.WriteLine("Producto mas caro: " + caro.Nombre + " Precio: " + caro.Precio);

                        break;

                    case 3:
                        if (contador == 0)
                        {
                            Console.WriteLine("Primero debes agregar productos.");
                            break;
                        }
                        Producto mayor = productos[0];

                        for (int i = 1; i < contador; i++)
                        {
                            if (productos[i].Stock > mayor.Stock)
                            {
                                mayor = productos[i];
                            }
                        }

                        Console.WriteLine("Mayor stock: " + mayor.Nombre + " Stock: " + mayor.Stock);
                        break;

                    case 4:
                        double total = 0;

                        for (int i = 0; i < contador; i++)
                        {
                            total += productos[i].Precio * productos[i].Stock;
                        }

                        Console.WriteLine("Valor total del inventario: " + total);
                        break;

                    case 5:
                        if (contador == 0)
                        {
                            Console.WriteLine("No hay productos registrados.");
                        }
                        else
                        {
                            for (int i = 0; i < contador; i++)
                            {
                                Console.WriteLine(productos[i].Codigo + " - " +
                                productos[i].Nombre + " - " +
                                productos[i].Precio + " - " +
                                productos[i].Stock);
                            }
                        }
                        break;

                    case 6:
                        Console.WriteLine("Gracias por usar el programa.");
                        break;

                }

            } while (opcion != 6);
        }
    }
}
    

