using Task2.Models;
using Task2.Services;
using Task2.ViewModels;

namespace Task2.Views;

public partial class AddUserPage : ContentPage
{
    public AddUserPage(AddUserPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}