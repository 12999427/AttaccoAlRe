using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttaccoAlRe
{
    internal abstract class Personaggio
    {
        public string Nome { get; private set; }
        public bool Catturabile { get; private set; }
        public bool Catturato { get; private set; }

        protected EventHandler<RiceviMessaggioEventArgs> InviaMessaggio;

        protected Personaggio (string nome, bool catturabile, EventHandler<RiceviMessaggioEventArgs> function)
        {
            Nome = nome;
            Catturabile = catturabile;
            Catturato = false;
            InviaMessaggio += function;
        }

        public virtual bool Cattura(bool catturato=true)
        {
            if (Catturabile)
            {
                //InviaMessaggio?.Invoke(this, new RiceviMessaggioEventArgs($"Il personaggio {Nome} è stato catturato"));
                Catturato = catturato;
                return true;
            }
            return false;
        }
    }
}
