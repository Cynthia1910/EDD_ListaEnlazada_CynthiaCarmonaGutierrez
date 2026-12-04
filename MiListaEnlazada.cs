using System;

public class MiListaEnlazada
{
    private Nodo _inicio;
    private Nodo _fin;
    private int _cantidad;
    .
    public MiListaEnlazada()
    {
        this._inicio = null;
        this._fin = null;
        this._cantidad = 0;
    }

    public bool EstaVacia
    {
        get { return this._inicio == null; }
    }

    public int Cantidad
    {
        get { return this._cantidad; }
    }

    //Método 1: Agregar al final
    public void Agregar(int Dato)
    {
        Nodo nuevoNodo = new Nodo(Dato);

        if (EstaVacia)
        {
            this._inicio = nuevoNodo;
            this._fin = nuevoNodo;
        }

        else
        {
            nuevoNodo.Siguiente = this._inicio;
            this._inicio = nuevoNodo;
        }

        this._cantidad++;
    }

    //Método 2: Insertar en posición especifica
    // posicion es el índice donde entrará el nuevo nodo
    public bool Insertar(int Dato, int posicion)
    {
        if (posicion < 0 || posicion > this._cantidad)
        {
            throw new ArgumentOutOfRangeException("Posición fuera de rango.");
        }
        Nodo nuevoNodo = new Nodo(Dato);
        if (posicion == 0)
        {
            nuevoNodo.Siguiente = this._inicio;
            this._inicio = nuevoNodo;
            if (this._cantidad == 0)
            {
                this._fin = nuevoNodo;
            }
        }
        else
        {
            Nodo actual = this._inicio;
            for (int i = 0; i < posicion - 1; i++)
            {
                actual = actual.Siguiente;
            }
            nuevoNodo.Siguiente = actual.Siguiente;
            actual.Siguiente = nuevoNodo;
            if (nuevoNodo.Siguiente == null)
            {
                this._fin = nuevoNodo;
            }
        }
        this._cantidad++;
        return true;
    }

    //método 3a: Eliminar un elemento según su posición
    public bool Eliminar(int posicion)
    {
        if (posicion < 0 || posicion >= this._cantidad)
        {
            throw new ArgumentOutOfRangeException("Posición fuera de rango.");
        }
        if (posicion == 0)
        {
            this._inicio = this._inicio.Siguiente;
            if (this._inicio == null)
            {
                this._fin = null;
            }
        }
        else
        {
            Nodo actual = this._inicio;
            for (int i = 0; i < posicion - 1; i++)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = actual.Siguiente.Siguiente;
            if (actual.Siguiente == null)
            {
                this._fin = actual;
            }
        }
        this._cantidad--;
        return true;
    }

    //método 3b: Eliminar un elemento según su posición o valor
    public bool EliminarPorValor(int valor)
    {
        if (this.EstaVacia)
        {
            return false;
        }
        if (this._inicio.Dato == valor)
        {
            this._inicio = this._inicio.Siguiente;
            if (this._inicio == null)
            {
                this._fin = null;
            }
            this._cantidad--;
            return true;
        }
        Nodo actual = this._inicio;
        while (actual.Siguiente != null && actual.Siguiente.Dato != valor)
        {
            actual = actual.Siguiente;
        }
        if (actual.Siguiente == null)
        {
            return false; // Valor no encontrado
        }
        actual.Siguiente = actual.Siguiente.Siguiente;
        if (actual.Siguiente == null)
        {
            this._fin = actual;
        }
        this._cantidad--;
        return true;
    }

    //método 6: Mostrar la lista
    public override string ToString()
    {
        if (this.EstaVacia)
        {
            return "La lista está vacía.";
        }

        Nodo actual = this._inicio;
        string resultado = "";
        while (actual != null)

        {
            resultado += actual.Dato + " -> ";
            actual = actual.Siguiente;
        }
        resultado += "null";
        return resultado;
    }

    //método 4: Modifica el valor almacenado en una posición determinada.
    public bool Cambiar(int posicion, int nuevoValor)
    {
        if (posicion < 0 || posicion >= this._cantidad)
        {
            return false;
        }
        Nodo? actual = this._inicio;

        for (int i = 0; i < posicion; i++)
        {
            actual = actual.Siguiente;
        }
        actual.Dato = nuevoValor;
        return true;
    }

    //método 5: Llenar la lista con valores aleatorios
    public bool Llenar(int cantidad)
    {
        if (cantidad <= 0)
        {
            return false;
        }
        Random random = new Random();
        for (int i = 0; i < cantidad; i++)
        {
            int valorAleatorio = random.Next(1, 101); // Genera un número aleatorio entre 1 y 100
            this.Agregar(valorAleatorio);
        }
        return true;
    }

    //Métodos de Análisis Numérico

    //método 7: Determinar si un número es par
    public bool esPar(int numero)
    {
        return numero % 2 == 0;
    }

    //método 8: Determinar si un número es primo
    public bool esPrimo(int numero)
    {
        if (numero <= 1)
        {
            return false;
        }
        for (int i = 2; i <= Math.Sqrt(numero); i++)
        {
            if (numero % i == 0)
            {
                return false;
            }
        }
        return true;
    }

    //método 9: Devuelve todos los números pares de la lista.
    public MiListaEnlazada ObtenerPares()
    {
        MiListaEnlazada listaPares = new MiListaEnlazada();
        Nodo actual = this._inicio;
        while (actual != null)
        {
            if (esPar(actual.Dato))
            {
                listaPares.Agregar(actual.Dato);
            }
            actual = actual.Siguiente;
        }
        return listaPares;
    }

    //método 10: Devuelve todos los números primos de la lista.
    public MiListaEnlazada ObtenerPrimos()
    {
        MiListaEnlazada listaPrimos = new MiListaEnlazada();
        Nodo actual = this._inicio;
        while (actual != null)
        {
            if (esPrimo(actual.Dato))
            {
                listaPrimos.Agregar(actual.Dato);
            }
            actual = actual.Siguiente;
        }
        return listaPrimos;
    }

    //Métodos de Búsqueda
    //metodo 11: BusquedaSecuencial.
    public int BusquedaSecuencial(int valor)
    {
        Nodo actual = this._inicio;
        int posicion = 0;

        while (actual != null)
        {
            if (actual.Dato == valor)
            {
                return posicion;
            }
            actual = actual.Siguiente;
            posicion++;
        }
        return -1; // Valor no encontrado
    }

    //metodo 12: BusquedaSecuencialMejorada.
    public int UltimasComparaciones { get; private set; } 
    public int BusquedaSecuencial(int valor)
    {
        Nodo actual = this._inicio;
        int posicion = 0;
        this.UltimasComparaciones = 0; // Reinicia el contador de comparaciones

        while (actual != null)
        {
            this.UltimasComparaciones++; // Incrementa el contador de comparaciones

            if (actual.Dato == valor)
            {
                return posicion;
            }
            actual = actual.Siguiente;
            posicion++;
        }
        return -1; // Valor no encontrado
    }

    //metodo 13: BuscarTodos
    public MiListaEnlazada BuscarTodos(int valor)
    {
        MiListaEnlazada listaResultados = new MiListaEnlazada();
        Nodo actual = this._inicio;
        int posicion = 0;
        while (actual != null)
        {
            if (actual.Dato == valor)
            {
                listaResultados.Agregar(posicion);
            }
            actual = actual.Siguiente;
            posicion++;
        }
        return listaResultados;
    }
}
