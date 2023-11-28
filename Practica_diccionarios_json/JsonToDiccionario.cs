namespace Practica_diccionarios_json;
using Newtonsoft.Json;

public class JsonToDiccionario
{
    private string url;
    private HttpClient httpClient = new();

    public JsonToDiccionario(string url)
    {
        this.url = url;
    }

    /// <summary>
    /// Obtiene el JSon de la web.
    /// </summary>
    /// <returns>Task de string del Json.</returns>
    private async Task<string> GetJson()
    {
        HttpResponseMessage response = await httpClient.GetAsync(url);
        var content = await response.Content.ReadAsStringAsync();
        return content;
    }

    /// <summary>
    /// Convierte y devuelve un Task de string a un string de contenido.
    /// </summary>
    /// <returns>Contenido del json a string.</returns>
    private string getContentJson() => GetJson().Result;

    /// <summary>
    /// Obtiene el contenido JSON y lo convierte en un diccionario de datos.
    /// </summary>
    /// <returns>Diccionario de datos del JSON.</returns>
    public Dictionary<string,object> getDiccDatosJson()
    {
        Dictionary<string, object> diccionario = new Dictionary<string, object>();
        DatosJson objetoJson = JsonConvert.DeserializeObject<DatosJson>(getContentJson());
        diccionario["id"] = objetoJson.id;
        diccionario["name"] = objetoJson.name;
        diccionario["air_date"] = objetoJson.air_date;
        diccionario["episode"] = objetoJson.episode;
        diccionario["characters"] = objetoJson.characters;

        return diccionario;
    }
}