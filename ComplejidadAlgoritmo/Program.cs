internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Complejidad de Algoritmos\n");
        //Console.WriteLine("Complejidad Big O(1)\n");

        ////var nombres = new List<string>() { "Ileny", "Alondra", "Jose", "Juan", "Alejandro", "Karla"};

        //var primero = (List<string> arreglo) => arreglo != null && arreglo.Count > 0 ?

        //                arreglo[0] : "Lista Vacia";

        //Console.WriteLine(primero(nombres));

        Console.WriteLine("Complejidad Big O(n)\n");

        var numeros = new List<int>() { 45, 22, 53, 500, 2000, 10000, 0, 1 };

        var numeroMayor = (List<int> arreglo) => 
        {
            if (arreglo == null || arreglo.Count == 0)
            {
                return 0;
            }
            
                int mayor = arreglo[0];
                for (int i = 1; i < arreglo.Count; i++) 
                { 
                    if (arreglo[i]> mayor) 
                    { 
                        mayor = arreglo[i];
                    }
                
                }
            return mayor;
        };

        int may = numeroMayor(numeros); 

        Console.WriteLine("El numero mayor es: " + may );

        Console.ReadKey();
    }
}