using System;
public class ExamenSebastian
{
    public static void Main() 
    {
        const string Trap = "Trap found: -1 life";
        const string MsgKo = "You´ve lost !";
        const string MsgOk = "You´ve won !";
        const string MsgInto = "Run....";

        int lives = 3;
        int coins = 0;
        int trapRandom;
        int coinRandom;


        var random = new Random();

        bool flag = true;
        while (flag)
        {
            
            trapRandom = random.Next(1, 3);
            coinRandom = random.Next(1, 4);
            Console.WriteLine();
            if (lives != 0)
            {
                if (coins == 5)
                {
                    Console.WriteLine(MsgOk);
                    flag = false;
                }
                else if (trapRandom == 2)
                {
                    Console.WriteLine(MsgInto);
                    lives = lives - 1;
                    Console.WriteLine(Trap);
                    Console.WriteLine($"Lives : {lives}");
                }
                else if (coinRandom == 1)
                {
                    Console.WriteLine(MsgInto);

                    coins = coins + 1;

                    Console.WriteLine($"Coin found : {coins}");
                }
                
            }
            else
            {
                Console.WriteLine(MsgKo);
                 flag = false;
            }
        }


    }
}