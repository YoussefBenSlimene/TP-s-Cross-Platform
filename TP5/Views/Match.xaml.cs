using FlashScore.ViewModel;

namespace FlashScore.Views;

public partial class Match : ContentPage
{
    public Match()
    {
        InitializeComponent();
        BindingContext = new MatchesViewModel();
    }
}
