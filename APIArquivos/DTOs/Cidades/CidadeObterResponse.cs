namespace APIArquivos.DTOs.Cidades
{
    public class CidadeObterResponse
    {
        public int id { get; set; }
        public string nome { get; set; }
        public string sigla { get; set; }
        public int ibge_municipio { get; set; }
        public float latitude { get; set; }
        public float longitude { get; set; }
    }
}
