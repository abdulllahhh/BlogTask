using Application.Dto;
using Domain.Interfaces;
using Domain.Entity;
using System.Reflection.Metadata;
namespace Application.UseCases.AuthorUseCase
{
    public class CreateAuthorHandler
    {
        private readonly IAuthorRepository _repository;
        public CreateAuthorHandler(IAuthorRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<AuthorDto> Handle(string name)
        {
            var author = new Author();
            author.Name = name;
            await _repository.AddAsync(author);

            return new AuthorDto { Id = author.Id, Name = author.Name };
        }
    }
}
