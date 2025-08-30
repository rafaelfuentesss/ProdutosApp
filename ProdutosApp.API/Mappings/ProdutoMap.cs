using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProdutosApp.API.Entities;

namespace ProdutosApp.API.Mappings
{
    public class ProdutoMap : IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> builder)
        {
            //mapeamento do nome da tabela
            builder.ToTable("PRODUTO");

            //mapeamento do campo chave primaria
            builder.HasKey(p => p.Id);

            //Mapemaneto dos campos da tabela
            builder.Property(p => p.Id).HasColumnName("ID");
            builder.Property(p => p.Nome).HasColumnName("NOME").HasMaxLength(100).IsRequired();
            builder.Property(p => p.Preco).HasColumnName("PRECO").HasColumnType("decimal(10,2)").IsRequired();
            builder.Property(p => p.Quantidade).HasColumnName("QUANTIDADE").IsRequired();
            builder.Property(p => p.DataCriacao).HasColumnName("DATACRIACAO").IsRequired();
            builder.Property(p => p.Ativo).HasColumnName("ATIVO").IsRequired();
            builder.Property(p => p.CategoriaId).HasColumnName("CATEGORIA_ID").IsRequired();

            //mapeamento do relacionamento
            builder.HasOne(p => p.Categoria) //produto tem 1 categoria
                    .WithMany(c => c.Produtos) //categoria tem muitos produtos
                    .HasForeignKey(p => p.CategoriaId); //chave estrangeira 
        }
    }
}
