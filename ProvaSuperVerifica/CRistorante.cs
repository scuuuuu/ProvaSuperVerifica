using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProvaSuperVerifica
{
    internal class CRistorante
    {
        public SemaphoreSlim codaOrdini { get; set; }
        public SemaphoreSlim codaPiattiPronti { get; set; }
        public SemaphoreSlim notificaChef { get; set; }
        public SemaphoreSlim notificaConsgena { get; set; }
        public Random rnd { get; set; }
        public CQueueOrdini ordini { get; set; }
        public CQueuePronti ordiniPronti { get; set; }
        public CRistorante()
        {
            this.rnd = new Random();
            codaOrdini = new SemaphoreSlim(1, 1);
            codaPiattiPronti = new SemaphoreSlim(1, 1);
            notificaChef = new SemaphoreSlim(0);
            notificaConsgena = new SemaphoreSlim(0);
            ordini = new();
            ordiniPronti = new();
        }
    }
}
