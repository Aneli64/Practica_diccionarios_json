namespace Practica_diccionarios_json;

class Program
{
    static void Main()
    {
        var diccionario = new JsonToDiccionario("https://rickandmortyapi.com/api/episode/8");
        Console.WriteLine(diccionario.getDiccDatosJson());
    }
}
