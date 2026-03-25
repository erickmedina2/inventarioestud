using System;

namespace InventarioUnicaes
{
    class Program
    {
        // 1. EL DIRECTOR (MAIN)
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("   BIENVENIDO AL SISTEMA UNICAES 2026   ");
            Console.WriteLine("========================================\n");

            if (RealizarLogin())
            {
                Console.Clear();
                IniciarSistemaInventario();
            }
            else
            {
                Console.WriteLine("\n[ERROR] Acceso denegado.");
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        // 2. EL GUARDIÁN (LOGIN)
        static bool RealizarLogin()
        {
            Console.Write("Usuario: ");
            string user = Console.ReadLine();
            Console.Write("Clave: ");
            string pass = Console.ReadLine();
            return (user == "admin" && pass == "unicaes123");
        }

        // 3. EL CEREBRO DEL INVENTARIO
        static void IniciarSistemaInventario()
        {
            Console.WriteLine("--- CONFIGURACIÓN DE INVENTARIO ---");
            Console.Write("¿Cuántos tipos de productos registrarás?: ");

            // Usamos validación para que no pongan letras ni negativos en el tamaño
            int tamaño = PedirEnteroSeguro();

            string[] nombres = new string[tamaño];
            int[] cantidades = new int[tamaño];
            double[] precios = new double[tamaño];

            for (int i = 0; i < tamaño; i++)
            {
                Console.WriteLine($"\n--- Registro del Producto #{i + 1} ---");

                // Filtro de solo letras para el nombre
                nombres[i] = PedirNombreSoloLetras();

                Console.Write("Cantidad: ");
                cantidades[i] = PedirEnteroSeguro();

                Console.Write("Precio unitario: $");
                precios[i] = PedirDecimalSeguro();
            }

            MostrarReporte(nombres, cantidades, precios);
        }

        // 4. FILTRO: SOLO LETRAS
        static string PedirNombreSoloLetras()
        {
            string entrada;
            bool esValido;
            do
            {
                Console.Write("Nombre del producto: ");
                entrada = Console.ReadLine();
                esValido = true;

                if (string.IsNullOrWhiteSpace(entrada))
                {
                    esValido = false;
                }
                else
                {
                    foreach (char c in entrada)
                    {
                        // Si no es letra y no es espacio, es error
                        if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                        {
                            esValido = false;
                            break;
                        }
                    }
                }

                if (!esValido) Console.WriteLine("¡Error! Use solo letras para el nombre.");

            } while (!esValido);
            return entrada;
        }

        // 5. ESCUDO: ENTEROS POSITIVOS
        static int PedirEnteroSeguro()
        {
            int resultado;
            // Se repite si NO es número O si es menor a 0
            while (!int.TryParse(Console.ReadLine(), out resultado) || resultado < 0)
            {
                Console.Write("¡Error! Ingrese un número entero positivo: ");
            }
            return resultado;
        }

        // 6. ESCUDO: DECIMALES POSITIVOS
        static double PedirDecimalSeguro()
        {
            double resultado;
            // Se repite si NO es decimal O si es menor a 0
            while (!double.TryParse(Console.ReadLine(), out resultado) || resultado < 0)
            {
                Console.Write("¡Error! Ingrese un precio válido y positivo: ");
            }
            return resultado;
        }

        // 7. EL REPORTERO
        static void MostrarReporte(string[] n, int[] c, double[] p)
        {
            double granTotal = 0;
            Console.WriteLine("\n========================================");
            Console.WriteLine("       REPORTE FINAL DE INVENTARIO      ");
            Console.WriteLine("========================================");

            for (int i = 0; i < n.Length; i++)
            {
                double subtotal = c[i] * p[i];
                granTotal += subtotal;
                Console.WriteLine($"{i + 1}. {n[i]} | Cant: {c[i]} | Precio: ${p[i]} | Sub: ${subtotal}");
            }

            Console.WriteLine("========================================");
            Console.WriteLine($"VALOR TOTAL EN BODEGA: ${granTotal}");
            Console.WriteLine("========================================");
        }
    }
}