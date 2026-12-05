using System;
using System.Diagnostics;

namespace PruebaListaEnlazada
{
    class Program
    {
        static void Main(string[] args)
        {
            MiListaEnlazada lista = new MiListaEnlazada();
            int opcion = -1;

            while (opcion != 15)
            {
                Console.WriteLine("\n--- MENÚ ---");
                Console.WriteLine("Seleccione una opción:");
                Console.WriteLine("1. Agregar");
                Console.WriteLine("2. Insertar");
                Console.WriteLine("3. Eliminar");
                Console.WriteLine("4. Cambiar");
                Console.WriteLine("5. Mostrar Lista");
                Console.WriteLine("6. Llenar Aleatoriamente");
                Console.WriteLine("7. Obtener Pares");
                Console.WriteLine("8. Obtener Primos");
                Console.WriteLine("9. Búsqueda Secuencial");
                Console.WriteLine("10. Búsqueda Mejorada");
                Console.WriteLine("11. Buscar Todos");
                Console.WriteLine("12. Ordenamiento por Burbuja");
                Console.WriteLine("13. Ordenamiento por Selección");
                Console.WriteLine("14. Ordenamiento por Inserción");
                Console.WriteLine("15. Salir");
                try
                {
                    opcion = int.Parse(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Por favor, ingrese un número válido.");
                    opcion = -1;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    opcion = -1;
                }

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Dato:");
                        int DatoAgr = int.Parse(Console.ReadLine());
                        lista.Agregar(DatoAgr);
                        break;
                    case 2:
                        Console.WriteLine("Dato:");
                        int DatoIns = int.Parse(Console.ReadLine());
                        Console.WriteLine("Posición: ");
                        int posIns = int.Parse(Console.ReadLine());
                        lista.Insertar(DatoIns, posIns);
                        break;
                    case 3:
                        Console.WriteLine("Posición a eliminar: ");
                        int posEli = int.Parse(Console.ReadLine());
                        lista.Eliminar(posEli);
                        break;

                    case 4:
                        Console.WriteLine("Posición del elemento a cambiar: ");
                        int posCamb = int.Parse(Console.ReadLine());
                        Console.WriteLine("Nuevo dato: ");
                        int DatoNuevo = int.Parse(Console.ReadLine());
                        lista.Cambiar(posCamb, DatoNuevo);
                        break;

                    case 5:
                        Console.WriteLine(lista.ToString());
                        break;

                    case 6:
                        Console.WriteLine("Cuantos datos generar: ");
                        int cant = int.Parse(Console.ReadLine());
                        Random rdm = new Random();
                        Stopwatch sw6 = Stopwatch.StartNew();
                        for (int i = 0; i < cant; i++)
                        {
                            lista.Agregar(rdm.Next(1, 1000000));
                        }
                        sw6.Stop();
                        Console.WriteLine($"Tiempo para generar {cant} datos: {sw6.ElapsedMilliseconds} ms");
                        break;

                    case 7:
                        Console.WriteLine(lista.ObtenerPares());
                        break;

                    case 8:
                        Console.WriteLine(lista.ObtenerPrimos());
                        break;

                    case 9:
                        Console.WriteLine("Dato a buscar: ");
                        int DatoBus = int.Parse(Console.ReadLine());
                        Stopwatch sw9 = Stopwatch.StartNew();
                        int encontradoSecuencial = lista.BusquedaSecuencial(DatoBus);
                        sw9.Stop();
                        if (encontradoSecuencial == -1)
                        {
                            Console.WriteLine($"Número no encontrado (tiempo: {sw9.ElapsedMilliseconds} ms)");
                        }
                        else
                        {
                            Console.WriteLine($"Elemento encontrado: {encontradoSecuencial}");
                            Console.WriteLine($"Tiempo de búsqueda secuencial: {sw9.ElapsedMilliseconds} ms");
                        }
                        break;

                    case 10:
                        Console.WriteLine("Número a buscar: ");
                        int numero = int.Parse(Console.ReadLine());
                        Stopwatch sw10 = Stopwatch.StartNew();
                        int encontradoMejorada = lista.BusquedaSecuencialMejorada(numero);
                        sw10.Stop();
                        Console.WriteLine("Resultado: " + encontradoMejorada + " en " + sw10.ElapsedMilliseconds + " ms");
                        break;

                    case 11:
                        Console.WriteLine("Dato a buscar: ");
                        int DatoBusTodos = int.Parse(Console.ReadLine());
                        Stopwatch sw11 = Stopwatch.StartNew();
                        MiListaEnlazada encontrados = lista.BuscarTodos(DatoBusTodos);
                        sw11.Stop();
                        Console.WriteLine($"Cantidad de elementos encontrados: {encontrados}");
                        Console.WriteLine($"Tiempo de búsqueda: {sw11.ElapsedMilliseconds} ms");
                        break;

                    case 12:
                        Stopwatch sw12 = Stopwatch.StartNew();
                        lista.OrdenarBurbuja();
                        sw12.Stop();
                        Console.WriteLine("Burbuja: " + sw12.ElapsedMilliseconds + " ms");
                        break;

                    case 13:
                        Stopwatch sw13 = Stopwatch.StartNew();
                        lista.OrdenarSeleccion();
                        sw13.Stop();
                        Console.WriteLine("Selección: " + sw13.ElapsedMilliseconds + " ms");
                        break;

                    case 14:
                        Stopwatch sw14 = Stopwatch.StartNew();
                        lista.OrdenarInsercion();
                        sw14.Stop();
                        Console.WriteLine("Inserción: " + sw14.ElapsedMilliseconds + " ms");
                        break;

                    case 15:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida. Intente nuevamente.");
                        break;
                }

            }
        }
    }
}