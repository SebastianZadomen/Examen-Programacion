using System;
public class ExamenSebastian
{
    public static void Main() 
    {
        const string MsgOut = "Los numeros divisores de {0} son : ";
        const string MsgInput = "Introduce un numero (0 para salir)";
        const string MsgKo = "Programa finalizado....";
        const string Space = " ";
        int userNum ;

        do
        {
            
                Console.WriteLine(MsgInput);
                userNum = Convert.ToInt32(Console.ReadLine());
            if (userNum != 0)
            {
                Console.Write(MsgOut, userNum);
                for (int i = 1; i < userNum + 1; i++)
                {
                    if (userNum % i == 0)
                    {
                        Console.Write(i);
                        Console.Write(Space);
                    }

                }
                Console.WriteLine("");
            }
            else
            {
                Console.WriteLine(MsgKo);
            }
        }
        while (userNum != 0);

    }
}