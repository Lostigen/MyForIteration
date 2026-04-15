namespace MyForIteration;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("En enkel for-loop som räknar upp till 10.");
        for (int i = 1; i <= 10; i++)
        {
            string result = OddOrEvenIf(i);
            string budordet = Budord(i);
            Console.WriteLine("{0}: är ett {1} tal.", i, result);
            Console.WriteLine("{0}", budordet);
        }
        // Vänta
        Console.ReadLine();
    }

    // En bättre metod för att visa syftet med Case-switch
    private static string Budord(int number)
    {
        switch (number)
        {
            case 0:
                return "Du skall icke pusha trasig kod till main-branchen.";
            case 1:
                return "Du skall inga andra gudar hava jämte mig.";
            case 2:
                return "Du skall inte missbruka Herrens, din Guds, namn.";
            case 3:
                return "Tänk på vilodagen, så att du helgar den.";
            case 4:
                return "Hedra din fader och din moder.";
            case 5:
                return "Du skall inte dräpa.";
            case 6:
                return "Du skall inte begå äktenskapsbrott.";
            case 7:
                return "Du skall inte stjäla.";
            case 8:
                return "Du skall inte bära falskt vittnesbörd mot din nästa.";
            case 9:
                return "Du skall inte hava begärelse till din nästas hus.";
            case 10:
                return "Du skall inte hava begärelse till din nästas hustru...";
            default:
                return "Lev, lär och koda – och kom ihåg ditt semikolon.";
        }
    }

    // Metod för att ta emot en int och en case-switch avgör om det talet är udda eller jämnt
    private static string OddOrEvenCase(int number)
    {
        switch (number % 2)
        {
            case 0:
                return "even";
            case 1:
                return "odd";
            default:
                return "unknown";
        }
    }
    // Udda eller jämt med if
    private static string OddOrEvenIf(int number)
    {
        if (number % 2 == 0) return "even";
        return "odd"; // Om det inte var jämnt, MÅSTE det vara udda!
    }

}
