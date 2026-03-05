namespace Uke_3_lekser;

class Program
{
    static void Main(string[] args)
    {
        // Starten på loop.
        // jeg hadde tatt string avslutt = "y" og det gjorde at loopen sluttet etter tatt den bort alt ok.
        string? avslutt;
    
        
        do
        {
        //clearer konsollen før den spør om ting og Printer ut de 2 linjene under.
        Console.Clear();
        Console.WriteLine("Jims kalkulator.\n");
        Console.WriteLine("To Exit after done calculation press N at prompt.\n");

        Console.WriteLine("Divide by 0 will make the fun end and you need to reload program.\n");
            
        
        // begynt først med int men fikk ikke decimal prøvde double på en av de men funket ikke
        // Fant ut at man skal bruk double på de 3 for at alt skal funke.
        Console.WriteLine("Please enter first number: ");
        // markus ga meg noen tips så løste jeg gule linjer ved num1 og num 2 er det en bedre måte?
    
        double num1 = double.Parse(Console.ReadLine() ?? "0");
    
        Console.WriteLine("please choose a operation");
        string? velg = Console.ReadLine();

        Console.WriteLine("Please enter Second number: ");
        double num2 = double.Parse(Console.ReadLine() ?? "+");



        double resultat = 0;
        // velger vilken operasjon den skal bruke.
        switch (velg)
        {
            case "+" : 
            resultat= num1 + num2;
            break;

            case "-" :
            resultat = num1 - num2;
            break;

            case "*" :
            resultat  = num1 * num2;
            break;


            case "/" :

            //if under gjør at den ikke kan deles med 0 og return til start.
            // velger num2 pga det kommer etter / da logisk set brukeren velger 0

            if ( num2 == 0)
                {
                    Console.WriteLine("Cant divide by 0 try again.");
                    return;
                }
                    
                resultat = num1 / num2;
                break;

                default : 
                Console.WriteLine("Try again! du glemte en +,-,/,* funksjon.");
                break;
                    
        }
            //Under viser resultat og at den sjeker for y for og restarte.
            Console.WriteLine($"The total is: {resultat} The program is finished Run again for more functions.");
            Console.WriteLine("Vil du prøve på nytt skriv (y/n)");
            avslutt = Console.ReadLine();
            } while (avslutt == "y");
    }
}
