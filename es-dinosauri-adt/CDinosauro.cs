    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using System.Text;
    using QueueESstack;
namespace es_dinosauri_adt
{
    internal class CDinosauro
    {
        readonly SemaphoreSlim mtx;
        const int max = 3;
        static int cont;

        readonly CPila<CComponente> pila;
        CQueue<CComponente> queue;
        int idDino;

        public CDinosauro(int id, SemaphoreSlim mtx, CQueue<CComponente> queue, CPila<CComponente> pila)
        {
            this.queue = queue;
            this.idDino = id;
            this.mtx = mtx;
            this.pila = pila;
        }
     
        public async Task CostruisciPortale()
        {
            while (true)
            {
                CComponente mattoncino = null;//per vedere se ha effettivamente preso un mattonicno, per sapere quanto aspettare
                await mtx.WaitAsync();
                try
                {
                    if (!queue.IsEmpty())
                    {
                        mattoncino = queue.Dequeue();
                        cont++;
                        pila.Push(mattoncino);
                        Console.WriteLine($"Dinosauro {idDino} costruisce con mattoncino {mattoncino.index}");
                        Console.WriteLine($"Mattoncini dentro la pila: {cont}");
                        if (cont == max)
                        {
                            Console.WriteLine($"Portale completato");
                            pila.Clear();
                            cont = 0;
                        }
                    }
                }
                finally
                {
                    mtx.Release();
                }
                if (mattoncino != null)
                {
                    await Task.Delay(1000);//simula il posizionamento del mattoncino
                }
                else
                {
                    await Task.Delay(200);
                }
            }
        }
    }
}