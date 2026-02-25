using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Properties
{
    public class Perfil : Usuario
    {
        #region Key
        public int Id { get; set; }
        #endregion
        #region Porprieties
        public bool Desativar { get; set; }
        public string Cargo { get; set; }
        #endregion
    }
}
