using ShiritoriApp.ViewModels;

namespace ShiritoriApp.Views;

public partial class StatsPage : ContentPage
{
    // The same GameViewModel object that the Play page received
    public StatsPage(GameViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}
