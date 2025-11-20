using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttaccoAlRe
{
    internal class RiceviMessaggioEventArgs : EventArgs
    {
        public string msg;
        public RiceviMessaggioEventArgs(string m)
        {
            msg = m;
        }
    }
}
