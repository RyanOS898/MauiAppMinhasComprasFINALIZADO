using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views;

public partial class NovoProduto : ContentPage
{
    public NovoProduto()
    {
        InitializeComponent();
    }

    private async void ToolbarItem_Clicked(object sender, EventArgs e)
    {
        try
        {
            var p = new Produto
            {
                Descricao = txt_descricao.Text,
                Quantidade = double.TryParse(txt_quantidade.Text, out var qtd) ? qtd : 0,
                Preco = double.TryParse(txt_preco.Text, out var pre) ? pre : 0,
                DataCadastro = dt_dataCompra.Date
            };

            await App.Db.Insert(p);
            await DisplayAlert("Sucesso!", "Registro Inserido", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "OK");
        }
    }
}