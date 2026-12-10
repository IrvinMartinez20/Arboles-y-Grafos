using System;

class Nodo
{
    public int Dato;
    public Nodo Izquierdo;
    public Nodo Derecho;


    public Nodo(int dato)
    {
        Dato = dato;
        Izquierdo = null;
        Derecho = null;
    }
}


class ArbolBinario
{
    public Nodo Raiz;


    public void insertar(int dato)
    {
        Raiz = insertarNodo(Raiz, dato);
    }

    //Insertar Todo
    private Nodo insertarNodo(Nodo actual,int dato)
    {
        if (actual == null)
            return new Nodo(dato);


        if (dato < actual.Dato)
            actual.Izquierdo = insertarNodo(actual.Izquierdo, dato);
        else if (dato > actual.Dato)
            actual.Derecho = insertarNodo(actual.Derecho, dato);
        elseConsole.WriteLine("El dato ya existe");


        return actual;
    }


    //Buscar


    class Program
    {
        static void Main()
        {
            ArbolBinario arbol = new ArbolBinario();
        int opcion, numero;


            do
            {
                Console.WriteLine("\===ARBOL BINARIO===");
                Console.WriteLine("1.Insertar");
                Console.WriteLine("2.Buscar");
                Console.WriteLine("3.Eliminar");
                Console.WriteLine("4.Recorrido Preorden");
                Console.WriteLine("5.Recorrido Inorden");
                Console.WriteLine("6.Recorrido Postorden");
                Console.WriteLine("7.Salir");
                Console.WriteLine("Seleccione una Opcion");


                if (int.TryParce(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opcion Invalida.");
                    continue;
                }


                switch (opcion)
                {
                    case 1:
                        console.Write("Numero a Insertar.");
                        if (int.TryParce(Console.ReadLine(), out numero))
                            arbol.insertar(numero);
                        else
                            Console.WriteLine("Numero Invalido");
                        break;


                    case 2:
                        Console.Write("Numero a Buscar: ");
                        if (int.TryParce(Console.ReadLine(), out numero))
                            Console.WriteLine(arbol.Buscar(numero)
                                ? "El Numero Existe."
                                : "El Numero no Existe.");
                        elseConsole.WriteLine("Numero Invalido.");
                        break;


                    case 3:
                        Console.Write("Numero a Eliminar: ");
                        if (int.TruParce(Console.ReadLine(), out numero))
                        {
                            if (arbol.Buscar(numero))
                            {
                                arbol.Eliminar(numero);
                                Console.WriteLine("Numero Eliminado.");
                            }
                            else
                                Console.WriteLine("No se Encontro el Numero");
                        }
                        else
                            Console.WriteLine("Numero Invalido.");
                        break;


                    case 5:
                        Console.WriteLine("Inorden: ");
                        arbol.Inorden(arbol.Raiz);
                        Console.WriteLine();
                        break;
                }


            } while (opcion != 7);
    }
}