using List;
using Queue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProvaSuperVerifica
{
    internal class CQueueOrdini : CQueue<Ordini>
    {
        CQueue<Ordini> coda;
        public CQueueOrdini()
        {
            coda = new();
        }

        public void OrdinaPerPriorita()
        {
            CList<Ordini> listTemp = new CList<Ordini>();
            while (!this.IsEmpty())
            {
                listTemp.Add(this.Dequeue());
            }
            Ordini temp;
            int grandezza = listTemp.GetLentgh();
            for(int i = 0; i < grandezza - 1; i++)
            {
                for(int j = 0; j < grandezza - 1 - i; j++)
                {
                    if(listTemp.GetElementAt(j).priorita < listTemp.GetElementAt(j + 1).priorita)
                    {
                        temp = listTemp.GetElementAt(j);
                        listTemp.SetElementAt(j, listTemp.GetElementAt(j + 1));
                        listTemp.SetElementAt(j + 1, temp);
                    }
                }
            }

            foreach(var c in listTemp)
            {
                this.Enqueue(c);
            }
        }
    }
}
