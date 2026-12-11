using System;
using System.Collections.Generic;
using System.Linq;
using static projMedicamentos.Entrada;

namespace projMedicamentos
{
    internal class Medicamentos
    {
        public List<Medicamento> ListaMedicamentos { get; } = new List<Medicamento>();
        public void adicionar(Medicamento m)
        {
            if (ListaMedicamentos.Contains(m)) throw new ArgumentException("Medicamento já cadastrado.");
            ListaMedicamentos.Add(m);
        }
        public Medicamento pesquisar(Medicamento m) { int i = ListaMedicamentos.IndexOf(m); return i < 0 ? new Medicamento() : ListaMedicamentos[i]; }
        public bool deletar(Medicamento m) { return pesquisar(m).qtdeDisponivel() == 0 && ListaMedicamentos.Remove(m); }
    }

}
