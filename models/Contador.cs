using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade1.models
{
    public class Contador
    {
        public int valor { get; set; }
        public Contador()
        {
            this.valor = 0;
        }
        public void Zerar()
        {
            this.valor = 0;
        }
        public void Incrementar()
        {
            this.valor++;
        }
        public int GetValor()
        {
            return this.valor = 0;
        }
    }
}