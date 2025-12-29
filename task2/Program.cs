using ClassLibrary1;
namespace Labwork_15
{
    public class Program
    {
        public static void Main()
        {
            var t_rep = new TextRepo("C:\\Users\\andre\\source\\repos\\CSharp_lab15\\task2\\test.txt");
            var j_rep = new JsonRepo("C:\\Users\\andre\\source\\repos\\CSharp_lab15\\task2\\test.json");
            var logger = new MyLogger();
            logger.AddRepo(t_rep);
            logger.AddRepo(j_rep);
            logger.Log("INFO", "Correct!");
        }
    }

}