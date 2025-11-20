using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttaccoAlRe
{
    internal class Guardia : PersonaggioComune
    {
        public Guardia(string nome, Re re, EventHandler<RiceviMessaggioEventArgs> function) : base(nome, re, function)
        {

        }
        public override void AzioneQuandoReAttaccato(object sender, EventArgs ea)
        {
            if (!Catturato)
                InviaMessaggio?.Invoke(this, new RiceviMessaggioEventArgs($"La Guardia {Nome} sta difendendo"));
        }
    }
}
