using ClassLibrary1;
namespace Labwork_15
{
    public class Program
    {
        public static void Thread_task()
        {
            for (int i = 0; i < 5; i++)
            {
                int x = SingleRandomizer.Instance.Next(3);
                Console.WriteLine($"Второтсепенный поток: {x}");
            }
        }


        public static void Main()
        {

            Thread y = new Thread(Thread_task);
            y.Start();


            for (int i = 0; i < 5; i++)
            {
                int x = SingleRandomizer.Instance.Next(9);
                Console.WriteLine($"Главный поток: {x}");
            }
        }
    }

}