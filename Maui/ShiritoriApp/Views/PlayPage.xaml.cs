using ShiritoriApp.ViewModels;

namespace ShiritoriApp.Views;

public partial class PlayPage : ContentPage
{
    // The page asks for the ViewModel in its constructor (dependency injection).
    // The container builds it and hands it over
    public PlayPage(GameViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}
