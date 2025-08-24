using Application.Dto;
using Domain.Entity;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.AuthorUseCase
{
    public class UpdateAuthorHandler
    {
        private readonly IAuthorRepository _repository;
        public UpdateAuthorHandler(IAuthorRepository authorRepository)
        {
            _repository = authorRepository;
        }
        public async Task<bool> Handle(AuthorDto authorDto)
        {
            var author = _repository.GetByIdAsync(authorDto.Id);
            if (author == null)
            {
                return false;
            }
            else
            {
                var newAuthor = new Author { Name = authorDto.Name };
                await _repository.UpdateAsync(newAuthor);
                return true;
            }
        }
    }
}
