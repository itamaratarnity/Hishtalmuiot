using Task2.ViewModels;

namespace Task2.Views
{
    public partial class UsersPage : ContentPage
    {
        public UsersPage(UsersPageViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }

}
