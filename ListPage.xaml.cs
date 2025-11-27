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

        async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            var slist = (ShopList)BindingContext;

            await App.Database.DeleteShopListAsync(slist);
            await Navigation.PopAsync();
        }
    }
}
