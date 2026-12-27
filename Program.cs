using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.IO;

namespace ConsoleApplication6
{
    public class PrepareData
    {
        public static String LineTemp;
        public static string[] NowLineTemp;
        public static void SplitterandSorter()
        {
            if (string.IsNullOrWhiteSpace(LineTemp)) return;
            NowLineTemp = LineTemp.Split('|');
            if (NowLineTemp.Length <= 1) return;
            if (NowLineTemp.Length <= 2)
            {
                Addresor();
                Texter();
            }
            else
            {
                Addresor();
                Choiser();
            }

        }
        public static void Texter()
        {
            while (true)
            {
                int strt = 0;
                int lst = 0;

                strt = NowLineTemp[1].IndexOf("[[", lst);
                if (strt == -1) break;
                lst = NowLineTemp[1].IndexOf("]]", strt) + 2;
                if (lst == 1) break;

                string md = NowLineTemp[1].Substring(strt, lst - strt);
                if (!MemoryList.TextBook[MemoryList.NowNumID][1].Contains(md.ToUpper())) MemoryList.TextBook[MemoryList.NowNumID][1].Add(md.ToUpper());

                NowLineTemp[1] = NowLineTemp[1].Replace(md, "");
            }
            MemoryList.TextBook[MemoryList.NowNumID][0].Add(NowLineTemp[1]);
        }
        public static void Choiser()
        {
            List<string> newTable = new List<string>();
            newTable.AddRange(NowLineTemp.Skip(1));
            MemoryList.ChoiBook[MemoryList.NowNumID].Add(newTable);
        }
        public static void Addresor()
        {
            MemoryList.nowID = NowLineTemp[0];
            if (!MemoryList.Address.ContainsKey(MemoryList.nowID))
            {
                MemoryList.Address.Add(MemoryList.nowID, MemoryList.Address.Count);

                var newTextRecord = new List<List<string>>();
                newTextRecord.Add(new List<string>());
                newTextRecord.Add(new List<string>());
                MemoryList.TextBook.Add(newTextRecord);

                var newChoiRecord = new List<List<string>>();
                MemoryList.ChoiBook.Add(newChoiRecord);
            }
            MemoryList.NowNumID = MemoryList.Address[MemoryList.nowID];
        }
    }

    public class GameLogic
    {
        public static void AddressChanger()
        {
            MemoryList.Address_temp.Clear();
            try
            {
                MemoryList.NowNumID = MemoryList.Address[MemoryList.nowID];
            }
            catch
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Конец, нажмите любую клавишу для завершения программы.");
                Console.ReadKey(true);
                Environment.Exit(0);
            }
        }
        public static void TextOutput()
        {
            foreach (string line in MemoryList.History)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(line);
            }
            Console.ResetColor();
            foreach (string Textlist in MemoryList.TextBook[MemoryList.NowNumID][0])
            {
                foreach (char symbol in Textlist)
                {

                    Console.Write(symbol);
                    Thread.Sleep(30);
                }
                Console.WriteLine();
                MemoryList.History.Add(Textlist);
            }
            Console.WriteLine();

        }
        public static void TextModifire()
        {
            foreach (string mod in MemoryList.TextBook[MemoryList.NowNumID][1])
            {
                if (MemoryList.Modifire.Contains("[[" + mod.ToUpper() + "]]"))
                {
                    MemoryList.Modifire.Remove(mod.ToUpper());
                }
                else
                {
                    MemoryList.Modifire.Add(mod.ToUpper());
                }
            }
        }
        public static void ChoiseOutputLogic()
        {
            int i = 1;

            Console.ForegroundColor = ConsoleColor.Yellow;
            foreach (List<string> Chois in MemoryList.ChoiBook[MemoryList.NowNumID])
            {
                if (Chois.Count > 2)
                {
                    var conditions = Chois.Skip(2);

                    bool hasAllModifiers = conditions.All(cond =>
                        MemoryList.Modifire.Contains("[[" + cond.ToUpper() + "]]")
                    );

                    if (!hasAllModifiers) continue;
                }

                //if (!MemoryList.Modifire.Any(word => MemoryList.ChoiBook[MemoryList.NowNumID][1].Contains("[["+word+"]]"))) continue;
                Console.WriteLine(i + " - " + Chois[0]);
                MemoryList.Address_temp.Add(Chois[1]);
                i++;
            }
            Console.ResetColor();
        }
        public static void StoryCleaner()
        {
            while (true)
            {
                if (MemoryList.History.Count <= 20)
                {
                    break;
                }
                MemoryList.History.RemoveAt(0);
            }
        }
        public static void PlayerSelect()
        {
            while (true)
            {
                if (MemoryList.Address_temp.Count == 0)
                {
                    Console.WriteLine("Конец, нажмите любую клавишу для завершения программы.");
                    Console.ReadKey(true);
                    Environment.Exit(0);
                }

                try
                {
                    int A;
                    A = int.Parse(Console.ReadLine());
                    MemoryList.nowID = MemoryList.Address_temp[A - 1];
                    break;
                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка! Попробуйте еще раз.");
                    Console.ResetColor();
                    Console.WriteLine("Нажмите любую клавишу что бы попробовать ещё раз");
                    Console.ReadKey(true);

                }
            }
        }
    }
    public static class MemoryList
    {
        public static List<string> Address_temp = new List<string>();
        public static int NowNumID;
        public static string nowID;
        public static Dictionary<string, int> Address = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        public static List<List<List<string>>> TextBook = new List<List<List<string>>>();
        public static List<List<List<string>>> ChoiBook = new List<List<List<string>>>();
        public static List<string> Modifire = new List<string>();
        public static List<string> History = new List<string>();
    }


    class Program
    {
        static void Main(string[] args)
        {
            string[] ResEventText = File.ReadAllLines("Event_list.txt");
            foreach (String line in ResEventText)
            {
                PrepareData.LineTemp = line;
                PrepareData.SplitterandSorter();
            }
            MemoryList.nowID = MemoryList.Address.Keys.First();
            while (true)
            {
                GameLogic.AddressChanger();
                Console.Clear();
                GameLogic.TextOutput();
                GameLogic.TextModifire();
                GameLogic.StoryCleaner();
                GameLogic.ChoiseOutputLogic();
                GameLogic.PlayerSelect();
            }
        }
    }
}


