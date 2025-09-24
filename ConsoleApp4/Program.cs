using System.Reflection.Metadata.Ecma335;

namespace ConsoleApp4;

internal class Program
{
    static List<string> list = new List<string>();
    static void Main(string[] args)
    {
        list.Add("kolbasz");
        list.Add("kenyer");
        list.Add("virsli");
        list.Add("ehesvagyok");
        list.Add("krumpli");
        while (true)
        {
            menu();
            Console.ReadKey();
            Console.Clear();
        }

    }
    
    static void menu()
    {
        writemenu();
        SwitchMenu(Console.ReadLine());
    }
    static void SwitchMenu(string cmd)
    {
        switch (cmd.ToLower())
        {
            case "list":
                listgenyo();
                break;
            case "add":
                addgenyo();
                break;
            case "clear":
                cleargenyo();
                break;
            case "remove":
                removegenyo();
                break;
            case "exit":
                exitgenyo();
                break;
            default:
                    Console.WriteLine("You didnt choose anything");
                break;
        }
    }
    static void listgenyo()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        for (int i = 0; i < list.Count; i++) {
            Console.WriteLine(list[i]);
        }
        Console.ForegroundColor = ConsoleColor.White;

    }
    static void addgenyo()
    {
        Console.WriteLine("Please write down what you would like to add to the list: ");
        string chosenshit = Console.ReadLine();
        list.Add(chosenshit);
        Console.WriteLine("Successfully added to the list, " + chosenshit);
    }
    static void cleargenyo()
    {
        list.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("List successfully cleared");
        Console.ForegroundColor = ConsoleColor.White;
    }
    static void removegenyo()
    {
        Console.WriteLine("Please specify what you want to remove: ");
        string item = Console.ReadLine();
        if (list.Remove(item))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{item} removed");
            Console.ForegroundColor = ConsoleColor.White;
        }
        else {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"{item} not found");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
    static void exitgenyo()
    {
        Environment.Exit(0);
    }
    static void writemenu()
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        #region
        Console.WriteLine("       _                                              _    ");
        Console.WriteLine("      | |                                            | |   ");
        Console.WriteLine("   ___| |__   ___  ___  __   ____ _  __ _ _   _  ___ | | __");
        Console.WriteLine("  / _ \\ '_ \\ / _ \\/ __| \\ \\ / / _` |/ _` | | | |/ _ \\| |/ /");
        Console.WriteLine(" |  __/ | | |  __/\\__ \\  \\ V / (_| | (_| | |_| | (_) |   < ");
        Console.WriteLine("  \\___|_| |_|\\___||___/   \\_/ \\__,_|\\__, |\\__, |\\___/|_|\\_\\");
        Console.WriteLine("                                     __/ | __/ |           ");
        Console.WriteLine("                                    |___/ |___/            ");

        Console.WriteLine();
        Console.WriteLine();

        #endregion
        Console.ForegroundColor = ConsoleColor.Cyan;


        Console.WriteLine(" Commands: ");
        Console.WriteLine("     -list");
        Console.WriteLine("     -add");
        Console.WriteLine("     -clear");
        Console.WriteLine("     -remove");
        Console.WriteLine("     -exit");
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.White;

    }
}