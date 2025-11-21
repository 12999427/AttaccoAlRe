using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttaccoAlRe
{
    internal class Re : Personaggio
    {

        public event EventHandler ReAttaccato;
        private string file;

        public Re(string nome, EventHandler<RiceviMessaggioEventArgs> function, string file) : base(nome, false, function)
        {
            this.file = file;
        }

        public void VieneAttaccato ()
        {
            using (StreamWriter sw = new StreamWriter(file, true))
            {
                sw.WriteLine($"Il Re {Nome} è sotto attacco");
            }

            InviaMessaggio?.Invoke(this, new RiceviMessaggioEventArgs($"Il Re {Nome} è sotto attacco"));

            ReAttaccato?.Invoke(this, EventArgs.Empty);
        }
    }
}