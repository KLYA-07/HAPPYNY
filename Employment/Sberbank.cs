using System;
using System.Collections.Generic;
using System.Text;

namespace Employment
{
    public class Sberbank: IBankService
    {
        public Sberbank(string name): base(name)
        {
        }
    }
}
