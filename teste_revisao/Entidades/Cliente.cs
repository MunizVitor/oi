using System.Globalization;

namespace teste_revisao.Entidades
{
    public sealed class Cliente
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public bool IsAtivo { get; set; } = true;


        public void InativarCliente()
        {
            IsAtivo = false;
        }
    }
}
