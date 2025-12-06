using AfficherListeEtudiant.Models.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;

namespace AfficherListeEtudiant.ViewModels
{
    public partial class AffichierListeEtudiantsVM : ObservableObject
    {
        private AfficherListeEtudiants manager;

        [ObservableProperty]
        private List<Etudiant> etudiants;

        [ObservableProperty]
        private int filterAge;

        [ObservableProperty]
        private string selectedOperator = ">";

        public List<string> Operators => new List<string> { ">", "<", "=" };

        public AffichierListeEtudiantsVM()
        {
            manager = new AfficherListeEtudiants();
            manager.Charger();

            Etudiants = manager.GetListe();
            OnPropertyChanged(nameof(Etudiants));
        }

        [RelayCommand]
        private void TrierParNom()
        {
            if (ControlListeEtudiant())
            {
                manager.TrierParNom();
                Etudiants = manager.GetListe();
            }
        }


        private bool ControlListeEtudiant()
        {
            if (etudiants.Count > 0)
            {
                return true;

            }
            return false;
        }

        private bool ControlFiltrerAge()
        {
            

            if((int)filterAge != null)
            {
                return true;
            }
            return false;
        }

        [RelayCommand]
        private void TrierParAge()
        {

            if (ControlListeEtudiant())
            {
                manager.TrierParAge();
                Etudiants = manager.GetListe();
            }
        }

        [RelayCommand]
        private void FilterParAge()
        {
            Console.WriteLine(filterAge);
            if (ControlFiltrerAge())
            {
                Etudiants = manager.FilterParAge(FilterAge, SelectedOperator);
            }
            else
            {
                Console.WriteLine("not a number");
            }

        }
    }
}