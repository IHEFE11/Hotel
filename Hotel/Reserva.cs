using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel
{
    public class Reserva
    {
        public Reserva(int diasReservados)
        {
            DiasReservados = diasReservados;
        }

        public List<Pessoa>? Hospedes { get; set; }
        public Suite? Suite { get; set; }
        public int DiasReservados { get; set; }
        public void CadastrarHospedes(List<Pessoa> hospedes)
        {
            if ( hospedes.Count <= Suite?.Capacidade)
            {
                Hospedes = hospedes;
            }
            else
            {
                Console.WriteLine("Ultrapassou a capacidade");
            }
            
        }
        public void CadastrarSuite(Suite suite)
        {
            Suite = suite;
        }
        public int? ObterQuantidadeHospedes()
        {
            int? H = Hospedes?.Count;
            return H;
        }
        public float? CalcularValorDiaria()
        {
            float? v = DiasReservados * Suite?.ValorDiaria;
            return v;
        }
    }
}