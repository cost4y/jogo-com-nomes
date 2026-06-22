using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nomes_jogo_csa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
                        Jogo do Acertou: Perdeu!
                        Desenvolvido por Marco Aurélio
                        Em 28/05/2026 n o Lab 213
                     */
            int oculto;
            int palpite;
            int li;
            int ls;
            int vez;
            int qtde;
            string[] nome = new string[5];
            Random r = new Random();

            // Inicialização dos limites do intervalo e da vez do jogador
            li = 1;
            ls = 100;
            vez = 1;

            // Entrada e validação do número oculto
            /*
            do
            {
                Console.Write("Jogador neutro, digite número entre {0} e {1}: ", li, ls);
                oculto = int.Parse(Console.ReadLine());
            }
            while (oculto <= li || oculto >= ls);
            */

            oculto = r.Next(2, 100);

            do
            {
                Console.Write("Quantos jogadores? (2 até 5) ");
                qtde = int.Parse(Console.ReadLine());
            }
            while (qtde < 2 || qtde > 5);

            for (int i = 0; i < qtde; i++)
            {
                do
                {
                    Console.Write("Nome do jogador {0}: ", i + 1);
                    nome[i] = Console.ReadLine();
                }
                while (nome[i] == "");
            }
            // Looping principal do programa (até que perca)
            do
            {
                // Entrada e validação do palpite
                int erros = 0;

                do
                {
                    Console.Write("{0}, digite um número entre {1} e {2}: ", nome[vez - 1], li, ls);
                    palpite = int.Parse(Console.ReadLine());

                    if (palpite <= li || palpite >= ls)
                    {
                        erros++;

                        if (erros == 1)
                        {
                            Console.WriteLine("\nPercebeu o intervalo ou o monitor está desligado?");
                        }
                        else
                        {
                            if (erros == 2)
                            {
                                Console.WriteLine("\nNão sabia que as regras do jogo estavam de enfeite.");
                                Console.WriteLine("Mais uma chance:");
                            }
                            else
                            {
                                Console.WriteLine("\nPaciência tem limites.");
                                Console.WriteLine("GAME OVER!!!");

                                return;
                            }
                        }
                    }

                }
                while (palpite <= li || palpite >= ls);

                // Recomposição dos limites / Mensagem de "Perdeu"
                if (palpite < oculto)
                {
                    li = palpite;
                }
                else
                {
                    if (palpite > oculto)
                    {
                        ls = palpite;
                    }
                    else
                    {
                        Console.WriteLine("Parabéns {0}, você perdeu!!!", nome[vez - 1]);
                    }
                }

                // Troca a vez do jogador
                vez++;
                if (vez > qtde)
                {
                    vez = 1;
                }
            }
            while (oculto != palpite);

        }
    }
}

        
