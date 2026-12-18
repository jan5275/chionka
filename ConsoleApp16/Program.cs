Console.Write("podaj ilosc poziomow dla choinki (minimum - 3, maksimum - 15): ");
if(int.TryParse(Console.ReadLine(), out int poziom))
{
    if(poziom>=3 && poziom<=5)
    {
        Console.WriteLine("wybrano liczbe poziomow choinki z poziomem pnia 2");
        Console.WriteLine("   *");
        Console.WriteLine("  / \\");
        Console.WriteLine(" /___\\");
        for(int i = 0; i< poziom; i++)
       
                                  
        {
            
            Console.WriteLine("/_____\\");
        }
        Console.WriteLine(" |   |");
        Console.WriteLine(" |___|");
        Console.Write("podaj ilosc prezentow(maksimum - 3): ");
        if(int.TryParse(Console.ReadLine(), out int prezenty))
        {
            if(prezenty == 0)
            {
                Console.WriteLine("bez prezentow");
            }
            else if(prezenty == 1)
            {
                Console.WriteLine("wybrano 1 prezent");
            }
            else if(prezenty == 2)
            {
                Console.WriteLine("wybrano 2 prezenty");
            }
            else if(prezenty == 3)
            {
                Console.WriteLine("wybrano 3 prezenty");
            }
        }
    }
    else if(poziom>=6 && poziom<=9)
    {
        Console.WriteLine("wybrano liczbe poziomow choinki z poziomem pnia 3");
        Console.WriteLine("   *");
        Console.WriteLine("  / \\");
        Console.WriteLine(" /___\\");
        for (int i = 0; i < poziom; i++)


        {

            Console.WriteLine("/_____\\");
        }
        Console.WriteLine(" |   |");
        Console.WriteLine(" |   |");
        Console.WriteLine(" |___|");
        Console.Write("podaj ilosc prezentow(maksimum - 3): ");
    }
    else if (poziom >= 10 && poziom <= 15)
    {
        Console.WriteLine("wybrano liczbe poziomow choinki z poziomem pnia 4");
        Console.WriteLine("   *");
        Console.WriteLine("  / \\");
        Console.WriteLine(" /___\\");
        for (int i = 0; i < poziom; i++)


        {

            Console.WriteLine("/_____\\");
        }
        Console.WriteLine(" |   |");
        Console.WriteLine(" |   |");
        Console.WriteLine(" |   |");
        Console.WriteLine(" |___|");
        Console.Write("podaj ilosc prezentow(maksimum - 3): ");
    }
    else
    {
        Console.WriteLine("nie mozesz wybrac takiej ilosci poziomow");
    }
}
