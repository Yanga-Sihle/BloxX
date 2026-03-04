using BloxX.ViewModels;
using System.ComponentModel;
using Xamarin.Forms;

namespace BloxX.Views
{
    public partial class ItemDetailPage : ContentPage
    {
        public ItemDetailPage()
        {
            InitializeComponent();
            BindingContext = new ItemDetailViewModel();
        }
    }
}