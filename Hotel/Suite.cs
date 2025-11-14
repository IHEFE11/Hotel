using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel
{
    public class Suite
    {
        public Suite(string? Tiposuite, int capacidade, float? valorDiaria)
        {
            TipoSuite = Tiposuite;
            Capacidade = capacidade;
            ValorDiaria = valorDiaria;
        }
        public string? TipoSuite { get; set; }
        public int Capacidade { get; set; }
        public float? ValorDiaria { get; set; }
    }
}