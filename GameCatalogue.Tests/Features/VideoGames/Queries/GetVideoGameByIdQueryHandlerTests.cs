using FluentAssertions;
using GameCatalogue.Application.Features.VideoGames.Queries;
using GameCatalogue.Domain.Entities;
using GameCatalogue.Domain.Interfaces;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameCatalogue.Tests.Features.VideoGames.Queries
{
    public class GetVideoGameByIdQueryHandlerTests
    {
        private readonly Mock<IRepository<VideoGame>> _mockRepository;
        private readonly GetVideoGameByIdQueryHandler _handler;

        public GetVideoGameByIdQueryHandlerTests()
        {
            _mockRepository = new Mock<IRepository<VideoGame>>();
            _handler = new GetVideoGameByIdQueryHandler(_mockRepository.Object);
        }

        [Fact]
        public async Task Handle_ExistingId_ReturnsVideoGame()
        {
            // Arrange
            var expectedGame = new VideoGame
            {
                Id = 1,
                Title = "Test Game",
                Publisher = "Test Publisher",
                Genre = "Action",
                Rating = 9.5m
            };

            var query = new GetVideoGameByIdQuery { id = 1 };

            _mockRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(expectedGame);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(1);
            result.Title.Should().Be("Test Game");
            result.Publisher.Should().Be("Test Publisher");
            result.Genre.Should().Be("Action");
            result.Rating.Should().Be(9.5m);

            _mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
        }

        [Fact]
        public async Task Handle_NonExistingId_ReturnsNull()
        {
            // Arrange
            var query = new GetVideoGameByIdQuery { id = 999 };

            _mockRepository
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((VideoGame?)null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeNull();
            _mockRepository.Verify(r => r.GetByIdAsync(999), Times.Once);
        }

        [Fact]
        public async Task Handle_RepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var query = new GetVideoGameByIdQuery { id = 1 };

            _mockRepository
                .Setup(r => r.GetByIdAsync(1))
                .ThrowsAsync(new InvalidOperationException("Database connection failed"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _handler.Handle(query, CancellationToken.None));

            _mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
        }
    }
}
