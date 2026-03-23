using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProvaSuperVerifica
{
    internal class CCuoco
    {
        readonly CRistorante ristorante;
        public CCuoco(CRistorante ristorante)
        {
            this.ristorante = ristorante;
        }

        public async Task Cucina(CancellationToken token)
        {
            try
            {
                while (true)
                {
                    await Task.Delay(800,token);
                    await ristorante.notificaChef.WaitAsync(token);
                    await ristorante.codaOrdini.WaitAsync(token);

                    ristorante.ordini.OrdinaPerPriorita();

                    Ordini ordine = ristorante.ordini.Dequeue();
                    Console.WriteLine("Cuoco prepara piatto numero : " + ordine.ID + "con priorita: " + ordine.priorita);

                    ristorante.codaOrdini.Release();

                    await Task.Delay(300,token);

                    await ristorante.codaPiattiPronti.WaitAsync(token);
                    ristorante.ordiniPronti.Enqueue(ordine);
                    Console.WriteLine("PIATTO PRONTO PER ESSERE CONSEGNATO: ID" + ordine.ID + "priorita: " + ordine.priorita);
                    ristorante.codaPiattiPronti.Release();
                    ristorante.notificaConsgena.Release();
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("fine");
            }
        }
    }
}
