namespace Practica_diccionarios_json;

/// <summary>
/// Clase donde almacenaremos los datos obtenidos del Json
/// </summary>
public class DatosJson
{
    public int id { get; set; }
    public string name { get; set; }
    public string airDate { get; set; }
    public string episode { get; set; }
    public List<string> characters { get; set; }

    public DatosJson(int id, string name, string airDate, string episode, List<string> characters)
    {
        this.id = id;
        this.name = name;
        this.airDate = airDate;
        this.episode = episode;
        this.characters = characters;
    }
}