using System;

namespace TareaArbolAVL
{
    public class ArbolAVL
    {
        private int Altura(NodoAVL n) => n == null ? 0 : n.altura;

        private int GetFE(NodoAVL n) => n == null ? 0 : Altura(n.derecho) - Altura(n.izquierdo);

        private NodoAVL RotarDerecha(NodoAVL y)
        {
            NodoAVL x = y.izquierdo;
            NodoAVL T2 = x.derecho;
            x.derecho = y;
            y.izquierdo = T2;
            y.altura = Math.Max(Altura(y.izquierdo), Altura(y.derecho)) + 1;
            x.altura = Math.Max(Altura(x.izquierdo), Altura(x.derecho)) + 1;
            return x;
        }

        private NodoAVL RotarIzquierda(NodoAVL x)
        {
            NodoAVL y = x.derecho;
            NodoAVL T2 = y.izquierdo;
            y.izquierdo = x;
            x.derecho = T2;
            x.altura = Math.Max(Altura(x.izquierdo), Altura(x.derecho)) + 1;
            y.altura = Math.Max(Altura(y.izquierdo), Altura(y.derecho)) + 1;
            return y;
        }

        public NodoAVL Insertar(NodoAVL nodo, int dato)
        {
            if (nodo == null) return new NodoAVL(dato);

            if (dato < nodo.dato)
                nodo.izquierdo = Insertar(nodo.izquierdo, dato);
            else if (dato > nodo.dato)
                nodo.derecho = Insertar(nodo.derecho, dato);
            else return nodo;

            nodo.altura = 1 + Math.Max(Altura(nodo.izquierdo), Altura(nodo.derecho));
            int fe = GetFE(nodo);

            if (fe < -1 && dato < nodo.izquierdo.dato)
                return RotarDerecha(nodo);

            if (fe > 1 && dato > nodo.derecho.dato)
                return RotarIzquierda(nodo);

            if (fe < -1 && dato > nodo.izquierdo.dato)
            {
                nodo.izquierdo = RotarIzquierda(nodo.izquierdo);
                return RotarDerecha(nodo);
            }

            if (fe > 1 && dato < nodo.derecho.dato)
            {
                nodo.derecho = RotarDerecha(nodo.derecho);
                return RotarIzquierda(nodo);
            }

            return nodo;
        }

        public void Mostrar(NodoAVL nodo)
        {
            if (nodo != null)
            {
                Console.Write(nodo.dato + " ");
                Mostrar(nodo.izquierdo);
                Mostrar(nodo.derecho);
            }
        }
    }
}