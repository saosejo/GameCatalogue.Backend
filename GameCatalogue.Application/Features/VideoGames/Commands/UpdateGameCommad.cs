using AutoMapper;
using GameCatalogue.Application.Models;
using GameCatalogue.Domain.Entities;
using GameCatalogue.Domain.Interfaces;
using MediatR;

namespace GameCatalogue.Application.Features.VideoGames.Commands
{
    public class UpdateGameCommand : IRequest<VideoGameViewModel>
    {
        public UpdateVideoGameViewModel? videoGame { get; set; }
    }

    public class CreateGameCommandHandler : IRequestHandler<UpdateGameCommand, VideoGameViewModel>
    {
        private readonly IRepository<VideoGame> _repository;
        private readonly IMapper _mapper;

        public CreateGameCommandHandler(IRepository<VideoGame> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<VideoGameViewModel> Handle(UpdateGameCommand request, CancellationToken cancellationToken)
        {
            if (request.videoGame == null) throw new Exception("No data passed");

            var game = _mapper.Map<VideoGame>(request.videoGame);

            game.UpdatedAt = DateTime.UtcNow;
            return _mapper.Map<VideoGameViewModel>(await _repository.UpdateAsync(game));
        }
    }
}
