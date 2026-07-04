namespace PedidosApp.API.DTOs;

public record PedidoResponse(

    string id,
    string nomeCliente,
    decimal valor,
    string descricao,
    string dataHora,
    string formaDePagamento,
    string? mensagem = null

);
