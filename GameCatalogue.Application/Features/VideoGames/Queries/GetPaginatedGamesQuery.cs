using AutoMapper;
using GameCatalogue.Application.Models;
using GameCatalogue.Domain.Common;
using GameCatalogue.Domain.Entities;
using GameCatalogue.Domain.Interfaces;
using MediatR;
using System.Globalization;
using System.Linq.Expressions;

namespace GameCatalogue.Application.Features.VideoGames.Queries
{
    public class GetPaginatedGamesQuery : IRequest<PaginatedList<VideoGameViewModel>>
    {
        public int pageIndex { get; set; }
        public int pageSize { get; set; }
        public string? searchTerm { get; set; }
        public string? sortBy { get; set; }
        public bool sortDescending { get; set; }
    }

    public class GetPaginatedGamesQueryHandler : IRequestHandler<GetPaginatedGamesQuery, PaginatedList<VideoGameViewModel>>
    {
        private readonly IRepository<VideoGame> _repository;
        private readonly IMapper _mapper;

        public GetPaginatedGamesQueryHandler(IRepository<VideoGame> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PaginatedList<VideoGameViewModel>> Handle(GetPaginatedGamesQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<VideoGame, bool>>? filter = null;

            if (!string.IsNullOrWhiteSpace(request.searchTerm))
            {
                var search = request.searchTerm.ToLower();
                filter = g => g.Title.ToLower().Contains(search) ||
                             (g.Publisher != null && g.Publisher.ToLower().Contains(search)) ||
                             (g.Genre != null && g.Genre.ToLower().Contains(search));
            }

            Func<IQueryable<VideoGame>, IOrderedQueryable<VideoGame>>? orderBy = null;

            if (!string.IsNullOrWhiteSpace(request.sortBy))
            {
                orderBy = request.sortBy.ToLower() switch
                {
                    "title" => q => request.sortDescending ? q.OrderByDescending(g => g.Title) : q.OrderBy(g => g.Title),
                    "publisher" => q => request.sortDescending ? q.OrderByDescending(g => g.Publisher) : q.OrderBy(g => g.Publisher),
                    "releasedate" => q => request.sortDescending ? q.OrderByDescending(g => g.ReleaseDate) : q.OrderBy(g => g.ReleaseDate),
                    "rating" => q => request.sortDescending ? q.OrderByDescending(g => g.Rating) : q.OrderBy(g => g.Rating),
                    "price" => q => request.sortDescending ? q.OrderByDescending(g => g.Price) : q.OrderBy(g => g.Price),
                    _ => q => q.OrderBy(g => g.Title)
                };
            }

            var paginated = await _repository.GetPaginatedAsync(request.pageIndex, request.pageSize, filter, orderBy);

            var mappedItems = _mapper.Map<List<VideoGameViewModel>>(paginated.Items);

            var result = PaginatedList<VideoGameViewModel>.Create(paginated, mappedItems);

            return result;
        }
    }
}
