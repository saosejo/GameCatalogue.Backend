using GameCatalogue.Domain.Common;
using GameCatalogue.Domain.Entities;
using GameCatalogue.Domain.Interfaces;
using MediatR;
using System.Globalization;
using System.Linq.Expressions;

namespace GameCatalogue.Application.Features.VideoGames.Queries
{
    public class GetVideoGameByIdQuery : IRequest<VideoGame?>
    {
        public int id { get; set; }
    }

    public class GetVideoGameByIdQueryHandler : IRequestHandler<GetVideoGameByIdQuery, VideoGame?>
    {
        private readonly IRepository<VideoGame> _repository;

        public GetVideoGameByIdQueryHandler(IRepository<VideoGame> repository)
        {
            _repository = repository;
        }

        public async Task<VideoGame?> Handle(GetVideoGameByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetByIdAsync(request.id); ;
        }
    }
}
