
using System;

namespace GrafoPonderadoDijkstra
{
    internal class Program
    {
        // Vertices: ciudades
        static string[] ciudades =
        {
            "Durango",
            "Gomez Palacio",
            "Lerdo",
            "Torreon",
            "Zacatecas"
        };

        // Matriz de adyacencia
        // -1 representa que no existe conexion directa
        static int[,] matriz = new int[5, 5];

        static void Main(string[] args)
        {
            InicializarGrafo();

            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("======================================");
                Console.WriteLine("     GRAFO PONDERADO - DIJKSTRA");
                Console.WriteLine("======================================");
                Console.WriteLine("1. Mostrar ciudades");
                Console.WriteLine("2. Mostrar matriz de adyacencia");
                Console.WriteLine("3. Buscar ruta mas corta");
                Console.WriteLine("4. Salir");
                Console.WriteLine("======================================");
                Console.Write("Selecciona una opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                switch (opcion)
                {
                    case 1:
                        MostrarCiudades();
                        break;

                    case 2:
                        MostrarMatriz();
                        break;

                    case 3:
                        BuscarRuta();
                        break;

                    case 4:
                        Console.WriteLine("\nPrograma finalizado.");
                        break;

                    default:
                        Console.WriteLine("\nOpcion no valida.");
                        break;
                }

                if (opcion != 4)
                {
                    Console.WriteLine("\nPresiona una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 4);
        }

        // Inicializar el grafo
        static void InicializarGrafo()
        {
            int cantidad = ciudades.Length;

            for (int i = 0; i < cantidad; i++)
            {
                for (int j = 0; j < cantidad; j++)
                {
                    if (i == j)
                        matriz[i, j] = 0;
                    else
                        matriz[i, j] = -1;
                }
            }

            // Conexiones entre ciudades (distancias de ejemplo en km)

            AgregarConexion(0, 1, 235);
            AgregarConexion(0, 4, 290);

            AgregarConexion(1, 2, 10);
            AgregarConexion(1, 3, 15);

            AgregarConexion(2, 3, 15);
            AgregarConexion(2, 4, 440);

            AgregarConexion(3, 4, 450);
        }

        // Agregar conexiones al grafo
        static void AgregarConexion(int origen, int destino, int distancia)
        {
            matriz[origen, destino] = distancia;
            matriz[destino, origen] = distancia;
        }

        // Mostrar las ciudades
        static void MostrarCiudades()
        {
            Console.Clear();

            Console.WriteLine("======================================");
            Console.WriteLine("          LISTA DE CIUDADES");
            Console.WriteLine("======================================");

            for (int i = 0; i < ciudades.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {ciudades[i]}");
            }
        }

        // Mostrar matriz de adyacencia
        static void MostrarMatriz()
        {
            Console.Clear();

            Console.WriteLine("======================================");
            Console.WriteLine("         MATRIZ DE ADYACENCIA");
            Console.WriteLine("======================================");
            Console.WriteLine("Distancias expresadas en kilometros.");
            Console.WriteLine("-1 = No existe conexion directa.\n");

            Console.Write("{0,-17}", "");

            for (int i = 0; i < ciudades.Length; i++)
            {
                Console.Write("{0,-16}", ciudades[i]);
            }

            Console.WriteLine();

            for (int i = 0; i < ciudades.Length; i++)
            {
                Console.Write("{0,-17}", ciudades[i]);

                for (int j = 0; j < ciudades.Length; j++)
                {
                    Console.Write("{0,-16}", matriz[i, j]);
                }

                Console.WriteLine();
            }
        }

        // Seleccionar una ciudad
        static int SeleccionarCiudad(string mensaje)
        {
            int seleccion;

            Console.WriteLine("\nCiudades disponibles:");

            for (int i = 0; i < ciudades.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {ciudades[i]}");
            }

            do
            {
                Console.Write(mensaje);

                if (!int.TryParse(Console.ReadLine(), out seleccion))
                {
                    seleccion = 0;
                }

                if (seleccion < 1 || seleccion > ciudades.Length)
                {
                    Console.WriteLine("Seleccion no valida. Intenta nuevamente.");
                }

            } while (seleccion < 1 || seleccion > ciudades.Length);

            return seleccion - 1;
        }

        // Buscar la ruta mas corta
        static void BuscarRuta()
        {
            Console.Clear();

            Console.WriteLine("======================================");
            Console.WriteLine("        BUSQUEDA DE RUTA CORTA");
            Console.WriteLine("======================================");

            int origen = SeleccionarCiudad(
                "Selecciona la ciudad de origen: ");

            int destino = SeleccionarCiudad(
                "Selecciona la ciudad de destino: ");

            if (origen == destino)
            {
                Console.WriteLine("\nEl origen y destino son la misma ciudad.");
                Console.WriteLine("Distancia total: 0 kilometros.");
                return;
            }

            int cantidad = ciudades.Length;

            // Arreglo de distancias minimas
            int[] distancias = new int[cantidad];

            // Control de vertices visitados
            bool[] visitados = new bool[cantidad];

            // Arreglo para reconstruir el camino
            int[] anteriores = new int[cantidad];

            // Inicializar los arreglos
            for (int i = 0; i < cantidad; i++)
            {
                distancias[i] = int.MaxValue;
                visitados[i] = false;
                anteriores[i] = -1;
            }

            // La distancia del origen a si mismo es cero
            distancias[origen] = 0;

            // Algoritmo de Dijkstra
            for (int i = 0; i < cantidad; i++)
            {
                int actual = ObtenerMenorDistancia(
                    distancias, visitados);

                if (actual == -1)
                {
                    break;
                }

                visitados[actual] = true;

                // Revisar las conexiones del vertice actual
                for (int j = 0; j < cantidad; j++)
                {
                    if (matriz[actual, j] > 0 &&
                        !visitados[j] &&
                        distancias[actual] != int.MaxValue)
                    {
                        int nuevaDistancia =
                            distancias[actual] + matriz[actual, j];

                        // Actualizar si encontramos un camino menor
                        if (nuevaDistancia < distancias[j])
                        {
                            distancias[j] = nuevaDistancia;
                            anteriores[j] = actual;
                        }
                    }
                }
            }

            // Mostrar resultados
            Console.WriteLine("\n======================================");
            Console.WriteLine("              RESULTADO");
            Console.WriteLine("======================================");

            if (distancias[destino] == int.MaxValue)
            {
                Console.WriteLine("No existe una ruta disponible.");
            }
            else
            {
                Console.WriteLine("Ciudad de origen: " +
                    ciudades[origen]);

                Console.WriteLine("Ciudad de destino: " +
                    ciudades[destino]);

                Console.WriteLine("\nRuta mas corta:");

                MostrarCamino(anteriores, destino);

                Console.WriteLine("\n\nDistancia total: " +
                    distancias[destino] + " kilometros.");
            }
        }

        // Obtener el vertice con menor distancia
        static int ObtenerMenorDistancia(
            int[] distancias, bool[] visitados)
        {
            int menor = int.MaxValue;
            int indiceMenor = -1;

            for (int i = 0; i < ciudades.Length; i++)
            {
                if (!visitados[i] && distancias[i] < menor)
                {
                    menor = distancias[i];
                    indiceMenor = i;
                }
            }

            return indiceMenor;
        }

        // Mostrar la ruta encontrada
        static void MostrarCamino(int[] anteriores, int destino)
        {
            if (anteriores[destino] != -1)
            {
                MostrarCamino(anteriores, anteriores[destino]);

                Console.Write(" -> ");
            }

            Console.Write(ciudades[destino]);
        }
    }
}
