using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel
{
    public class Pessoa
    {
        public Pessoa(string? nome)
        {
            nome = Nome;
        }
        private string? _nome;
        public string? Nome { 
            get => $"{_nome} {Sobrenome}";
            set
            {
                if (value=="")
                {
                    throw new Exception("o nome nao pode ser vazio");
                }
                _nome = value;
            } 
        }
        public string? Sobrenome { get; set; }

        }
    }
