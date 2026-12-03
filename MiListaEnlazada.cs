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
}
