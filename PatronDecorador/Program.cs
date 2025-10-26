using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronDecorador
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Variables a utilizar
            bool comboValido = false, personalizando = true;
            string opcion = "";

            // Iniciamos el Objeto
            ComboComponent combo = null;

            while (!comboValido)
            {
                Console.WriteLine("-----------------------------------------------------------------");
                Console.WriteLine("|Bienvenido a Carl's Jr - Personaliza tu combo!|");
                Console.WriteLine("-----------------------------------------------------------------\n");

                Console.WriteLine("1) Famous Star\t\t$175.99");
                Console.WriteLine("2) Double Western Bacon\t$214.99");
                Console.WriteLine("3) Guacamole Bacon\t$194.99");

                Console.Write("\nElige una opción: ");
                opcion = Console.ReadLine();

                Console.Clear();

                switch (opcion)
                {
                    case "1":
                        combo = new ComboFamousStar();
                        comboValido = true;
                        break;
                    case "2":
                        combo = new ComboDoubleWestern();
                        comboValido = true;
                        break;
                    case "3":
                        combo = new ComboGuacamole();
                        comboValido = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intenta nuevamente.");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                }
            }
            Console.WriteLine("-----------------------------------------------------------------");
            Console.WriteLine($"\t\tCOMBO SELECCIONADO\n{combo.Descripcion}");

            Console.WriteLine("\n¿Deseas personalizar tu combo?");
            Console.WriteLine("1) Si\\n2) No");
            Console.Write("\nElige una opción: ");
            opcion = Console.ReadLine();
            Console.Clear();

            if (opcion == "1")
            {
                while (personalizando)
                {
                    Console.WriteLine("\nOpciones de personalización:");
                    Console.WriteLine("1) Agregar queso");
                    Console.WriteLine("2) Agregar bacon");
                    Console.WriteLine("3) Quitar lechuga");
                    Console.WriteLine("4) Papas grandes");
                    Console.WriteLine("5) Refresco grande");
                    Console.WriteLine("6) Finalizar personalización");

                    Console.Write("\nElige una opción: ");
                    opcion = Console.ReadLine();

                    switch (opcion)
                    {
                        case "1":
                            combo = new ExtraQuesoDecorator(combo);
                            Console.WriteLine("¡Queso extra añadido!");
                            break;
                        case "2":
                            combo = new BaconDecorator(combo);
                            Console.WriteLine("¡Bacon extra añadido!");
                            break;
                        case "3":
                            combo = new SinLechugaDecorator(combo);
                            Console.WriteLine("¡Lechuga removida!");
                            break;
                        case "4":
                            combo = new PapasGrandesDecorator(combo);
                            Console.WriteLine("¡Papas actualizadas a tamaño grande!");
                            break;
                        case "5":
                            combo = new RefrescoGrandeDecorator(combo);
                            Console.WriteLine("¡Refresco actualizado a tamaño grande!");
                            break;
                        case "6":
                            personalizando = false;
                            break;
                        default:
                            Console.WriteLine("Opción no válida. Intenta nuevamente.");
                            break;
                    }
                    Console.ReadKey();
                    Console.Clear();
                }
            }
            // Mostrar resumen final
            Console.WriteLine("-----------------------------------------------------------------");
            Console.WriteLine("-----\tRESUMEN DE TU PEDIDO\t-----");
            Console.WriteLine("-----------------------------------------------------------------\n");

            Console.WriteLine(combo.Descripcion);
            Console.WriteLine($"TOTAL A PAGAR\t\t${combo.Costo}");
            Console.WriteLine("\n¡Gracias por tu compra! ¡Vuelve pronto a Carl's Jr!");

            Console.ReadKey();
        }

    }
}

