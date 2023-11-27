class Diccionario
{
    private string url;
    private HttpClient httpClient = new();

    public Diccionario(string url)
    {
        this.url = url;
    }

    public async Task<String> GetJson()
    {
        HttpResponseMessage response = await httpClient.GetAsync(url);
        var content = await response.Content.ReadAsStringAsync();
        return content;
    }

    public string getContentJson() => GetJson().Result;
    

    public static async Task Main(string[] args)
    {
        var diccionario = new Diccionario("https://rickandmortyapi.com/api/episode/8");
        var contenido = diccionario.GetJson();
        Console.WriteLine(contenido.Result);
    }
}