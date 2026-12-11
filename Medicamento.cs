using System;
using System.Collections.Generic;
using System.Linq;
using static projMedicamentos.Entrada;

namespace projMedicamentos
{
    internal class Medicamento
    {
        public int Id { get; private set; }
        public string Nome { get; private set; }
        public string Laboratorio { get; private set; }
        public Queue<Lote> Lotes { get; } = new Queue<Lote>();
        public Medicamento() : this(0, "", "") { }
        public Medicamento(int id, string nome, string laboratorio) { Id = id; Nome = nome; Laboratorio = laboratorio; }
        public int qtdeDisponivel() { return Lotes.Sum(l => l.Qtde); }
        public void comprar(Lote lote)
        {
            if (lote.Qtde <= 0 || Lotes.Any(l => l.Id == lote.Id) || lote.Qtde > int.MaxValue - qtdeDisponivel()) throw new ArgumentException("Lote repetido ou quantidade inválida.");
            Lotes.Enqueue(lote);
        }
        public bool vender(int qtde)
        {
            if (qtde <= 0 || qtde > qtdeDisponivel()) return false;
            while (qtde > 0)
            {
                Lote lote = Lotes.Peek();
                int retirada = Math.Min(qtde, lote.Qtde);
                lote.Qtde -= retirada; qtde -= retirada;
                if (lote.Qtde == 0) Lotes.Dequeue();
            }
            return true;
        }
        public override string ToString() { return Id + "-" + Nome + "-" + Laboratorio + "-" + qtdeDisponivel(); }
        public override bool Equals(object obj) { return obj is Medicamento m && m.Id == Id; }
        public override int GetHashCode() { return Id; }
    }

}
