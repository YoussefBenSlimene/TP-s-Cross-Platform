using NSubstitute;
using NumberGuesserPlus.Core.Business;
using NumberGuesserPlus.Core.Entities;
using NumberGuesserPlus.Core.Services;

namespace TestGuesserPlus
{
    public class GameUseCasesTests
    {
        private IGameRepository _stubRepository;
        private GameUseCases _gameUseCases;

        [SetUp]
        public void Setup()
        {
            _stubRepository = Substitute.For<IGameRepository>();
            _gameUseCases = new GameUseCases(_stubRepository);
        }

        [Test]
        public void Constructor_ShouldInitializeNewGame()
        {
            // Assert
            var game = _gameUseCases.GetCurrentGame();
            Assert.That(game, Is.Not.Null);
            Assert.That(game.DataGame.CurrentLevel, Is.EqualTo(1));
        }

        [Test]
        public async Task SaveGameAsync_ShouldCallRepository()
        {
            // Arrange
            _stubRepository.SaveGameAsync(Arg.Any<GameInfo>()).Returns(Task.CompletedTask);

            // Act
            await _gameUseCases.SaveGameAsync();

            // Assert
            await _stubRepository.Received(1).SaveGameAsync(Arg.Any<GameInfo>());
        }

        [Test]
        public async Task LoadGameAsync_WhenSaveExists_ShouldLoadGame()
        {
            // Arrange
            var savedGame = new GameManager();
            savedGame.MakeGuess(savedGame.DataGame.SecretNumber); // Complete first level

            _stubRepository.LoadGameAsync().Returns(savedGame.DataGame);

            // Act
            await _gameUseCases.LoadGameAsync();

            // Assert
            var currentGame = _gameUseCases.GetCurrentGame();
            Assert.That(currentGame.DataGame.TotalScore, Is.EqualTo(savedGame.DataGame.TotalScore));
            Assert.That(currentGame.DataGame.CurrentLevel, Is.EqualTo(1));
        }

        [Test]
        public async Task LoadGameAsync_WhenNoSaveExists_ShouldKeepCurrentGame()
        {
            // Arrange
            _stubRepository.LoadGameAsync().Returns((GameInfo?)null);
            var originalGame = _gameUseCases.GetCurrentGame();

            // Act
            await _gameUseCases.LoadGameAsync();

            // Assert
            var currentGame = _gameUseCases.GetCurrentGame();
            Assert.That(currentGame, Is.SameAs(originalGame));
        }

        [Test]
        public async Task CanLoadGameAsync_WhenSaveExists_ShouldReturnTrue()
        {
            // Arrange
            _stubRepository.GameSaveExistsAsync().Returns(true);

            // Act
            var result = await _gameUseCases.CanLoadGameAsync();

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task CanLoadGameAsync_WhenNoSaveExists_ShouldReturnFalse()
        {
            // Arrange
            _stubRepository.GameSaveExistsAsync().Returns(false);

            // Act
            var result = await _gameUseCases.CanLoadGameAsync();

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void EndGame_ShouldEndCurrentGame()
        {
            // Act
            _gameUseCases.EndGame();

            // Assert
            var game = _gameUseCases.GetCurrentGame();
            Assert.That(game.DataGame.IsGameOver, Is.True);
        }

        [Test]
        public void ResetGame_ShouldResetCurrentGame()
        {
            // Arrange
           

            // Act
            _gameUseCases.ResetGame();

            // Assert
            var game = _gameUseCases.GetCurrentGame();
            Assert.That(game.DataGame.TotalScore, Is.EqualTo(0));
            Assert.That(game.DataGame.CurrentLevel, Is.EqualTo(1));
        }
    }
}
