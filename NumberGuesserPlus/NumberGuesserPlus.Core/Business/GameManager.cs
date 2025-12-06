using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NumberGuesserPlus.Core.Entities
{
    public class GameManager
    {
        private GameInfo game = new GameInfo();
        private readonly Random _random;

        public GameInfo DataGame { get => game; set => game = value; }
        public GameManager()
        {
            _random = new Random();
            game.CurrentLevel = 1;
            game.TotalScore = 0;
            game.CreatedAt = DateTime.UtcNow;
            InitializeLevel();
            
        }

        private void InitializeLevel()
        {
            game.MaxAttempts = Math.Max(3, 12 - game.CurrentLevel * 2); // Diminue avec les niveaux
            game.MinRange = 1;
            game.MaxRange = game.CurrentLevel * 100;

            bool isPremier;
            do
            {
                game.SecretNumber = _random.Next(game.MinRange, game.MaxRange + 1);
                isPremier = IsPrime(game.SecretNumber);

            } while (!isPremier); 

            Console.WriteLine("premier code secret : " + game.SecretNumber);
            game.RemainingAttempts = game.MaxAttempts;
            game.IsLevelCompleted = false;
        }

        public bool IsPrime(int number)
        {
            if (number <= 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            var boundary = (int)Math.Sqrt(number);

            for (int i = 3; i <= boundary; i += 2)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }
        static bool EstPremier(int nombre)
        {
            if (nombre <= 1) return false;  
            if (nombre == 2) return true;   
            if (nombre % 2 == 0) return false; 

            for (int i = 3; i <= Math.Sqrt(nombre); i += 2)
            {
                if (nombre % i == 0)
                    return false;
            }
            return true;
        }
        public (bool IsCorrect, string Message, bool GameOver) MakeGuess(int guess)
        {
            if (game.IsGameOver || game.IsLevelCompleted)
                return (false, "La partie est terminée", true);

            if (game.RemainingAttempts <= 0)
            {
                game.IsGameOver = true;
                return (false, "Plus d'essais disponibles !", true);
            }

            game.RemainingAttempts--;

            if (guess == game.SecretNumber)
            {
                // Calcul du score pour ce niveau
                int levelScore = (game.MaxAttempts - game.RemainingAttempts) * game.CurrentLevel * 10;
                game.TotalScore += levelScore;
                game.IsLevelCompleted = true;

                return (true, $"Bravo ! Nombre {game.SecretNumber} trouvé en {game.MaxAttempts - game.RemainingAttempts} essais. Score +{levelScore}", false);
            }
            bool estPremier = EstPremier(guess);
            string hint2 = estPremier ? "nombre est premier" : "nombre n'est pas premier";
            string hint = guess < game.SecretNumber ? "Trop petit !" + hint2  : "Trop grand !" + hint2;
            string attemptsInfo = $"Il vous reste {game.RemainingAttempts} essai(s)";

            if (game.RemainingAttempts == 0)
            {
                game.IsGameOver = true;
                return (false, $"{hint} {attemptsInfo}. Partie terminée !", true);
            }

            return (false, $"{hint} {attemptsInfo}", false);
        }

        public void NextLevel()
        {
            if (!game.IsLevelCompleted) return;

            game.CurrentLevel++;
            InitializeLevel();
        }

        public void Reset()
        {
            game.CurrentLevel = 1;
            game.TotalScore = 0;
            game.IsGameOver = false;
                game.CreatedAt = DateTime.UtcNow;
            InitializeLevel();
        }

        public void EndGame()
        {
            game.IsGameOver = true;
            game.LastSavedAt = DateTime.UtcNow;
        }

        public GameState GetCurrentState()
        {
            return new GameState
            {
                Level = game.CurrentLevel,
                Score = game.TotalScore,
                MinRange = game.MinRange,
                MaxRange = game.MaxRange,
                RemainingAttempts = game.RemainingAttempts,
                MaxAttempts = game.MaxAttempts
            };
        }
    }

    
}
