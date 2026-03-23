using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProvaSuperVerifica
{
    internal class Ordini
    {
        static int id = 0;
        public int ID { get; set; }
        public int priorita { get; set; }
        public Ordini(int priorita)
        {
            id++;
            ID = id;
            this.priorita = priorita;
        }
    }
}
