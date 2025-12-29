using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Timers;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;
using static System.Reflection.Metadata.BlobBuilder;
namespace ClassLibrary1
{
    public class File : IEquatable<File>
    {
        public string Name { get; set; }
        public string CreateDate { get; set; }
        public string? ChangeDate { get; set; }

        public File(string n, string CD, string CHD)
        {
            Name = n;
            CreateDate = CD;
            ChangeDate = CHD;
        }

        public bool Equals(File other)
        {
            return Name == other.Name && CreateDate == other.CreateDate && ChangeDate == other.ChangeDate;
        }

        public override bool Equals(object obj) => Equals(obj as File);

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, CreateDate, ChangeDate);
        }
    }

    //MyFileWatcher
    public class MyFileWatcher
    {
        private List<File> files;
        private string DirPath;
        private System.Timers.Timer timer;
        public MyFileWatcher(string path)
        {
            DirPath = path;
            files = new List<File>();
            timer = new System.Timers.Timer(2000);

            var directory = new DirectoryInfo(DirPath);
            FileInfo[] x = directory.GetFiles();
            foreach (var t in x)
            {
                var y = new File(t.Name, t.CreationTime.ToString(), t.LastWriteTime.ToString());
                files.Add(y);
            }

        }

        private void Check(object sender, ElapsedEventArgs e)
        {
            var directory = new DirectoryInfo(DirPath);
            FileInfo[] x = directory.GetFiles();
            var new_f = new List<File>();
            foreach (var t in x)
            {
                var y = new File(t.Name, t.CreationTime.ToString(), t.LastWriteTime.ToString());
                new_f.Add(y);
            }

            new_f.Sort((x, y) => DateTime.Parse(x.CreateDate).CompareTo(DateTime.Parse(y.CreateDate)));


            var added = new_f.ExceptBy(files.Select(f => f.CreateDate), u => u.CreateDate);
            if (added != null)
            {
                foreach (var f in added)
                {
                    Console.WriteLine($"File {f.Name} is added");
                    files.Add(f);
                }
            }

            var deleted = files.ExceptBy(new_f.Select(f => f.CreateDate), u => u.CreateDate).ToList();
            if (deleted != null)
            {
                foreach (var f in deleted)
                {
                    Console.WriteLine($"File {f.Name} is deleted");
                    files.RemoveAt(files.IndexOf(f));
                }

            }

            files.Sort((x, y) => DateTime.Parse(x.CreateDate).CompareTo(DateTime.Parse(y.CreateDate)));

            for (int i = 0; i < files.Count; i++)
            {
                if (files[i].Name != new_f[i].Name)
                {
                    Console.WriteLine($"File {files[i].Name} is renamed to {new_f[i].Name}");
                }
            }


            foreach (var k in new_f)
            {
                File? j = files.FirstOrDefault(u => u.Name == k.Name);
                if (j == null)
                {
                    continue;
                }
                if (k.ChangeDate != j.ChangeDate)
                {
                    Console.WriteLine($"File {k.Name} is changed");
                }
            }


            files = new_f;

        }

        public void Start()
        {
            timer.Elapsed += Check;
            timer.Start();
        }

        public void Stop()
        {
            timer.Stop();
        }


    }

    //MyLogger

    public class Log
    {
        public DateTime Date { get; set; }
        public string Level { get; set; }
        public string Text { get; set; }

        public Log(string text, string level)
        {

            Date = DateTime.Now;
            Text = text;
            Level = level;
        }
    }

    public interface Repo
    {
        public void Write(Log log);
    }

    public class TextRepo : Repo
    {
        private string path;

        public void Write(Log log)
        {
            using (StreamWriter x = new StreamWriter(path, true))
            {
                x.WriteLine($"[{log.Date}] [{log.Level}] {log.Text}");
            }
        }

        public TextRepo(string pa)
        {
            path = pa;
        }
    }

    public class JsonRepo : Repo
    {
        private string path;

        public void Write(Log log)
        {

            List<Log> r = new List<Log>();
            string json = System.IO.File.ReadAllText(path);
            if (!string.IsNullOrEmpty(json))
            {
                r = JsonSerializer.Deserialize<List<Log>>(json) ?? new List<Log>();
            }
            r.Add(log);
            System.IO.File.WriteAllText(path, JsonSerializer.Serialize(r, new JsonSerializerOptions
            {
                WriteIndented = true
            }));
        }





        public JsonRepo(string pa)
        {
            path = pa;
        }

    }

    public class MyLogger
    {
        private List<Repo> reps;
        public MyLogger()
        {
            reps = new List<Repo>();
        }

        public void AddRepo(Repo repo)
        {
            reps.Add(repo);
        }

        public void Log(string level, string text)
        {
            var x = new Log(text, level);
            foreach (var repo in reps)
            {
                repo.Write(x);
            }
        }
    }


    //SingleRandomizer

    public class SingleRandomizer
    {
        private static SingleRandomizer instance;
        private Random random;
        private static object Syncroot = new object();
        private SingleRandomizer()
        {
            random = new Random(DateTime.Now.Millisecond);
        }

        public static SingleRandomizer Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (Syncroot)
                    {
                        instance = new SingleRandomizer();
                    }
                }
                return instance;
            }
        }

        public int Next()
        {
            lock (Syncroot)
            {
                return random.Next();
            }
        }

        public int Next(int x)
        {
            lock (Syncroot)
            {
                return random.Next(x);
            }
        }




    }





}