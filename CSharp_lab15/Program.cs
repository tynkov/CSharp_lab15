using ClassLibrary1;
namespace Labwork_15
{
    public class Program
    {
        public static void Main()
        {
            var x = new MyFileWatcher("C:\\Users\\andre\\source\\repos\\CSharp_lab15\\test_dir");
            x.Start();
            Console.ReadLine();
            x.Stop();
        }
    }

}