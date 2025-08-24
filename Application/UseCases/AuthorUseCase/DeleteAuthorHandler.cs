using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.AuthorUseCase
{
    public class DeleteAuthorHandler
    {
        private readonly IAuthorRepository _authorRepository;
        public DeleteAuthorHandler(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }
        public async Task<bool> Handle(int id)
        {
            var author = await _authorRepository.GetByIdAsync(id);
            if (author == null) return false;

            await _authorRepository.DeleteAsync(id);
            return true;
        }

    }
}
