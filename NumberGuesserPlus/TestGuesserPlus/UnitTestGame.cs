using NumberGuesserPlus.Core.Entities;

namespace TestGuesserPlus
{
    public class GameTest
    {
        private GameManager _game;

        [SetUp]
        public void Setup()
        {
            _game = new GameManager();
        }

        [Test]
        public void NewGame_ShouldInitializeWithLevel1()
        {
            // Assert
            Assert.That(_game.DataGame.CurrentLevel, Is.EqualTo(1));
            Assert.That(_game.DataGame.TotalScore, Is.EqualTo(0));
            Assert.That(_game.DataGame.IsGameOver, Is.False);
            Assert.That(_game.DataGame.SecretNumber, Is.InRange(1, 100));
        }

        [Test]
        [TestCase(1, 100)]  // Level 1
        [TestCase(2, 200)]  // Level 2  
        [TestCase(3, 300)]  // Level 3
        public void InitializeLevel_ShouldSetCorrectRange(int level, int expectedMaxRange)
        {
            // Arrange
            for (int i = 1; i < level; i++)
            {
                _game.DataGame.IsLevelCompleted = true;
                _game.NextLevel();
            }

            var state = _game.GetCurrentState();

            // Assert 
            Assert.That(state.MinRange, Is.EqualTo(1));
            Assert.That(state.MaxRange, Is.EqualTo(expectedMaxRange));
        }

        [Test]
        public void MakeGuess_WithCorrectPremierNumber_ShouldCompleteLevel()
        {
            // Arrange
            int secretNumber = _game.DataGame.SecretNumber;

            // Act
            var result = _game.MakeGuess(secretNumber);

            Console.WriteLine("guess : " + secretNumber);
            // Assert
            Assert.That(result.IsCorrect, Is.True);
            Assert.That(_game.DataGame.IsLevelCompleted, Is.True);
            Assert.That(_game.DataGame.TotalScore, Is.GreaterThan(0));
        }

        [Test]
        public void Check_WithPrimeNumber_ShouldPass()
        {
            //Arrange
            List<int> primeList = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89, 97, 101, 103, 107, 109, 113, 127, 131, 137, 139, 149, 151, 157, 163, 167, 173, 179, 181, 191, 193, 197, 199, 211, 223, 227, 229, 233, 239, 241, 251, 257, 263, 269, 271, 277, 281, 283, 293, 307, 311, 313, 317, 331, 337, 347, 349, 353, 359, 367, 373, 379, 383, 389, 397, 401, 409, 419, 421, 431, 433, 439, 443, 449, 457, 461, 463, 467, 479, 487, 491, 499, 503, 509, 521, 523, 541, 547, 557, 563, 569, 571, 577, 587, 593, 599, 601, 607, 613, 617, 619, 631, 641, 643, 647, 653, 659, 661, 673, 677, 683, 691, 701, 709, 719, 727, 733, 739, 743, 751, 757, 761, 769, 773, 787, 797, 809, 811, 821, 823, 827, 829, 839, 853, 857, 859, 863, 877, 881, 883, 887, 907, 911, 919, 929, 937, 941, 947, 953, 967, 971, 977, 983, 991, 997];
            int prime_nb = _game.DataGame.SecretNumber;
            bool result = false;

            //Act

            foreach (int number in primeList)
            {
                if (number == prime_nb)
                {
                    Console.WriteLine("number : " + number + "| secret number : " + prime_nb);
                    result = true;
                }
            }

            //Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void MakeGuess_WithWrongNumber_ShouldDecreaseAttempts()
        {
            // Arrange
            int wrongGuess = _game.DataGame.SecretNumber + 1;
            int initialAttempts = _game.GetCurrentState().RemainingAttempts;

            // Act
            _game.MakeGuess(wrongGuess);

            // Assert
            var state = _game.GetCurrentState();
            Assert.That(state.RemainingAttempts, Is.EqualTo(initialAttempts - 1));
        }

        [Test]
        public void MakeGuess_WithAllWrongAttempts_ShouldEndGame()
        {
            // Arrange
            int wrongGuess = _game.DataGame.SecretNumber + 1;
            var state = _game.GetCurrentState();

            // Act - Use all attempts
            for (int i = 0; i < state.MaxAttempts; i++)
            {
                _game.MakeGuess(wrongGuess);
            }

            // Assert
            Assert.That(_game.DataGame.IsGameOver, Is.True);
        }

        [Test]
        public void NextLevel_AfterCompletedLevel_ShouldIncreaseLevel()
        {
            // Arrange
            _game.MakeGuess(_game.DataGame.SecretNumber); // Complete current level

            // Act
            _game.NextLevel();

            // Assert
            Assert.That(_game.DataGame.CurrentLevel, Is.EqualTo(2));
            Assert.That(_game.DataGame.IsLevelCompleted, Is.False);
        }

        [Test]
        public void NextLevel_WithoutCompletingLevel_ShouldNotIncreaseLevel()
        {
            // Arrange
            int initialLevel = _game.DataGame.CurrentLevel;

            // Act
            _game.NextLevel();

            // Assert
            Assert.That(_game.DataGame.CurrentLevel, Is.EqualTo(initialLevel));
        }

        [Test]
        public void Reset_ShouldResetAllGameState()
        {
            // Arrange
            _game.MakeGuess(_game.DataGame.SecretNumber); // Complete level
            _game.NextLevel(); // Go to level 2
            _game.MakeGuess(_game.DataGame.SecretNumber + 1); // Make wrong guess

            // Act
            _game.Reset();

            // Assert
            Assert.That(_game.DataGame.CurrentLevel, Is.EqualTo(1));
            Assert.That(_game.DataGame.TotalScore, Is.EqualTo(0));
            Assert.That(_game.DataGame.IsGameOver, Is.False);
            Assert.That(_game.DataGame.IsLevelCompleted, Is.False);
        }

        //[Test]
        //public void CalculateScore_ShouldBeHigherWithFewerAttempts()
        //{
        //    // Arrange
        //    var gameQuick = new TestableGame(50);
        //    var gameSlow = new TestableGame(50);

        //    // Act - Quick win vs slow win
        //    gameQuick.MakeGuess(50); // 1st attempt

        //    gameSlow.MakeGuess(1);   // 1st attempt (wrong)
        //    gameSlow.MakeGuess(2);   // 2nd attempt (wrong)  
        //    gameSlow.MakeGuess(50);  // 3rd attempt (correct)

        //    // Assert
        //    Assert.That(gameQuick.TotalScore, Is.GreaterThan(gameSlow.TotalScore));
        //}

        [Test]
        public void EndGame_ShouldSetGameOverAndSaveTime()
        {
            // Act
            _game.EndGame();

            // Assert
            Assert.That(_game.DataGame.IsGameOver, Is.True);
            Assert.That(_game.DataGame.LastSavedAt, Is.Not.Null);
        }
    }
}