using AfficherListeEtudiant.ViewModels;

namespace AfficherListeEtudiant.Views;

public partial class AffichierListeEtudiantsView : ContentPage
{
	public AffichierListeEtudiantsView()
	{
		InitializeComponent();
		BindingContext = new AffichierListeEtudiantsVM();
	}
}