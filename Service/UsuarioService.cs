using Model.Properties;
using Repository.Repositories;

namespace Service
{
    public class UsuarioService
    {
        private readonly UsuarioRepository _repository;
    
        public UsuarioService(UsuarioRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<Usuario>> getUsuarios()
        {
            return _repository.getUsuarios();
        }
    }
} 