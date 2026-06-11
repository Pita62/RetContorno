Console.WriteLine("Tamanho do retângulo:");

Console.Write("Largura..: ");
int largura = Convert.ToInt32(Console.ReadLine());

Console.Write("Altura...: ");
int altura = Convert.ToInt32(Console.ReadLine());

if (largura < 1 || largura > 10 || altura < 1 || altura > 10)
{
    Console.WriteLine("As medidas devem estar entre 1 e 10.");
}
else
{
    int linhaAtual = 1;
    while (linhaAtual <= altura)
    {
        int colunaAtual = 1;
        while (colunaAtual <= largura)
        {
            // Se for a borda de cima, de baixo, da esquerda ou da direita
            if (linhaAtual == 1 || linhaAtual == altura || colunaAtual == 1 || colunaAtual == largura)
            {
                Console.Write("*");
            }
            else
            {
                Console.Write(" "); // Espaço em branco no meio
            }

            colunaAtual += 1;
        }

        Console.WriteLine(); // Pula de linha no final de cada fileira
        linhaAtual += 1;
    }
}
