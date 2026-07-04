namespace PedidosApp.API.DTOs;

public record PedidoRequest(

    string nomeCliente,
    decimal valor,
    string descricao,
    string formaDePagamento

);
