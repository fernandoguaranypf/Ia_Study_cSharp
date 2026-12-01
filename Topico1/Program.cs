namespace Topico1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // --- TESTE COM CLASS (Tipo de Referência: compartilha o mesmo endereço) ---
            TermometroClasse t1 = new() { Temperatura = 25.0 };
            TermometroClasse t2 = t1; // t2 aponta para o MESMO termômetro que t1
            t2.Temperatura = 0;       // Altera a temperatura dos dois!

            Console.WriteLine($"CLASS  -> t1.Temperatura: {t1.Temperatura} | t2.Temperatura: {t2.Temperatura}");
            // Saída real: CLASS  -> t1.Temperatura: 0 | t2.Temperatura: 0

            // --- TESTE COM STRUCT (Tipo de Valor: faz uma cópia independente) ---
            TermometroStruct s1 = new() { Temperatura = 25.0 };
            TermometroStruct s2 = s1; // s2 recebe uma CÓPIA real de s1
            s2.Temperatura = 0;       // Altera APENAS s2!

            Console.WriteLine($"STRUCT -> s1.Temperatura: {s1.Temperatura} | s2.Temperatura: {s2.Temperatura}");
            // Saída real: STRUCT -> s1.Temperatura: 25 | s2.Temperatura: 0
        } // <-- Faltava fechar o Main aqui!
    } // <-- E fechar a class Program aqui!

    // --- DEFINIÇÕES FORA DO MAIN E DA CLASS PROGRAM ---
    class TermometroClasse
    {
        public double Temperatura { get; set; }
    }

    struct TermometroStruct
    {
        public double Temperatura { get; set; }
    }
}