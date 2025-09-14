using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views;

public partial class Relatorio : ContentPage
{
    // Lista em memória para não precisar consultar o banco toda hora
    private List<Produto> todosProdutos = new();

    public Relatorio()
    {
        InitializeComponent();
        CarregarProdutos();
    }

    private async void CarregarProdutos()
    {
        try
        {
            // Busca todos os produtos do banco
            todosProdutos = await App.Db.GetProdutos();
            RelatorioList.ItemsSource = todosProdutos;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", $"Falha ao carregar produtos: {ex.Message}", "OK");
        }
    }

    private void OnFiltrarClicked(object sender, EventArgs e)
    {
        if (todosProdutos == null || todosProdutos.Count == 0)
        {
            DisplayAlert("Aviso", "Nenhum produto encontrado.", "OK");
            return;
        }

        var inicio = dt_inicial.Date;
        var fim = dt_final.Date;

        // Filtra os produtos pelo período selecionado
        var filtrados = todosProdutos
            .Where(p => p.DataCadastro.Date >= inicio && p.DataCadastro.Date <= fim)
            .OrderByDescending(p => p.DataCadastro)
            .ToList();

        RelatorioList.ItemsSource = filtrados;
    }
}
