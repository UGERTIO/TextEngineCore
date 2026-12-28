using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.IO;

namespace ConsoleApplication8
{
    public class TextModelData
    {
        public string Text { get; set; }
        public List<string> Modif { get; set; } = new List<string>();
    }
    public class ChoisesModelData
    {
        public string Text { get; set; }
        public string IDto { get; set; }
        public List<string> NeedModif { get; set; } = new List<string>();
    }
    public static class PrepareData
    {
        public static void Splitter_and_sorter(string[] TextMass, Dictionary<string, List<TextModelData>> Text, Dictionary<string, List<ChoisesModelData>> Chois)
        {
            foreach (string Line in TextMass)
            {
                string[] nowlinetemp = Line.Split('|');

                if (nowlinetemp.Length == 2) SorterText(Text, nowlinetemp);
                if (nowlinetemp.Length > 2) SorterChoise(Chois, nowlinetemp);
                if (nowlinetemp.Length < 2) continue;
            }
        }
        private static void SorterText(Dictionary<string, List<TextModelData>> Text, string[] SplitText)
        {
            if (!Text.ContainsKey(SplitText[0])) Text.Add(SplitText[0], new List<TextModelData>());
            List<string> Tags = new List<string>();
            while (true)
            {

                int strt = 0;
                int lst = 0;

                strt = SplitText[1].IndexOf("[[", lst);
                if (strt == -1) break;
                lst = SplitText[1].IndexOf("]]", strt) + 2;
                if (lst == 1) break;
                string md = SplitText[1].Substring(strt, lst - strt);
                Tags.Add(md.ToUpper());
                SplitText[1] = SplitText[1].Replace(md, "");
            }
            Text[SplitText[0]].Add(new TextModelData
            {
                Text = SplitText[1],
                Modif = Tags
            });

        }
        private static void SorterChoise(Dictionary<string, List<ChoisesModelData>> Choise, string[] SplitText)
        {
            if (!Choise.ContainsKey(SplitText[0])) Choise.Add(SplitText[0], new List<ChoisesModelData>());
            List<string> Tags = new List<string>();
            foreach (string item in SplitText.Skip(3))
            {
                Tags.Add("[["+item.ToUpper()+"]]");
            }

            Choise[SplitText[0]].Add(new ChoisesModelData
            {
                Text = SplitText[1],
                IDto = SplitText[2],
                NeedModif = Tags.ToList()
            });
        }
    }
    public static class GameLoop
    {
        public static void TextLogic(Dictionary<string, List<TextModelData>> Txt, string ID, TempMemory Temp, List<string> modifire)
        {
            try
            {
                foreach (TextModelData TT in Txt[ID])
                {
                    Temp.textlist.Add(TT.Text);
                    foreach(string Mod in TT.Modif)
                    {
                        if (modifire.Contains(Mod))
                        {
                            modifire.Remove(Mod);
                        }
                        else
                        {
                            modifire.Add(Mod);
                        }
                    }
                }
            }
            catch
            {
                GameLoop.EndChec(Temp, ID);
            }
        }
        public static void SelectText(Dictionary<string, List<ChoisesModelData>> Chois, string ID, TempMemory Temp, List<string> modifire)
        {
            int i = 0;
            foreach (ChoisesModelData Cho in Chois[ID])
            {
                bool Contain = Cho.NeedModif.All(item => modifire.Contains(item, StringComparer.OrdinalIgnoreCase));
                if (Contain)
                {
                    i++;
                    Temp.selelist.Add(i + " - " + Cho.Text);
                    Temp.seleadress.Add(Cho.IDto);
                }
            }
        }
        public static void Output(TempMemory Temp, List<string> History)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            foreach (string Sto in History)
            {
                Console.WriteLine(Sto);
            }
            Console.ResetColor();
            foreach (string s in Temp.textlist)
            {
                foreach (char symbol in s)
                {

                    Console.Write(symbol); // Пишем ОДИН символ (без переноса строки)
                    Thread.Sleep(30);      // Задержка 30 миллисекунд между буквами (можно менять)
                }
                Console.WriteLine();

            }
            Console.ForegroundColor = ConsoleColor.Yellow;
            foreach (string C in Temp.selelist)
            {
                Console.WriteLine(C);
            }
            Console.ResetColor();
        }
        public static string Select(TempMemory Temp)
        {
            while (true)
            {
                try
                {
                    int Sel = int.Parse(Console.ReadLine());
                    return Temp.seleadress[Sel - 1];
                }
                catch
                {
                    Console.WriteLine("Некорректно введённое число. Повторите попытку");
                }
            }
        }

        public static void HistoryMain(TempMemory Temp, List<string> Story)
        {
            string TempLine = string.Join(Environment.NewLine, Temp.textlist);
            Story.Add(TempLine);

            for (int i = Story.Count; i > 20; i--)
            {
                Story.RemoveAt(0);
            }
        }
        public static void EndChec(TempMemory Temp, string ID)
        {
            if (Temp.seleadress.Count == 0 || ID == null)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Конец, нажмите любую клавишу для завершения программы.");
                Console.ReadKey(true);
                Environment.Exit(0);
            }
        }
    }

    public class TempMemory
    {
        public List<string> textlist = new List<string>();
        public List<string> selelist = new List<string>();
        public List<string> seleadress = new List<string>();
    }

    public class MemoryClass
    {
        public List<string> HistoryP = new List<string>();
        public List<string> NowModif = new List<string>();
        public List<string> textlistModif = new List<string>();
        public Dictionary<string, List<TextModelData>> Texts = new Dictionary<string, List<TextModelData>>();
        public Dictionary<string, List<ChoisesModelData>> Choises = new Dictionary<string, List<ChoisesModelData>>();
    }

    class Program
    {
        static void InicializationAll()
        {
        }
        static void Main(string[] args)
        {
            string[] ResEventText = File.ReadAllLines("Event_list.txt");
            InicializationAll();

            var memoryCl = new MemoryClass();
            var Text = memoryCl.Texts;
            var Choise = memoryCl.Choises;
            var Story = memoryCl.HistoryP;
            var ModList = memoryCl.textlistModif;

            PrepareData.Splitter_and_sorter(ResEventText, Text, Choise);

            string NowID = Text.Keys.First();

            while (true)
            {
                TempMemory Temp = new TempMemory();
                GameLoop.TextLogic(Text, NowID, Temp, ModList);
                GameLoop.SelectText(Choise, NowID, Temp, ModList);
                GameLoop.Output(Temp, Story);
                GameLoop.EndChec(Temp, NowID);
                NowID = GameLoop.Select(Temp);
                GameLoop.HistoryMain(Temp, Story);
            }
        }
    }
}
