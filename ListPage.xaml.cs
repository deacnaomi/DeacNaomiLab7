using System;
using Microsoft.Maui.Controls;
using DeacNaomiLab7.Models;  

namespace DeacNaomiLab7         
{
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

            await App.Database.SaveShopListAsync(slist);
            await Navigation.PopAsync();
        }
        private async void OnChooseButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(
                new ProductPage((ShopList)this.BindingContext)
                {
                    BindingContext = new Product()
                }
            );
        }

        async void OnDeleteItemClicked(object sender, EventArgs e)
        {
            var product = listView.SelectedItem as Product;

            if (product != null)
            {
                await App.Database.DeleteListProductAsync(product.ID);

                var shopl = (ShopList)BindingContext;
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

        async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            var slist = (ShopList)BindingContext;

            await App.Database.DeleteShopListAsync(slist);
            await Navigation.PopAsync();
        }
    }
}
