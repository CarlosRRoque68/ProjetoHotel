using MauiAppProjetoHotel.Models;

namespace MauiAppProjetoHotel;

public partial class App : Application
{
    // Correção da Sintaxe: Agora a lista inicia e fecha perfeitamente
    public List<Quarto> Lista_quartos { get; set; } = new List<Quarto>()
    {
        new Quarto()
        {
            Descricao = "Suíte Super Luxo",
            ValorDiariaAdulto = 110.0,
            ValorDiariaCrianca = 55.0
        },
        new Quarto()
        {
            Descricao = "Suíte Luxo",
            ValorDiariaAdulto = 80.0,
            ValorDiariaCrianca = 40.0
        },
        new Quarto()
        {
            Descricao = "Suíte Single",
            ValorDiariaAdulto = 50.0,
            ValorDiariaCrianca = 25.0
        },
        new Quarto()
        {
            Descricao = "Suíte Crise",
            ValorDiariaAdulto = 25.0,
            ValorDiariaCrianca = 12.5
        }
    };

    public App()
    {
        InitializeComponent();

        // Define a página inicial usando o NavigationPage que você configurou
        MainPage = new NavigationPage(new Views.ContratacaoHospedagem());
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(MainPage);
    }
}