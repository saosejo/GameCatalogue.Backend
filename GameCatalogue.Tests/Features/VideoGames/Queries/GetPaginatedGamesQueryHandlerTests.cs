using AutoMapper;
using FluentAssertions;
using GameCatalogue.Application.Features.VideoGames.Queries;
using GameCatalogue.Application.Models;
using GameCatalogue.Domain.Common;
using GameCatalogue.Domain.Entities;
using GameCatalogue.Domain.Interfaces;
using Moq;
using System.Linq.Expressions;

namespace GameCatalogue.Tests.Features.VideoGames.Queries
{
    public class GetPaginatedGamesQueryHandlerTests
    {
        private readonly Mock<IRepository<VideoGame>> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly GetPaginatedGamesQueryHandler _handler;

        public GetPaginatedGamesQueryHandlerTests()
        {
            _mockRepository = new Mock<IRepository<VideoGame>>();
            _mockMapper = new Mock<IMapper>();
            _handler = new GetPaginatedGamesQueryHandler(_mockRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task Handle_WithoutFilters_ReturnsPaginatedGames()
        {
            // Arrange
            var query = new GetPaginatedGamesQuery
            {
                pageIndex = 1,
                pageSize = 10
            };

            var games = new List<VideoGame>
            {
                new VideoGame { Id = 1, Title = "Game 1", Publisher = "Publisher 1" },
                new VideoGame { Id = 2, Title = "Game 2", Publisher = "Publisher 2" }
            };

            var paginatedGames = new PaginatedList<VideoGame>(games, 2, 1, 10);

            var viewModels = new List<VideoGameViewModel>
            {
                new VideoGameViewModel { Id = 1, Title = "Game 1", Publisher = "Publisher 1" },
                new VideoGameViewModel { Id = 2, Title = "Game 2", Publisher = "Publisher 2" }
            };

            _mockRepository
                .Setup(r => r.GetPaginatedAsync(
                    1,
                    10,
                    null,
                    null))
                .ReturnsAsync(paginatedGames);

            _mockMapper
                .Setup(m => m.Map<List<VideoGameViewModel>>(games))
                .Returns(viewModels);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(2);
            result.TotalCount.Should().Be(2);
            result.PageIndex.Should().Be(1);
            result.TotalPages.Should().Be(1);

            _mockRepository.Verify(r => r.GetPaginatedAsync(
                1, 10, null, null), Times.Once);
        }

        [Fact]
        public async Task Handle_WithSearchTerm_ReturnsFilteredGames()
        {
            // Arrange
            var query = new GetPaginatedGamesQuery
            {
                pageIndex = 1,
                pageSize = 10,
                searchTerm = "Zelda"
            };

            var games = new List<VideoGame>
            {
                new VideoGame { Id = 1, Title = "Zelda Game", Publisher = "Nintendo" }
            };

            var paginatedGames = new PaginatedList<VideoGame>(games, 1, 1, 10);
            var viewModels = new List<VideoGameViewModel>
            {
                new VideoGameViewModel { Id = 1, Title = "Zelda Game", Publisher = "Nintendo" }
            };

            _mockRepository
                .Setup(r => r.GetPaginatedAsync(
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<Expression<Func<VideoGame, bool>>>(),
                    It.IsAny<Func<IQueryable<VideoGame>, IOrderedQueryable<VideoGame>>>()))
                .ReturnsAsync(paginatedGames);

            _mockMapper
                .Setup(m => m.Map<List<VideoGameViewModel>>(games))
                .Returns(viewModels);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(1);
            result.Items.First().Title.Should().Contain("Zelda");

            _mockRepository.Verify(r => r.GetPaginatedAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<Expression<Func<VideoGame, bool>>>(),
                It.IsAny<Func<IQueryable<VideoGame>, IOrderedQueryable<VideoGame>>>()), Times.Once);
        }

        [Fact]
        public async Task Handle_WithSortByTitle_ReturnsSortedGames()
        {
            // Arrange
            var query = new GetPaginatedGamesQuery
            {
                pageIndex = 1,
                pageSize = 10,
                sortBy = "title",
                sortDescending = false
            };

            var games = new List<VideoGame>
            {
                new VideoGame { Id = 1, Title = "A Game" },
                new VideoGame { Id = 2, Title = "B Game" }
            };

            var paginatedGames = new PaginatedList<VideoGame>(games, 2, 1, 10);
            var viewModels = new List<VideoGameViewModel>
            {
                new VideoGameViewModel { Id = 1, Title = "A Game" },
                new VideoGameViewModel { Id = 2, Title = "B Game" }
            };

            _mockRepository
                .Setup(r => r.GetPaginatedAsync(
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<Expression<Func<VideoGame, bool>>>(),
                    It.IsAny<Func<IQueryable<VideoGame>, IOrderedQueryable<VideoGame>>>()))
                .ReturnsAsync(paginatedGames);

            _mockMapper
                .Setup(m => m.Map<List<VideoGameViewModel>>(games))
                .Returns(viewModels);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(2);
            result.Items.First().Title.Should().Be("A Game");
        }


        [Fact]
        public async Task Handle_WithSearchAndSort_AppliesBothFilters()
        {
            // Arrange
            var query = new GetPaginatedGamesQuery
            {
                pageIndex = 1,
                pageSize = 10,
                searchTerm = "Action",
                sortBy = "rating",
                sortDescending = true
            };

            var games = new List<VideoGame>
            {
                new VideoGame { Id = 1, Title = "Action Game 1", Rating = 9 },
                new VideoGame { Id = 2, Title = "Action Game 2", Rating = 8 }
            };

            var paginatedGames = new PaginatedList<VideoGame>(games, 2, 1, 10);
            var viewModels = new List<VideoGameViewModel>
            {
                new VideoGameViewModel { Id = 1, Rating = 9 },
                new VideoGameViewModel { Id = 2, Rating = 8 }
            };

            _mockRepository
                .Setup(r => r.GetPaginatedAsync(
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<Expression<Func<VideoGame, bool>>>(),
                    It.IsAny<Func<IQueryable<VideoGame>, IOrderedQueryable<VideoGame>>>()))
                .ReturnsAsync(paginatedGames);

            _mockMapper
                .Setup(m => m.Map<List<VideoGameViewModel>>(games))
                .Returns(viewModels);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(2);
        }

        [Fact]
        public async Task Handle_EmptySearchTerm_DoesNotApplyFilter()
        {
            // Arrange
            var query = new GetPaginatedGamesQuery
            {
                pageIndex = 1,
                pageSize = 10,
                searchTerm = "   " // Whitespace only
            };

            var games = new List<VideoGame>
            {
                new VideoGame { Id = 1, Title = "Game 1" }
            };

            var paginatedGames = new PaginatedList<VideoGame>(games, 1, 1, 10);
            var viewModels = new List<VideoGameViewModel> { new VideoGameViewModel { Id = 1 } };

            _mockRepository
                .Setup(r => r.GetPaginatedAsync(1, 10, null, null))
                .ReturnsAsync(paginatedGames);

            _mockMapper
                .Setup(m => m.Map<List<VideoGameViewModel>>(games))
                .Returns(viewModels);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            _mockRepository.Verify(r => r.GetPaginatedAsync(1, 10, null, null), Times.Once);
        }
    }
}
