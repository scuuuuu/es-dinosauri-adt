using System;
using System.Collections.Generic;
using System.Text;
using QueueESstack;
namespace es_dinosauri_adt
{
    internal class CRobot
    {
        readonly SemaphoreSlim mtx;
        Random rnd = new Random();
        CQueue<CComponente> coda;
        int idRobot;

        public CRobot(int id, SemaphoreSlim mtx, CQueue<CComponente> coda)
        {
            this.coda = coda;
            this.mtx = mtx;
            this.idRobot = id;
        }

        public async Task RaccogliComponenti()
        {
            while (true)
            {
                await Task.Delay(rnd.Next(500, 1500));

                var componente = new CComponente();

                await mtx.WaitAsync();
                coda.Enqueue(componente);
                Console.WriteLine($"Robot {idRobot} aggiunge mattoncino {componente.index}");
                mtx.Release();
            }
        }
    }
}
