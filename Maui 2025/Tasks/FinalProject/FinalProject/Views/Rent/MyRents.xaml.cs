using FinalProject.ViewModels.Login;
using FinalProject.ViewModels.Rent;

namespace FinalProject.Views.Rent;

/// <summary>
/// 
/// </summary>
/// <seealso cref="Microsoft.Maui.Controls.ContentPage" />
public partial class MyRents : ContentPage
{
    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="MyRentsViewModel" /> class.
    /// </summary>
    /// <param name="vm">The vm.</param>
    public MyRents(MyRentsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
    #endregion

    #region Methods    
    /// <summary>
    /// reload on appearing
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        MyRentsViewModel? vm = BindingContext as MyRentsViewModel;
        if (vm != null)
        {
            vm.LoadRents.Execute(null);
        }
    }
    #endregion
}