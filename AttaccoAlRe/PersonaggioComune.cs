using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttaccoAlRe
{
    internal abstract class PersonaggioComune : Personaggio
    {
        public PersonaggioComune(string nome, Re re, EventHandler<RiceviMessaggioEventArgs> function) : base(nome, false, function)
        {
            re.ReAttaccato += AzioneQuandoReAttaccato;
        }
        public abstract void AzioneQuandoReAttaccato(object sender, EventArgs ea);
    }
}
