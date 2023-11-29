namespace Practica_diccionarios_json;

class Program
{
    static void Main()
    {
        var jsonToDicctionary = new JsonToDiccionario("https://rickandmortyapi.com/api/episode/8");
        var diccionario = jsonToDicctionary.getDiccDatosJson();
        
        //Imprimir contenido del diccionario obtenido del Json
        Console.WriteLine(diccionario);
    }
}
