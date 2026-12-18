using System;
using System.Collections.Generic;
using System.Text;

namespace Employment
{
    public class Gazprombank: IBankService
    {
        public Gazprombank(string name) : base(name)
        {
        }
    }
}
