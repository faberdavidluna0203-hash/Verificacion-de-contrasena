/*Aquí se genera la conexión para que sean validos los "Any". Es decir, se usa esto para poder usar metodos de extensión como "Any"*/
using System.Linq;


public class Validador
{   
        public static bool ValidarContraseña(string contraseña)
        {
            bool mayuscula, minuscula, numero, caracterEspecial;

            int longitudCon = 8;
            if (contraseña.Length < longitudCon) 
            {
                Console.WriteLine("\n¡La contraseña no cumple con los digitos mínimos!");
            }

            mayuscula = contraseña.Any(char.IsUpper);
            if (!mayuscula)
            {
                Console.WriteLine("\n¡La contraseña no tiene ninguna letra mayúscula!");
            }

            minuscula = contraseña.Any(char.IsLower);
            if (!minuscula)
            {
                Console.WriteLine("\n¡La contraseña no tiene ninguna letra minúscula!");
            }

            numero = contraseña.Any(char.IsDigit);
            if (!numero)
            {
                Console.WriteLine("\n¡La contraseña no tiene ningún número!");
            }

            caracterEspecial = contraseña.Any(c => !char.IsLetterOrDigit(c));
            if (!caracterEspecial)
            {
                Console.WriteLine("\n¡La contraseña debe tener al menos un caracter especial!\n");
            }    


             if (mayuscula && minuscula && numero && caracterEspecial && contraseña.Length >= 8)
             {
                 return true;
             }
             return false;
        }

    public static void Main(string[] args)
    {
        string contraseña;
        bool VerificadorContraseña;



        do
        {
            Console.Write("Escribe una contraseña. \n");
            Console.Write("\n");
            Console.WriteLine(
            " Esta debe contener al menos: \n" +
            " - Una mayúsucula \n" +
            " - Una minúscula \n" +
            " - Un caracter especial \n" +
            " - Un números\n" +
            " - Mínimo 8 digitos\n");
            contraseña = Console.ReadLine();

            VerificadorContraseña = ValidarContraseña(contraseña);

            if (VerificadorContraseña)
            {
                Console.WriteLine("\nVaya, ¡tu contraseña es lo suficientemente segura!");
                Console.WriteLine();
                Console.WriteLine("Presiona cualquier botón para salir");
                Console.ReadKey();         
            }

            else
            {
                Console.WriteLine("\nLo siento, la contraseña que ingresaste no es valida, intenta comprobar los requisitos y vuelve a intentarlo.");
                Console.WriteLine("Presiona cualquier tecla para volver a intentarlo");
                Console.ReadKey();
                Console.Clear();
            }
        }
        while (!VerificadorContraseña);
    }

   
}