using ScreenSound.Modelos;

namespace ScreenSound.Menus;

internal class RegistrarMusica : Menu
{
    public void Executar(Dictionary<string, Banda> bandasRegistradas)
    {
        Console.Clear();
        ExibirTituloDaOpcao("Registro de músicas");
        
        Console.Write("Digite a banda cujo álbum deseja adicionar música: ");
        string nomeDaBanda = Console.ReadLine()!;
        
        if (bandasRegistradas.ContainsKey(nomeDaBanda))
        {
            Banda banda = bandasRegistradas[nomeDaBanda];
            
            if (banda.Albuns.Count == 0)
            {
                Console.WriteLine($"\nA banda {nomeDaBanda} não possui álbuns registrados!");
                Console.WriteLine("Primeiro registre um álbum para poder adicionar músicas.");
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
                
                Console.Write("Digite o nome da música: ");
                string nomeMusica = Console.ReadLine()!;
                
                Console.Write("Digite a duração da música em segundos: ");
                if (int.TryParse(Console.ReadLine(), out int duracao))
                {
                    Console.Write("A música está disponível no plano? (s/n): ");
                    string disponivel = Console.ReadLine()!.ToLower();
                    bool estaDisponivel = disponivel == "s" || disponivel == "sim";
                    
                    Musica novaMusica = new Musica(banda, nomeMusica)
                    {
                        Duracao = duracao,
                        Disponivel = estaDisponivel
                    };
                    
                    albumSelecionado.AdicionarMusica(novaMusica);
                    
                    Console.WriteLine($"\nA música '{nomeMusica}' foi adicionada ao álbum '{albumSelecionado.Nome}' com sucesso!");
                    Console.WriteLine($"Duração: {duracao} segundos");
                    Console.WriteLine($"Disponível: {(estaDisponivel ? "Sim" : "Não")}");
                }
                else
                {
                    Console.WriteLine("Duração inválida! A música não foi registrada.");
                }
            }
            else
            {
                Console.WriteLine("Número de álbum inválido! A música não foi registrada.");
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
