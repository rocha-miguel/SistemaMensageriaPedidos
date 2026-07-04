using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PedidosApp.API.Contexts;
using PedidosApp.API.DTOs;
using PedidosApp.API.Entities;
using PedidosApp.API.Messages;

namespace PedidosApp.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PedidosController(DataContext context, RabbitMQMessage message) : ControllerBase {


    [HttpPost]
    public async Task<IActionResult> PostAsync([FromBody] PedidoRequest request) {

        var pedido = new Pedido {
            NomeCliente = request.nomeCliente,
            Valor = request.valor,
            Descricao = request.descricao,
            FormaDePagamento = request.formaDePagamento,
        };

        await context.AddAsync(pedido);
        await context.SaveChangesAsync();

        await message.PublishAsync(pedido);

        return StatusCode(201, new PedidoResponse(

            id: pedido.Id.ToString(),
            nomeCliente: pedido.NomeCliente,
            valor: pedido.Valor,
            descricao: pedido.Descricao,
            dataHora: pedido.DataHora.ToString("dd/MM/yyyy HH:mm:ss"),
            formaDePagamento: pedido.FormaDePagamento,
            mensagem: "Pedido processado com sucesso."

            ));
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync() {

        var pedidos = await context.Set<Pedido>().AsNoTracking().ToListAsync();

        var response = pedidos.Select(pedido => new PedidoResponse(
        id: pedido.Id.ToString(),
        nomeCliente: pedido.NomeCliente,
        valor: pedido.Valor,
        descricao: pedido.Descricao,
        dataHora: pedido.DataHora.ToString("dd/MM/yyyy HH:mm:ss"),
        formaDePagamento: pedido.FormaDePagamento
    ));

        return Ok(response);
    }
}
