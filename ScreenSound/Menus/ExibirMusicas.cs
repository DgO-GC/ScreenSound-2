using ScreenSound.Modelos;

namespace ScreenSound.Menus;

internal class ExibirMusicas : Menu
{
    public void Executar(Dictionary<string, Banda> bandasRegistradas)
    {
        Console.Clear();
        ExibirTituloDaOpcao("Exibir músicas de álbum");
        
        Console.Write("Digite a banda cujo álbum deseja visualizar: ");
        string nomeDaBanda = Console.ReadLine()!;
        
        if (bandasRegistradas.ContainsKey(nomeDaBanda))
        {
            Banda banda = bandasRegistradas[nomeDaBanda];
            
            if (banda.Albuns.Count == 0)
            {
                Console.WriteLine($"\nA banda {nomeDaBanda} não possui álbuns registrados!");
                Console.WriteLine("Digite uma tecla para voltar ao menu principal");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            Console.WriteLine($"\nÁlbuns disponíveis da banda {nomeDaBanda}:");
            for (int i = 0; i < banda.Albuns.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {banda.Albuns[i].Nome}");
            }

            Console.Write("\nDigite o número do álbum: ");
            if (int.TryParse(Console.ReadLine(), out int indiceAlbum) && 
                indiceAlbum > 0 && indiceAlbum <= banda.Albuns.Count)
            {
                Album albumSelecionado = banda.Albuns[indiceAlbum - 1];
                
                Console.Clear();
                ExibirTituloDaOpcao($"Músicas do álbum {albumSelecionado.Nome}");
                
                if (albumSelecionado.Musicas.Count == 0)
                {
                    Console.WriteLine("Este álbum não possui músicas registradas.");
                }
                else
                {
                    Console.WriteLine($"Total de músicas: {albumSelecionado.Musicas.Count}");
                    Console.WriteLine($"Duração total: {albumSelecionado.DuracaoTotal} segundos\n");
                    
                    for (int i = 0; i < albumSelecionado.Musicas.Count; i++)
                    {
                        Musica musica = albumSelecionado.Musicas[i];
                        Console.WriteLine($"{i + 1}. {musica.Nome}");
                        Console.WriteLine($"   Duração: {musica.Duracao} segundos");
                        Console.WriteLine($"   Disponível: {(musica.Disponivel ? "Sim" : "Não")}");
                        Console.WriteLine();
                    }
                }
            }
            else
            {
                Console.WriteLine("Número de álbum inválido!");
            }
        }
        else
        {
            Console.WriteLine($"\nA banda {nomeDaBanda} não foi encontrada!");
        }
        
        Console.WriteLine("\nDigite uma tecla para voltar ao menu principal");
        Console.ReadKey();
        Console.Clear();
    }
}

