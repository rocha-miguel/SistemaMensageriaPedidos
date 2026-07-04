using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedidosApp.API.Entities;

namespace PedidosApp.API.Mappings;

public class PedidoMap : IEntityTypeConfiguration<Pedido> {
    public void Configure(EntityTypeBuilder<Pedido> builder) {

        builder.ToTable("PEDIDOS");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id);

        builder.Property(p => p.NomeCliente).IsRequired().HasMaxLength(150);

        builder.Property(p => p.Valor).IsRequired().HasPrecision(10, 2);

        builder.Property(p => p.DataHora).IsRequired();

        builder.Property(p => p.Descricao).IsRequired().HasMaxLength(250);

        builder.Property(p => p.FormaDePagamento).IsRequired().HasMaxLength(100);
    }
}
