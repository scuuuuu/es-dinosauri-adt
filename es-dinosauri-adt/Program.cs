namespace es_dinosauri_adt;

using QueueESstack;
    
internal class Program
{
    static async Task Main(string[] args)
    {
        SemaphoreSlim mtx = new SemaphoreSlim(1, 1);
        CQueue<CComponente> coda = new CQueue<CComponente>();
        CPila<CComponente> pila = new CPila<CComponente>();
        Console.Write("Inserisci numero robot");
        int numRobot = int.Parse(Console.ReadLine());
        Console.Write("Inserisci numero dinosauri");
        int numDinosauri = int.Parse(Console.ReadLine());
        List<Task> tasks = new List<Task>();
        for (int i = 0; i < numRobot; i++)
        {
            var robot = new CRobot(i + 1, mtx, coda);
            tasks.Add(robot.RaccogliComponenti());
        }
        for (int i = 0; i < numDinosauri; i++)
        {
            var dino = new CDinosauro(i + 1, mtx, coda,pila);
            tasks.Add(dino.CostruisciPortale());
        }
        await Task.WhenAll(tasks);
    }
}
