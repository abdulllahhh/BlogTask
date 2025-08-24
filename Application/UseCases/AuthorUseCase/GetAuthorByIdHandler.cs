using Application.Dto;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.AuthorUseCase
{
    public class GetAuthorByIdHandler
    {
        private readonly IAuthorRepository _repository;
        public GetAuthorByIdHandler(IAuthorRepository repository)
        {
            _repository = repository;
        }
        public async Task<AuthorDto?> Handle(int id)
        {
            var author =  await _repository.GetByIdAsync(id);
            return author == null ? null : new AuthorDto
            {
                Name = author.Name,
            };
            
        }

    }
}
