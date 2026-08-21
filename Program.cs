namespace Lista
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> ListaNumeros = new List<int>();
            List<int> ListaRepetidos = new List<int>();
            List<int> ListaNaoRepetidos = new List<int>();
            while (true)
            {
                Console.WriteLine("Digite números para a lista (Envie 0 para parar)");
                int numero = int.Parse(Console.ReadLine());
                if (numero == 0)
                {
                    break;
                }
                ListaNumeros.Add(numero);
            }
            foreach (int numero in ListaNumeros)
            {
                int quantidade = 0;
                foreach (int numero2 in ListaNumeros)
                {
                    if (numero == numero2)
                    {
                        quantidade++;
                    }
                }
                if (quantidade > 1)
                {
                    if (!ListaRepetidos.Contains(numero))
                    {
                        ListaRepetidos.Add(numero);
                    }
                }
                else
                {
                    ListaNaoRepetidos.Add(numero);
                }
            }
            Console.WriteLine("Números Digitados: " + string.Join(", ", ListaNumeros));
            Console.WriteLine("Números Repetidos: " + string.Join(", ", ListaRepetidos));
            Console.WriteLine("Números Não Repetidos: " + string.Join(", ", ListaNaoRepetidos));
        }
    }
}