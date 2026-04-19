using System;

namespace TareaArbolAVL
{
    class Program
    {
        static void Main(string[] args)
        {
            ArbolAVL arbol = new ArbolAVL();
            NodoAVL raiz = null;

            int[] valores = { 10, 20, 30, 40, 50, 25 };

            foreach (int v in valores)
            {
                raiz = arbol.Insertar(raiz, v);
            }

            Console.WriteLine("Recorrido Preorden:");
            arbol.Mostrar(raiz);
            Console.ReadKey();
        }
    }
}
