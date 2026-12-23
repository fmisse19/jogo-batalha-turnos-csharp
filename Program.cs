int vidaJogador = 200;
int VidaChefao = 300;

// INÍCIO DA CAIXA DO COMBATE (WHILE)
while (vidaJogador > 0 && VidaChefao > 0)
{
    Console.WriteLine("Sua vida: " + vidaJogador + " | Chefao: " + VidaChefao);
    Console.WriteLine("Jogador, o que voce pretende fazer?");
    Console.WriteLine("1 - Atacar");
    Console.WriteLine("2 - Curar");

    int escolha = int.Parse(Console.ReadLine());

    if (escolha == 1)
    {
        if (vidaJogador > 250)
        {
            VidaChefao = VidaChefao - 100;
            Console.WriteLine("MODO LENDARIO! Seu ataque deu o dobro de dano (100)!");
        }
        else
        {
            VidaChefao = VidaChefao - 50;
            Console.WriteLine("Voce atacou o chefao e tirou 50 de vida!");
        }
    }
    else
    {
        vidaJogador = vidaJogador + 50;
        Console.WriteLine("Voce usou cura e recuperou 50 de vida!");
    }

    // Contra-ataque do Chefão (acontece em todo turno)
    vidaJogador = vidaJogador - 35;
    Console.WriteLine("O chefao contra-atacou e tirou 35 de sua vida!");
    Console.WriteLine("--------------------------------------------------");
}
// FIM DA CAIXA DO COMBATE (WHILE)

// CHECAGEM FINAL (FORA DO WHILE)
if (VidaChefao <= 0)
{
    Console.WriteLine("Parabens! Voce derrotou o chefao!");
}
else
{
    Console.WriteLine("Game over! O chefao te derrotou.");
}
