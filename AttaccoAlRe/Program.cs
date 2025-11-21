namespace AttaccoAlRe
{
    internal class Program
    {
        static public void RiceviMessaggio(object sender, RiceviMessaggioEventArgs rmea) //stampare
        {
            Console.WriteLine(rmea.msg);
        }

        static string LogFile = @"..\..\..\Log.txt";
        static string LoadFile = @"..\..\..\Load.txt";

        static Re re;
        static Dictionary<string, PersonaggioComune> PersonaggiComuni;

        static void Main(string[] args)
        {
            LoadFromFile(LoadFile, LogFile);
        }

        public static void LoadFromFile(string file, string toClean)
        {
            try
            {
                File.WriteAllText(toClean, "");
                string[] content = File.ReadAllLines(file);
                var DelegatoStampa = new EventHandler<RiceviMessaggioEventArgs>(RiceviMessaggio);
                PersonaggiComuni = new();

                re = new(content[0], DelegatoStampa, LogFile);

                foreach (var nomeGuardia in content[1].Split(' '))
                {
                    PersonaggiComuni.Add(nomeGuardia, new Guardia(nomeGuardia, re, DelegatoStampa));
                }

                foreach (var nomePedone in content[2].Split(' '))
                {
                    PersonaggiComuni.Add(nomePedone, new Pedone(nomePedone, re, DelegatoStampa));
                }

                if (content.Length > 104)
                    throw new Exception("troppo lungo");

                for (int i = 3; i<content.Length; i++)
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine(">>" + content[i]);
                    Console.ForegroundColor = ConsoleColor.White;

                    if (content[i] == "Attacca Re")
                        re.VieneAttaccato();

                    else if (content[i].Split()[0] == "Cattura")
                    {
                        try
                        {
                            PersonaggioComune pc = PersonaggiComuni[content[i].Split()[1]];
                            if (!pc.Catturato)
                            {
                                pc.Cattura();
                                PersonaggiComuni.Remove(pc.Nome);
                                re.ReAttaccato -= pc.AzioneQuandoReAttaccato;
                            }
                            else
                                throw new Exception("cattura gia fatta");
                        }
                        catch { }
                    }

                    else if (content[i].Trim() == "End")
                        return;

                    else
                        throw new Exception("comando non riconosciuto");
                }
            }
            catch
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Impossibile leggere file correttamente");
                return;
            }
        }
    }
}