using NumberGuesserPlus.Core.Entities;

namespace TestGuesserPlus
{
    //public class TestableGame : Game
    //{
    //    private readonly int _fixedSecretNumber;

    //    public TestableGame(int secretNumber) : base()
    //    {
    //        _fixedSecretNumber = secretNumber;

    //        // Réinitialiser correctement sans créer de cycle
    //        ForceSetSecretNumber(secretNumber);
    //    }

    //    public void ForceSetSecretNumber(int number)
    //    {
    //        // Utiliser la réflexion pour forcer la valeur du nombre secret
    //        var secretNumberField = typeof(Game).GetField("_random",
    //            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

    //        // Réinitialiser les propriétés directement
    //        SecretNumber = number;
    //        MinRange = 1;
    //        MaxRange = 100;
    //        RemainingAttempts = MaxAttempts;
    //        IsLevelCompleted = false;
    //    }

    //    protected override void InitializeLevel()
    //    {
    //        // Appeler la logique de base pour la configuration du niveau
    //        MaxAttempts = Math.Max(3, 12 - CurrentLevel * 2);
    //        MinRange = 1;
    //        MaxRange = CurrentLevel * 100;
    //        RemainingAttempts = MaxAttempts;
    //        IsLevelCompleted = false;

    //        // Utiliser le nombre fixe au lieu d'un aléatoire
    //        SecretNumber = _fixedSecretNumber;
    //    }
    //}
}
