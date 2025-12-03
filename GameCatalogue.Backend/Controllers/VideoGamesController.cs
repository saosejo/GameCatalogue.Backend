using Azure.Core;
using GameCatalogue.Application.Features.VideoGames.Commands;
using GameCatalogue.Application.Features.VideoGames.Queries;
using GameCatalogue.Application.Models;
using GameCatalogue.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GameCatalogue.API.Controllers
{
    [ApiVersion("1.0")]
    public class VideoGamesController : BaseApiController
    {
        [HttpGet("GetVideoGames")]
        public async Task<ActionResult<object>> GetVideoGames(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool sortDescending = false)
        {
            try
            {
                var query = new GetPaginatedGamesQuery
                {
                    pageIndex = pageIndex,
                    pageSize = pageSize,
                    searchTerm = searchTerm,
                    sortBy = sortBy,
                    sortDescending = sortDescending
                };

                return Ok(await Mediator.Send(query));
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while retrieving video games");
            }
        }

        [HttpGet("GetVideoGame/{id}")]
        public async Task<ActionResult<VideoGameViewModel>> GetVideoGame(int id)
        {
            try
            {
                return Ok(await Mediator.Send(new GetVideoGameByIdQuery { id = id}));
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while retrieving the video game");
            }
        }

       

        [HttpPut("UpdateVideoGame/{id}")]
        public async Task<ActionResult> UpdateVideoGame(int id, [FromBody] UpdateVideoGameViewModel request)
        {
            try
            {
                if (id != request.Id)
                {
                    return BadRequest("ID mismatch");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                return Ok(await Mediator.Send(new UpdateGameCommand { videoGame = request }));
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while updating the video game");
            }
        }
    }
}
