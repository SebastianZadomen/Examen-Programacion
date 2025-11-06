using System;
public class ExamenSebastian
{
    public static void Main() 
    {
        const string MsgInput = "Introduce el numero secreto del nivel: ";
        const string MsgInputError = "El numero introducido no es correcto ";
        const string Space = " ";
        const string MsgDoor = "Se han generado {0} puertas.";
        const string MsgResult = "Puedes abrir las puertas : ";

        var random = new Random();
        int userInput;
        int portGenerate = random.Next(5, 15);
        bool validateNum = true;

        Console.WriteLine(MsgInput);
        validateNum = Int32.TryParse(Console.ReadLine(), out userInput);

        if (validateNum && userInput != 0)
        {
            Console.WriteLine("----> Estas dentro de if");
            Console.WriteLine(MsgDoor, portGenerate);
            Console.Write(MsgResult);
            for (int i = userInput; i < portGenerate+1; i++)
            {
                Console.WriteLine("----> Has entrado al bucle ");
                  Console.Write(i);
                  Console.Write(Space);
                    i = i + i;
                    i = i - 1;
                
            }
            Console.WriteLine("----> Has salido del bucle");
        }
        else
        {
            Console.WriteLine(MsgInputError);
        }

    }
}