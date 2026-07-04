namespace PedidosApp.API.Entities;

public class Pedido {

    public Guid Id { get; set; } = Guid.NewGuid();

    public string NomeCliente { get; set; } = string.Empty;

    public decimal Valor { get; set; } = 0;

    public DateTime DataHora { get; set; } = DateTime.Now;

    public string Descricao { get; set; } = string.Empty;

    public string FormaDePagamento { get; set; } = string.Empty;
}
