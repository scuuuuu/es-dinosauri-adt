using System;
using System.Collections.Generic;
using System.Text;

namespace es_dinosauri_adt
{
    internal class CComponente
    {
        static int id = 0;
        public int index { get; set; }
        public CComponente()
        {
            index = id++;               
        }
    }
}
