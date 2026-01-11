using MindCare.ViewModels;
using System.ComponentModel;
using Xamarin.Forms;

namespace MindCare.Views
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