using Microsoft.EntityFrameworkCore;
using teste_revisao.Contexto;
using teste_revisao.Entidades;

namespace teste_revisao
{
    public class Program
    {
        //ja tem na prova
        static string _connection = "Server=localhost;Port=3306;Database=revisao;Uid=root;Pwd=POSTREGRES_e_BETTER";
        public static void Main(string[] args)
        {
            //já tem na prova
            var builder = WebApplication.CreateBuilder(args);

            builder.Services
              .AddDbContext<ContextoBancoDados>(options => options.UseMySQL(_connection));

            var app = builder.Build();

            //GET
            //consultar todos os elementos (tem um exemplo na prova)
            app.MapGet("/clientes", (ContextoBancoDados contexto) =>
            {
                var clientes = contexto.Clientes.Where(x => x.IsAtivo).ToList();

                if (clientes.Count == 0)
                    return Results.NotFound("Nenhum cliente ativo encontrado.");

                return Results.Ok(clientes);
            });

            //GET ID
            app.MapGet("/clientes/{id}", (string id, ContextoBancoDados contexto) =>
            {
                Guid idConvertido = Guid.Parse(id);

                Cliente cliente = contexto.Clientes.FirstOrDefault(x => x.Id == idConvertido && x.IsAtivo == true)
                ?? throw new InvalidOperationException("Cliente não encontrado");


                return Results.Ok(cliente);
            });

            //POST
            app.MapPost("/clientes", (Cliente cliente, ContextoBancoDados contexto) =>
            {
                try
                {
                    contexto.Clientes.Add(cliente);
                    contexto.SaveChanges();
                    return Results.Ok("Cliente cadastrado com sucesso: " + cliente);
                } catch (Exception ex) {
                    return Results.BadRequest("Erro ao cadastrar cliente: " + ex.Message);
                }
            });

            //PATCH
            app.MapPut("/clientes/{id}", (string id, Cliente clienteAtualizar, ContextoBancoDados contexto) =>
            {
                try
                {
                    Guid idConvertido = Guid.Parse(id);
                    Cliente cliente = contexto.Clientes.First(x => x.Id == idConvertido && x.IsAtivo == true);
                    if (cliente != null)
                    {
                        cliente.Nome = clienteAtualizar.Nome;
                        cliente.CPF = clienteAtualizar.CPF;
                        contexto.Clientes.Update(cliente);
                        contexto.SaveChanges();
                        return Results.Ok("Cliente atualizado com sucesso: " + clienteAtualizar);
                    }
                    else
                    {
                        return Results.NotFound("Cliente não encontrado");
                    }
                }
                catch (Exception ex)
                {
                    return Results.BadRequest("Erro ao atualizar cliente: " + ex.Message);
                }
            });

            //DELETE lógico
            app.MapDelete("/clientes/{id}", (string id, ContextoBancoDados contexto) =>
            {
                Guid idConvertido = Guid.Parse(id);
                Cliente cliente = contexto.Clientes.First(x => x.Id == idConvertido && x.IsAtivo == true);

                if(cliente != null)
                {
                    cliente.InativarCliente();
                    contexto.Clientes.Update(cliente);
                    contexto.SaveChanges();
                    return Results.Ok("Cliente inativado com sucesso: " + cliente);
                }
                else
                {
                    return Results.BadRequest("Cliente não encontrado");
                }
            });

            app.Run();
        }
    }
}
