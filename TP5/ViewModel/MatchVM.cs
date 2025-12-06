using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using System.Collections.Generic;

namespace FlashScore.ViewModel
{
    public partial class MatchVM : ObservableObject
    {
        [ObservableProperty] private string equipeA = "";
        [ObservableProperty] private string equipeB = "";
        [ObservableProperty] private int goalsA;
        [ObservableProperty] private int goalsB;
    }

    public partial class MatchesViewModel : ObservableObject
    {
        private int index = 0;
        public List<MatchVM> Matches { get; set; }

        [ObservableProperty]
        private MatchVM currentMatch;

        [ObservableProperty]
        private MatchVM swappedMatch;

        public MatchesViewModel()
        {
            Matches = new List<MatchVM>
                {
                    new MatchVM {EquipeA="EST",EquipeB="CSS",GoalsA=2,GoalsB=0},
                    new MatchVM {EquipeA="CA",EquipeB="ESS",GoalsA=1,GoalsB=1},
                    new MatchVM {EquipeA="CAB",EquipeB="USM",GoalsA=0,GoalsB=3}
                };

            currentMatch = Matches[index];
            SwappedMatch = new MatchVM
            {
                EquipeA = CurrentMatch.EquipeB,
                EquipeB = CurrentMatch.EquipeA,
                GoalsA = CurrentMatch.GoalsB,
                GoalsB = CurrentMatch.GoalsA
            };

            Application.Current.Dispatcher.StartTimer(TimeSpan.FromSeconds(3), () =>
            {
                index = (index + 1) % Matches.Count;
                CurrentMatch = Matches[index];
                SwappedMatch = new MatchVM
                {
                    EquipeA = CurrentMatch.EquipeB,
                    EquipeB = CurrentMatch.EquipeA,
                    GoalsA = CurrentMatch.GoalsB,
                    GoalsB = CurrentMatch.GoalsA
                };
                return true;
            });
        }
    }
}
