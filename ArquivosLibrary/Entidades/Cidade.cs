using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArquivosLibrary.Entidades
{
    public class Cidade
    {
        public int id {  get; set; }
        public string nome { get; set; }
        public string sigla { get; set; }
        public int ibge_municipio { get; set; }
        public double latitude { get; set; }
        public double longitude { get; set; }
    }
}
