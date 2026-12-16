using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
class Program{
    const int min=8;
    const int max=30;
    const int time=15;
    static HashSet<string>dict=new HashSet<string>();
    static void Main(string[] args){
        bool ru=choose();
        load(ru);
        string sw=getstart(ru);
        start(sw,ru);
    }

    static void load(bool ru){
        string fn=ru ? "russi.txt" : "top.txt";
        string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,fn);
        if (!File.Exists(path)){
            Console.WriteLine($"файл {fn} не найден!");
            Console.ReadKey();
            Environment.Exit(0);
        }

        try{
            foreach (string line in File.ReadLines(path)){
                string[] arr=line.Split(new char[] { ',', ';' },StringSplitOptions.RemoveEmptyEntries);
                foreach (string raw in arr){
                    string w=raw.Trim().ToLower();
                    if (w.Length>0) dict.Add(w);
                }
            }
            Console.WriteLine($"слов:{dict.Count}");
            Thread.Sleep(1500);
        }

        catch (Exception ex) {
            Console.WriteLine($"ошибка:{ex.Message}");
            Console.ReadKey();
            Environment.Exit(1);
        }
    }

    static bool choose(){
        Console.Clear();
        Console.WriteLine("сыграйте в слова / go to play words");
        Console.WriteLine("1. русский вариант");
        Console.WriteLine("2. english version");
        while (true){
            string c=Console.ReadLine();
            if (c=="1") return true;
            if (c=="2") return false;
            Console.WriteLine("1 / 2?");
        }
    }
    static string getstart(bool ru){
        while (true){
            Console.WriteLine(ru ? $"слово ({min}-{max}):" : $"word ({min}-{max}):");
            string w=Console.ReadLine()?.ToLower() ?? "";

            if (w.Length>=min && w.Length<=max) return w;
            Console.WriteLine(ru ? "ошибка длины" : "length error");
        }
    }

    static void start(string sw, bool ru){
        List<string>used=new List<string>();
        int p=1;
        Console.Clear();
        Console.WriteLine(ru ? $"старт: {sw}" : $"start: {sw}");

        while (true){
            Console.WriteLine(ru ? $"\nигрок {p}:" : $"\nplayer {p}:");
            string input= read(ru);

            if (input==null){
                Console.WriteLine(ru ? $"время вышло! игрок {p} проиграл" : $"time up! player {p} lost");
                break;
            }

            input=input.ToLower().Trim();

            if (string.IsNullOrWhiteSpace(input) || used.Contains(input)){
                Console.WriteLine(ru ? "ошибка: пусто или повтор" : "error: empty or used");
                continue;
            }

            if (!dict.Contains(input)){
                Console.WriteLine(ru ? "нет в словаре" : "not in dict");
                continue;
            }

            if (!checkletters(input, sw)){
                Console.WriteLine(ru ? "нельзя собрать" : "cannot build");
                continue;
            }

            used.Add(input);
            Console.WriteLine(ru ? "принято" : "ok");
            p=p==1 ? 2 : 1;
        }
        Console.WriteLine(ru ? "игра окончена" : "game over");
        Console.ReadKey();
    }

    static bool checkletters(string input, string sw){
        string pool=sw;

        foreach (char c in input) {
            int i=pool.IndexOf(c);

            if (i==-1) return false;
            pool = pool.Remove(i,1);
        }
        return true;
    }

    static string read(bool ru){
        DateTime start=DateTime.Now;
        string input="";
        while ((DateTime.Now-start).TotalSeconds<time){
            if (Console.KeyAvailable){
                ConsoleKeyInfo k=Console.ReadKey(true);

                if (k.Key==ConsoleKey.Enter){
                    Console.WriteLine();
                    return input;
                }
                else if (k.Key==ConsoleKey.Backspace && input.Length>0){
                    input=input.Substring(0,input.Length-1);
                    Console.Write("\b \b");
                }
                else if (k.KeyChar!='\0'){
                    input+=k.KeyChar;
                    Console.Write(k.KeyChar);
                }
            }
            Thread.Sleep(10);
        }
        return null;
    }
}