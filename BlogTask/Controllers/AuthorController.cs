using Application.Dto;
using Application.UseCases.AuthorUseCase;
using Microsoft.AspNetCore.Mvc;

namespace BlogTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly CreateAuthorHandler _createHandler;
        private readonly GetAuthorByIdHandler _getHandler;
        private readonly UpdateAuthorHandler _updateHandler;
        private readonly DeleteAuthorHandler _deleteHandler;

        public AuthorController(
            CreateAuthorHandler createHandler,
            GetAuthorByIdHandler getHandler,
            UpdateAuthorHandler updateHandler,
            DeleteAuthorHandler deleteHandler
            )
        {
            _createHandler = createHandler;
            _getHandler = getHandler;
            _updateHandler = updateHandler;
            _deleteHandler = deleteHandler;
        }

        [HttpPost]
        public async Task<ActionResult<AuthorDto>> Create([FromBody] AuthorDto request)
        {
            var result = await _createHandler.Handle(request.Name);
            return Ok(new AuthorDto { Id = result.Id, Name = result.Name });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<AuthorDto>> GetById(int id)
        {
            var result = await _getHandler.Handle(id);
            if (result == null) return NotFound();
            return Ok(new AuthorDto { Id = result.Id, Name = result.Name });
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] AuthorDto request)
        {
            var success = await _updateHandler.Handle(request);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> Delete(int id)
        {
            var success = await _deleteHandler.Handle(id);
            return success ? NoContent() : NotFound();
        }
    }
}
