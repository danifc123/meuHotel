namespace Model.Properties
{
  public class Usuario
  {
    #region Key
    public int Id { get; set; }
    #endregion
    #region Properties
    public bool Desativado { get; set; }
    public string Email { get; set; }
    public string Nome { get; set; }
    public string Senha { get; set; }
    #endregion
    public List<Perfil> Perfis { get; set; } = new();
    public List<Imovel> Imoveis { get; set; } = new();


  }
}
