using BugaLoredanaLab7.Models;

namespace BugaLoredanaLab7;

public partial class ProductPage : ContentPage
{
    ShopList sl;

    public ProductPage(ShopList slist)
    {
        InitializeComponent();
        sl = slist; // Stocheaz? lista curent?
    }

    // 1. Salvarea/Actualizarea Produsului Predefinit
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var product = (Product)BindingContext;
        await App.Database.SaveProductAsync(product);
        listView.ItemsSource = await App.Database.GetProductsAsync();
        BindingContext = new Product(); // Reseteaz? formularul dup? salvare
    }

    // 2. ?tergerea Produsului Predefinit
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var product = listView.SelectedItem as Product;

        if (product != null) // Verific? dac? un element a fost selectat
        {
            await App.Database.DeleteProductAsync(product);
            listView.ItemsSource = await App.Database.GetProductsAsync();
            BindingContext = new Product(); // Reseteaz? formularul dup? ?tergere
        }
    }

    // 3. Ad?ugarea Produsului la Lista de Cump?r?turi
    async void OnAddButtonClicked(object sender, EventArgs e)
    {
        // Prelu?m produsul selectat
        var p = listView.SelectedItem as Product;

        // Verific?m dac? un produs a fost selectat
        if (p != null)
        {
            // Crearea leg?turii ListProduct (M-la-M)
            var lp = new ListProduct()
            {
                ShopListID = sl.ID, // ID-ul listei curente (din constructor)
                ProductID = p.ID // ID-ul produsului selectat
            };

            await App.Database.SaveListProductAsync(lp);
            // Seteaz? proprietatea de navigare (op?ional, pentru SQLiteNetExtensions)
            p.ListProducts = new List<ListProduct> { lp };

            // Navigheaz? înapoi la ListPage (Pasul 13)
            await Navigation.PopAsync();
        }
        // Dac? nu e selectat nimic, nu se întâmpl? nimic.
    }

    // 4. Înc?rcarea Listei de Produse la afi?are
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        listView.ItemsSource = await App.Database.GetProductsAsync();

        // Asigur?-te c? BindingContext-ul pentru formular este setat la prima afi?are:
        if (BindingContext == null)
        {
            BindingContext = new Product();
        }
    }
}