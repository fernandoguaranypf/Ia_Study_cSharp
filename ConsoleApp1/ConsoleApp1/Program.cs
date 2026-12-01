namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal meuCachorro = new Cachorro();
            Animal meuGato = new Gato();

            meuCachorro.EmitirSom(); // Exibe: Au au!
            meuGato.EmitirSom();     // Exibe: Miau!
        }
    }
}