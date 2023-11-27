class Diccionario
{
    private string url;
    private HttpClient httpClient = new();

    public Diccionario(string url)
    {
        this.url = url;
    }
    
    /// <summary>
    /// Creamos la funcion asincrona que nos devuelve el json de la web
    /// </summary>
    /// <returns> variable Task de string del json</returns>
    private async Task<string> GetJson()
    {
        HttpResponseMessage response = await httpClient.GetAsync(url);
        var content = await response.Content.ReadAsStringAsync();
        return content;
    }

    /// <summary>
    /// Convierte y devuelve un Task de string a string
    /// </summary>
    /// <returns>Contenido del json a string</returns>
    public string getContentJson() => GetJson().Result;
    

    public static async Task Main(string[] args)
    {
        var diccionario = new Diccionario("https://rickandmortyapi.com/api/episode/8");
        var contenido = diccionario.GetJson();
        Console.WriteLine(contenido.Result);
    }
}