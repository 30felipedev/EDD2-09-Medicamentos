using System;
using System.Collections.Generic;
using System.Linq;
using static projMedicamentos.Entrada;

namespace projMedicamentos
{
    internal class Program
    {
        static void Main()
        {
            Medicamentos estoque = new Medicamentos();
            while (true)
            {
                Console.WriteLine("\n1 Cadastrar  2 Consultar  3 Mostrar lotes  4 Comprar  5 Vender  6 Listar  |  0 Sair");
                try
                {
                    string op = ler("Opção"); if (op == "0") break;
                    if (op == "6") { foreach (Medicamento item in estoque.ListaMedicamentos) Console.WriteLine(item); continue; }
                    int id = numero("Medicamento");
                    if (op == "1") { estoque.adicionar(new Medicamento(id, ler("Nome"), ler("Laboratório"))); continue; }
                    Medicamento m = estoque.pesquisar(new Medicamento(id, "", ""));
                    if (m.Id == 0) { Console.WriteLine("Não encontrado."); continue; }
                    switch (op)
                    {
                        case "2": case "3": Console.WriteLine(m); if (op == "3") foreach (Lote l in m.Lotes) Console.WriteLine(l); break;
                        case "4":
                            int lote = numero("Lote"), q = numero("Quantidade"); DateTime venc;
                            if (!DateTime.TryParseExact(ler("Vencimento (dd/mm/aaaa)"), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out venc)) throw new ArgumentException("Data inválida.");
                            m.comprar(new Lote(lote, q, venc)); Console.WriteLine(m); break;
                        case "5": resultado(m.vender(numero("Quantidade"))); break;
                        default: Console.WriteLine("Opção inválida."); break;
                    }
                }
                catch (System.IO.EndOfStreamException) { break; }
                catch (ArgumentException e) { Console.WriteLine(e.Message); }
            }

        }
    }

}
