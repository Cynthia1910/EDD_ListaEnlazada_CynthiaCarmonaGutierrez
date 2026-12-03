MiListaEnlazada lista = new MiListaEnlazada();

Console.WriteLine(lista);
lista.Agregar(10);
lista.Agregar(30);
Console.WriteLine(lista);
lista.Insertar(20, 1);
Console.WriteLine(lista);
lista.Eliminar(0);
Console.WriteLine(lista);
lista.EliminarPorValor(30);
Console.WriteLine(lista);