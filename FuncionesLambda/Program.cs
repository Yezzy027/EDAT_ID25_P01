using FuncionesLambda;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Expresion Lambda como funcion");

        //Func<int, int, int> b = (a) => a*2;

        //int resultado = b(4);

        //Console.WriteLine("El resultado es:"+resultado);


        //Func<int, int, int> suma = (a, b) => a + b;

        //int resultado = suma(4,6);

        //Console.WriteLine("El resultado es:" + resultado);


        Func<int, int, int> mayor = (a, b) => {

            if (a > b)
            {
                return a;
            }
            else
            {
                return b;
            }
        };



        int resultado = mayor(4, 6);

        Console.WriteLine("El mayor es:" + resultado);



        //Persona pers = new Persona();

        //int intEdad=18;

        //intEdad++;
        //intEdad++;

        //Console.WriteLine("El valor de la variable edad es:"+intEdad);
        //Console.WriteLine("Direccion de memoria es:"+ 0x0000006C1857E828);

        Console.ReadKey();
    }
}