
using BugaLoredanaLab7.Models;
namespace BugaLoredanaLab7;
public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        Shop selectedShop = (ShopPicker.SelectedItem as Shop);
        slist.ShopID = selectedShop.ID;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)
       this.BindingContext)
        {
            BindingContext = new Product()
        });

    }
    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {
        // 1. Ob?inem produsul selectat din ListView
        var productToDelete = listView.SelectedItem as Product;

        // Verific?m dac? un produs a fost selectat
        if (productToDelete != null)
        {
            // Ob?inem ID-ul listei de cump?r?turi curente
            var shopl = (ShopList)BindingContext;

            // 2. Apel?m o metod? de ?tergere (DeleteListProductAsync) care va fi definit? la Pasul 3.
            await App.Database.DeleteListProductAsync(shopl.ID, productToDelete.ID);

            // 3. Reîmprosp?t?m lista afi?at?
            listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
        }
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var items = await App.Database.GetShopsAsync();
        ShopPicker.ItemsSource = (System.Collections.IList)items;
        ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

        var shopl = (ShopList)BindingContext;

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }
}