Console.WriteLine("Vul text in:");
String text = Console.ReadLine();

Console.WriteLine("Kies welke methode je wilt gebruiken:");
Console.WriteLine("1: for");
Console.WriteLine("2: while");
Console.WriteLine("3: do-while");

String keuze = Console.ReadLine();

switch (keuze)
{
    case "1":
        {
            for (int i = text.Length - 1; i >= 0; i--)
            {
                Console.Write(text[i]);
            }
        }
        break;
    case "2":
        {
            int i = text.Length - 1;
            while (i >= 0)
            {
                Console.Write(text[i]);
                i--;
            }
        }
        break;
    case "3":
        {
            int i = text.Length - 1;
            do
            {
                Console.Write(text[i]);
                i--;
            }while (i >= 0);
        }
        break;
    default:
        Console.WriteLine("Vul een geldige optie in!");
        break;
}