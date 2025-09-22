using System.Collections.Generic;

namespace _13i_console;

internal class Program
{
    static Random random = new Random();
    static List<int> list = new List<int>();
    static void Main(string[] args)
    {
        InitializeList(10);
        while (true) {
            int num = 0;
            try
            {
                num = WriteMenu();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return;
            }
            Console.WriteLine($"A {num}. számot választottad");
            MenuSwitch(num);
            Console.ReadKey();
        }
    }
    static void InitializeList(int num, int min = 1, int max = 10)
    {
        for (int i = 0; i < num; i++)
        {
            list.Add(random.Next(min, max + 1));//1,2,3,4,5,6,7,8,9
        }
    }
    static void MenuSwitch(int num)
    {
        switch (num)
        {
            case 1:
                Console.WriteLine(String.Join(';', list));
                break;
            case 2:
                //char letter = Char.MinValue;
                //string word = letter.ToString() + letter.ToString() + letter.ToString() + letter.ToString();
                //Console.Write("kolbász" + word + "eddig tart");
                //Console.WriteLine(word.Length + " hosszú");
                Console.WriteLine("Add meg a számot amit a liszához szeretnél adni!");
                Console.Write("Szám: ");
                int valueToAdd = CheckNum();
                list.Add(valueToAdd);
                break;
            case 3:
                Console.WriteLine("A legnagyobb szám: " + list.Max());
                break;
            case 4:
                Console.WriteLine("A legkisebb szám: " + list.Min());
                break;
            case 5:
                Console.WriteLine("Add meg melyik számot szeretnéd kitörölni!");
                Console.Write("Szám: ");
                int numberToDelete = CheckNum();
                list.Remove(numberToDelete);
                break;
            case 6:
                Console.WriteLine("Kilépés az alkalmazásból...");
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine("A számnak 1 és 6 között kell lennie");
                break;
        }
    }
    /*
     default values:
     int: 0
     double: 0
     char: Char.MinValue: \0
     bool: false
     string: null
     List<T>: null
     */
    static int CheckNum()
    {
        int choosenNumber = 0;
        if (int.TryParse(Console.ReadLine(), out choosenNumber))
        {
            return choosenNumber;
        }
        else
        {
            Console.WriteLine("Hibás szám megadás");
            return default;
        }
    }
    static int WriteMenu()
    {
        Console.Clear();
        Console.WriteLine("1. adatok listázása");
        Console.WriteLine("2. adat létrehozása");
        Console.WriteLine("3. legnagyobb adat");
        Console.WriteLine("4. legkisebb adat");
        Console.WriteLine("5. adat törlése");
        Console.WriteLine("6. kilépés");
        int choosenNumber = CheckNum();

        if (choosenNumber < 1 || choosenNumber > 6)
        {
            throw new Exception("Helytelen szám");
        }
        return choosenNumber;
    }
}
