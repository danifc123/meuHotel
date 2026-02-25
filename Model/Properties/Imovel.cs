using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Properties
{
    public class Imovel
    {
        #region Key
        public int Id { get; set; }
        #endregion
        #region Properties
        public string Nome { get; set; }
        public string Cidade { get; set; }
        public string Tipo { get; set; } //casa , apartamento, pousada, etc.
        public List<Quarto> Quartos { get; set; } = new();
        public bool Desativado { get; set; }
        #endregion
    }
}
