
using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Media;

namespace TermoBrowser.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly string[] palavras =
    {
        "MUNDO", "LIVRO", "PEDRA", "NUVEM", "FOLHA",
        "BARCO", "CAMPO", "PORTA", "SONHO", "TIGRE",
        "PRAIA", "FRUTA", "CHUVA", "NOITE", "VENTO",
        "PONTE", "PLANO", "CARTA", "FESTA", "mentaL",
        "TRIGO", "BRISA", "FAROL", "LIMAO", "SINAL",
        "COBRA", "TRONO", "GRUTA", "CLIMA", "FORTE"
    };

    private string palavraSecreta = "";
    private int linhaAtual = 0;

    public ObservableCollection<GuessRow> BoardRows { get; } = CriarTabuleiro();

    private static ObservableCollection<GuessRow> CriarTabuleiro()
    {
        var linhas = new ObservableCollection<GuessRow>();

        for (int i = 0; i < 6; i++)
        {
            linhas.Add(new GuessRow());
        }

        return linhas;
    }

    [ObservableProperty]
    public partial string Greeting { get; set; } =
        "Descubra a palavra secreta de 5 letras!";

    [ObservableProperty]
    public partial int CurrentLevel { get; set; } = 1;

    [ObservableProperty]
    public partial int AttemptsUsed { get; set; } = 0;

    [ObservableProperty]
    public partial string Guess { get; set; } = "";

    [ObservableProperty]
    public partial string Message { get; set; } = "";

    [ObservableProperty]
    public partial bool GameStarted { get; set; } = false;

    [ObservableProperty]
    public partial bool GameOver { get; set; } = false;

    [ObservableProperty]
    public partial bool IsLevelWon { get; set; } = false;

    [ObservableProperty]
    public partial bool ShowStartButton { get; set; } = true;

    [ObservableProperty]
    public partial bool ShowExitMessage { get; set; } = false;

    [RelayCommand]
    private void StartGame()
    {
        GameStarted = true;
        ShowStartButton = false;
        ShowExitMessage = false;

        ReiniciarNivel();

        Greeting = "Nível " + CurrentLevel;
        Message = "Digite uma palavra de 5 letras!";
    }

    [RelayCommand]
    private void ReturnToMenu()
    {
        GameStarted = false;
        ShowStartButton = true;
        ShowExitMessage = false;

        Greeting = "Descubra a palavra secreta de 5 letras!";
        Message = "";
    }

    [RelayCommand]
    private void ExitGame()
    {
        GameStarted = false;
        ShowStartButton = false;
        ShowExitMessage = true;

        Greeting = "Até a próxima!";
        Message = "Para sair, feche esta aba do navegador.";
    }

    [RelayCommand]
    private void SubmitGuess()
    {
        if (!GameStarted || GameOver || IsLevelWon)
            return;

        string tentativa = Guess.Trim().ToUpperInvariant();

      if (tentativa.Length != 5)
{
    Message = "A palavra precisa ter 5 letras!";
    return;
}

    for (int i = 0; i < tentativa.Length; i++)
{
    if (!char.IsLetter(tentativa[i]))
    {
        Message = "Digite somente letras!";
        return;
    }
}

        PintarTentativa(tentativa);

        AttemptsUsed++;
        linhaAtual++;

        if (tentativa == palavraSecreta)
        {
            IsLevelWon = true;

            if (CurrentLevel == 30)
            {
                Message = "Parabéns! Você concluiu os 30 níveis!";
            }
            else
            {
                Message = "Você acertou! Avance para o próximo nível!";
            }
        }
        else if (AttemptsUsed == 6)
        {
            GameOver = true;
            Message = "Fim de jogo! A palavra era " + palavraSecreta;
        }
        else
        {
            Message = "Você errou! Tente novamente.";
        }

        Guess = "";
    }

    private void PintarTentativa(string tentativa)
    {
        GuessRow linha = BoardRows[linhaAtual];

        char[] letrasDisponiveis = palavraSecreta.ToCharArray();
        bool[] letrasVerdes = new bool[5];

        for (int i = 0; i < 5; i++)
        {
            LetterTile casa = linha.Tiles[i];

            casa.Letter = tentativa[i].ToString();
            casa.Foreground = Brushes.White;
            casa.Background = new SolidColorBrush(Color.Parse("#4b4c4d"));

            if (tentativa[i] == palavraSecreta[i])
            {
                casa.Background = new SolidColorBrush(Color.Parse("#4b8b52"));
                letrasDisponiveis[i] = '\0';
                letrasVerdes[i] = true;
            }
        }

        for (int i = 0; i < 5; i++)
        {
            if (letrasVerdes[i])
                continue;

            int posicao = Array.IndexOf(letrasDisponiveis, tentativa[i]);

            if (posicao >= 0)
            {
                linha.Tiles[i].Background =
                    new SolidColorBrush(Color.Parse("#d6b94f"));

                letrasDisponiveis[posicao] = '\0';
            }
        }
    }

    [RelayCommand]
    private void NextLevel()
    {
        if (!IsLevelWon || CurrentLevel >= 30)
            return;

        CurrentLevel++;
        ReiniciarNivel();

        Greeting = "Nível " + CurrentLevel;
        Message = "Nova palavra! Boa sorte!";
    }

    [RelayCommand]
    private void RetryLevel()
    {
        ReiniciarNivel();

        Greeting = "Nível " + CurrentLevel;
        Message = "Tente descobrir a palavra!";
    }

    private void ReiniciarNivel()
    {
        palavraSecreta = palavras[CurrentLevel - 1];

        AttemptsUsed = 0;
        Guess = "";
        GameOver = false;
        IsLevelWon = false;

        linhaAtual = 0;

        foreach (GuessRow linha in BoardRows)
        {
            foreach (LetterTile casa in linha.Tiles)
            {
                casa.Letter = "";
                casa.Background = Brushes.White;
                casa.Foreground = Brushes.Black;
            }
        }
    }
}

public class GuessRow
{
    public ObservableCollection<LetterTile> Tiles { get; } = new();

    public GuessRow()
    {
        for (int i = 0; i < 5; i++)
        {
            Tiles.Add(new LetterTile());
        }
    }
}

public partial class LetterTile : ObservableObject
{
    [ObservableProperty]
    private string letter = "";

    [ObservableProperty]
    private IBrush background = Brushes.White;

    [ObservableProperty]
    private IBrush foreground = Brushes.Black;
}
