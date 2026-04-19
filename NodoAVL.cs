namespace TareaArbolAVL
{
    public class NodoAVL
    {
        public int dato;
        public int altura;
        public NodoAVL izquierdo;
        public NodoAVL derecho;

        public NodoAVL(int d)
        {
            dato = d;
            altura = 1;
        }
    }
}