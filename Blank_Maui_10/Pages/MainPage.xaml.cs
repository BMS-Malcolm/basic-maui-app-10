using Blank_Maui_10.Models;
using Blank_Maui_10.PageModels;

namespace Blank_Maui_10.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}