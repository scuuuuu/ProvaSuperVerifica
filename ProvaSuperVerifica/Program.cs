using List;

namespace ProvaSuperVerifica
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            
            Random rnd = new();
            CRistorante ristorante = new CRistorante();
            CancellationTokenSource cts = new();
            Console.CancelKeyPress += (s, e) =>
            {
                e.Cancel = true;
                cts.Cancel();
            };
            CList<CCameriere> camerieri = new();
            CList<Task> taskCamerieri = new();
            CCuoco cuoco = new(ristorante);
            Task Cuoco = cuoco.Cucina(cts.Token);

            for(int i = 0; i < 5; i++)
            {
                camerieri.Add(new CCameriere(ristorante, rnd));
            }
            foreach(var c in camerieri)
            {
                taskCamerieri.Add(c.PrendiPiatti(cts.Token));
                await Task.Delay(1000);
                taskCamerieri.Add(c.ConsegnaPiatti(cts.Token));
            }
            await Task.WhenAll(Cuoco);
            await Task.WhenAll(taskCamerieri);
        }
        
    }
    
}
