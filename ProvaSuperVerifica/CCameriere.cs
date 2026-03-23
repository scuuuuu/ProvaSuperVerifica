using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProvaSuperVerifica
{
    internal class CCameriere
    {
        readonly Random rnd;
        readonly CRistorante ristorante;
        public CCameriere(CRistorante ristorante,Random rnd)
        {
            this.ristorante = ristorante;
            this.rnd = rnd;
        }

        public async Task PrendiPiatti(CancellationToken token)
        {
            try
            {
                while (true)
                {
                    await Task.Delay(800,token);
                    Ordini ordine = new Ordini(rnd.Next(1, 4));

                    await ristorante.codaOrdini.WaitAsync(token);
                    ristorante.ordini.Enqueue(ordine);
                    Console.WriteLine("Il cameriere preleva l'ordine n." + ordine.ID + "di priorita: " + ordine.priorita);
                    ristorante.codaOrdini.Release();
                    ristorante.notificaChef.Release();
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("fine");
            }
        }

        public async Task ConsegnaPiatti(CancellationToken token)
        {
            try
            {
                while (true)
                {
                    await Task.Delay(800,token);

                    await ristorante.notificaConsgena.WaitAsync(token);
                    await ristorante.codaPiattiPronti.WaitAsync(token);
                    Ordini ordine = ristorante.ordiniPronti.Dequeue();
                    Console.WriteLine("Camerierie consegna l'ordine n." + ordine.ID + "di priorita: " + ordine.priorita);
                    ristorante.codaPiattiPronti.Release();
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("fine");
            }
        }
    }
}
