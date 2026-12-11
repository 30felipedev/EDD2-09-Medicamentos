using System;
using System.Collections.Generic;
using System.Linq;
using static projMedicamentos.Entrada;

namespace projMedicamentos
{
    internal class Lote
    {
        public int Id { get; private set; }
        public int Qtde { get; set; }
        public DateTime Venc { get; private set; }
        public Lote() { }
        public Lote(int id, int qtde, DateTime venc) { Id = id; Qtde = qtde; Venc = venc; }
        public override string ToString() { return Id + "-" + Qtde + "-" + Venc.ToString("dd/MM/yyyy"); }
    }

}
