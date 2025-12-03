using AutoMapper;
using FluentAssertions;
using GameCatalogue.Application.Features.VideoGames.Commands;
using GameCatalogue.Application.Models;
using GameCatalogue.Domain.Entities;
using GameCatalogue.Domain.Interfaces;
using Moq;
using Xunit;

namespace GameCatalogue.Tests.Features.VideoGames.Commands
{
    public class UpdateGameCommandHandlerTests
    {
        private readonly Mock<IRepository<VideoGame>> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly CreateGameCommandHandler _handler;

        public UpdateGameCommandHandlerTests()
        {
            _mockRepository = new Mock<IRepository<VideoGame>>();
            _mockMapper = new Mock<IMapper>();
            _handler = new CreateGameCommandHandler(_mockRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task Handle_ValidCommand_UpdatesGameSuccessfully()
        {
            // Arrange
            var updateViewModel = new UpdateVideoGameViewModel
            {
                Id = 1,
                Title = "Updated Game",
                Publisher = "Updated Publisher",
                Genre = "Action"
            };

            var command = new UpdateGameCommand
            {
                videoGame = updateViewModel
            };

            var mappedGame = new VideoGame
            {
                Id = 1,
                Title = "Updated Game",
                Publisher = "Updated Publisher",
                Genre = "Action"
            };

            var updatedGame = new VideoGame
            {
                Id = 1,
                Title = "Updated Game",
                Publisher = "Updated Publisher",
                Genre = "Action",
                UpdatedAt = DateTime.UtcNow
            };

            var resultViewModel = new VideoGameViewModel
            {
                Id = 1,
                Title = "Updated Game",
                Publisher = "Updated Publisher",
                Genre = "Action"
            };

            _mockMapper
                .Setup(m => m.Map<VideoGame>(updateViewModel))
                .Returns(mappedGame);

            _mockRepository
                .Setup(r => r.UpdateAsync(It.IsAny<VideoGame>()))
                .ReturnsAsync(updatedGame);

            _mockMapper
                .Setup(m => m.Map<VideoGameViewModel>(updatedGame))
                .Returns(resultViewModel);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(1);
            result.Title.Should().Be("Updated Game");
            result.Publisher.Should().Be("Updated Publisher");

            _mockMapper.Verify(m => m.Map<VideoGame>(updateViewModel), Times.Once);
            _mockRepository.Verify(r => r.UpdateAsync(It.Is<VideoGame>(g =>
                g.UpdatedAt != null &&
                g.UpdatedAt.Value.Date == DateTime.UtcNow.Date)), Times.Once);
            _mockMapper.Verify(m => m.Map<VideoGameViewModel>(updatedGame), Times.Once);
        }

        [Fact]
        public async Task Handle_NullVideoGame_ThrowsException()
        {
            // Arrange
            var command = new UpdateGameCommand
            {
                videoGame = null
            };

            // Assert
            var exception = await Assert.ThrowsAsync<Exception>(
                () => _handler.Handle(command, CancellationToken.None));

            exception.Message.Should().Be("No data passed");

            _mockMapper.Verify(m => m.Map<VideoGame>(It.IsAny<UpdateVideoGameViewModel>()), Times.Never);
            _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<VideoGame>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ValidCommand_SetsUpdatedAtToUtcNow()
        {
            // Arrange
            var updateViewModel = new UpdateVideoGameViewModel
            {
                Id = 1,
                Title = "Test Game"
            };

            var command = new UpdateGameCommand
            {
                videoGame = updateViewModel
            };

            var mappedGame = new VideoGame { Id = 1, Title = "Test Game" };
            var updatedGame = new VideoGame { Id = 1, Title = "Test Game", UpdatedAt = DateTime.UtcNow };
            var resultViewModel = new VideoGameViewModel { Id = 1, Title = "Test Game" };

            _mockMapper.Setup(m => m.Map<VideoGame>(updateViewModel)).Returns(mappedGame);
            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<VideoGame>())).ReturnsAsync(updatedGame);
            _mockMapper.Setup(m => m.Map<VideoGameViewModel>(updatedGame)).Returns(resultViewModel);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _mockRepository.Verify(r => r.UpdateAsync(It.Is<VideoGame>(g =>
                g.UpdatedAt.HasValue &&
                g.UpdatedAt.Value <= DateTime.UtcNow &&
                g.UpdatedAt.Value >= DateTime.UtcNow.AddSeconds(-5))), Times.Once);
        }

        [Fact]
        public async Task Handle_RepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var updateViewModel = new UpdateVideoGameViewModel { Id = 1, Title = "Test" };
            var command = new UpdateGameCommand { videoGame = updateViewModel };
            var mappedGame = new VideoGame { Id = 1 };

            _mockMapper.Setup(m => m.Map<VideoGame>(updateViewModel)).Returns(mappedGame);
            _mockRepository
                .Setup(r => r.UpdateAsync(It.IsAny<VideoGame>()))
                .ThrowsAsync(new InvalidOperationException("Database error"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _handler.Handle(command, CancellationToken.None));
        }
    }
}