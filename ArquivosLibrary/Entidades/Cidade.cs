using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArquivosLibrary.Entidades
{
    internal class Cidade
    {
        public int id {  get; set; }
        public string nome { get; set; }
        public string sigla { get; set; }
        public int ibge_municipio { get; set; }
        public float latitude { get; set; }
        public float longitude { get; set; }
    }
}
