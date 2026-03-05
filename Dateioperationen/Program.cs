using System.Reflection.Metadata.Ecma335;

namespace Dateioperationen
{
    internal class Program
    {

        static void Main(string[] args)
        {
            string abfrage, lösung;
            const string V = "j";

            

            do
            {
                Console.Clear();
                Console.WriteLine("Galgenspiel");
                Console.WriteLine("Spieler 1, Worteingabe: ");
                lösung = Console.ReadLine().Trim().ToLower();
                char[] erraten = new char[lösung.Length];

                
                for (int i = 0; i < erraten.Length; i++)
                {
                    erraten[i] = '_';
                }

                int fehler = 0;
                int maxFehler = 10;

                while (fehler < maxFehler && new string(erraten) != lösung)
                {
                    Console.Clear();

                    Console.WriteLine("Wort: ");
                    for (int j = 0; j < lösung.Length; j++)
                    {
                        Console.Write(erraten[j] + " ");
                    }

                    Console.WriteLine("\nRate einen Buchstaben:");
                    string eingabe = Console.ReadLine().Trim().ToLower();

                    if (eingabe.Length != 1 || !char.IsLetter(eingabe[0]))
                    {
                        Console.WriteLine("Ungültige Eingabe. Bitte einen Buchstaben eingeben.");
                        continue;
                    }

                    char letter = eingabe[0];
                    bool treffer = false;

                    for (int s = 0; s < lösung.Length; s++)
                    {
                        if (lösung[s] == letter)
                        {
                            erraten[s] = letter;
                            treffer = true;
                        }
                    }

                    if (treffer)
                    {
                        Console.WriteLine("Buchstabe kommt vor!");
                    }
                    else
                    {
                        Console.WriteLine("Buchstabe kommt nicht vor!");
                        fehler++;
                    }

                    Console.WriteLine($"Fehlversuche: {fehler} / {maxFehler}");
                    Console.WriteLine("Möchtest du das Wort auflösen? j/n");
                    string auflösung = Console.ReadLine().Trim().ToLower();
                    if (auflösung == "j")
                    {
                        Console.Clear();
                        Console.WriteLine("Gebe deinen Tip ab:");
                        string tip = Console.ReadLine().Trim().ToLower();
                        bool gelöst = lösung.Equals(tip);
                        if (gelöst)
                        {
                            Console.WriteLine("Herzlichen Glückwunsch! Du hast das Wort erraten: " + lösung);

                        }
                        else
                        {
                            Console.WriteLine("Leider verloren. Das Wort war: " + lösung);
                        }
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Drücke Enter für den nächsten Versuch...");
                        Console.ReadLine();


                        if (new string(erraten) == lösung)
                        {
                            Console.WriteLine("Herzlichen Glückwunsch! Du hast das Wort erraten: " + lösung);
                        }
                        else
                        {
                            Console.WriteLine("Leider verloren. Das Wort war: " + lösung);
                        }
                    }
                }

                Console.WriteLine("Neues Spiel? j/n");
                abfrage = Console.ReadLine().Trim().ToLower();

            } while (abfrage == V);
        }
    }
}
