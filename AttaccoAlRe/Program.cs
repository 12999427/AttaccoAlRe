namespace AttaccoAlRe
{
    internal class Program
    {
        public void RiceviMessaggio(object sender, RiceviMessaggioEventArgs rmea) //stampare
        {
            Console.WriteLine(rmea.msg);
        }

        static void Main(string[] args)
        {
            string file = @"..\..\..\Log.txt";
            Re re = new("gino", new EventHandler(RiceviMessaggio), file);
        }
    }
}