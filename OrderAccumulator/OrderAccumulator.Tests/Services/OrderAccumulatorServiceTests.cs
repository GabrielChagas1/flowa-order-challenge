using OrderAccumulator.API.Models;
using OrderAccumulator.API.Services;
using OrderAccumulator.API.Validators;

namespace OrderAccumulator.Tests.Services;

public class OrderAccumulatorServiceTests
{
    [Fact]
    public void Compra_deve_aumentar_exposicao()
    {
        var service = CreateService();

        var result = service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 100,
            Preco = 10.00m
        });

        Assert.Equal(OrderProcessingStatus.Accepted, result.Status);
        Assert.True(result.Success);
        Assert.Equal(1000.00m, result.Exposure);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public void Venda_deve_diminuir_exposicao()
    {
        var service = CreateService();

        service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 100,
            Preco = 10.00m
        });

        var result = service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "V",
            Quantidade = 40,
            Preco = 10.00m
        });

        Assert.Equal(OrderProcessingStatus.Accepted, result.Status);
        Assert.True(result.Success);
        Assert.Equal(600.00m, result.Exposure);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public void Ativos_devem_ter_exposicoes_independentes()
    {
        var service = CreateService();

        var petr4 = service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 10,
            Preco = 10.00m
        });

        var vale3 = service.ProcessOrder(new OrderRequest
        {
            Ativo = "VALE3",
            Lado = "C",
            Quantidade = 20,
            Preco = 10.00m
        });

        var viia4 = service.ProcessOrder(new OrderRequest
        {
            Ativo = "VIIA4",
            Lado = "V",
            Quantidade = 30,
            Preco = 10.00m
        });

        Assert.Equal(100.00m, petr4.Exposure);
        Assert.Equal(200.00m, vale3.Exposure);
        Assert.Equal(-300.00m, viia4.Exposure);

        var petr4Depois = service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 1,
            Preco = 1.00m
        });

        Assert.Equal(101.00m, petr4Depois.Exposure);
    }

    [Fact]
    public void Ordem_exatamente_no_limite_positivo_deve_ser_aceita()
    {
        var service = CreateService();

        var result = service.ProcessOrder(new OrderRequest
        {
            Ativo = "VALE3",
            Lado = "C",
            Quantidade = 10_000,
            Preco = 100.00m
        });

        Assert.Equal(OrderProcessingStatus.Accepted, result.Status);
        Assert.True(result.Success);
        Assert.Equal(1_000_000.00m, result.Exposure);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public void Ordem_acima_do_limite_positivo_deve_ser_rejeitada()
    {
        var service = CreateService();

        service.ProcessOrder(new OrderRequest
        {
            Ativo = "VALE3",
            Lado = "C",
            Quantidade = 10_000,
            Preco = 100.00m
        });

        var result = service.ProcessOrder(new OrderRequest
        {
            Ativo = "VALE3",
            Lado = "C",
            Quantidade = 1,
            Preco = 0.01m
        });

        Assert.Equal(OrderProcessingStatus.RejectedByLimit, result.Status);
        Assert.False(result.Success);
        Assert.Equal(1_000_000.00m, result.Exposure);
        Assert.Equal("Limite de exposição financeira excedido.", result.ErrorMessage);
    }

    [Fact]
    public void Ordem_exatamente_no_limite_negativo_deve_ser_aceita()
    {
        var service = CreateService();

        var result = service.ProcessOrder(new OrderRequest
        {
            Ativo = "VIIA4",
            Lado = "V",
            Quantidade = 10_000,
            Preco = 100.00m
        });

        Assert.Equal(OrderProcessingStatus.Accepted, result.Status);
        Assert.True(result.Success);
        Assert.Equal(-1_000_000.00m, result.Exposure);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public void Ordem_acima_do_limite_negativo_deve_ser_rejeitada()
    {
        var service = CreateService();

        service.ProcessOrder(new OrderRequest
        {
            Ativo = "VIIA4",
            Lado = "V",
            Quantidade = 10_000,
            Preco = 100.00m
        });

        var result = service.ProcessOrder(new OrderRequest
        {
            Ativo = "VIIA4",
            Lado = "V",
            Quantidade = 1,
            Preco = 0.01m
        });

        Assert.Equal(OrderProcessingStatus.RejectedByLimit, result.Status);
        Assert.False(result.Success);
        Assert.Equal(-1_000_000.00m, result.Exposure);
        Assert.Equal("Limite de exposição financeira excedido.", result.ErrorMessage);
    }

    [Fact]
    public void Ordem_rejeitada_nao_deve_alterar_exposicao()
    {
        var service = CreateService();

        service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 10_000,
            Preco = 100.00m
        });

        var rejected = service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 1,
            Preco = 1.00m
        });

        var acceptedAfterRejection = service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "V",
            Quantidade = 1,
            Preco = 1.00m
        });

        Assert.Equal(OrderProcessingStatus.RejectedByLimit, rejected.Status);
        Assert.Equal(1_000_000.00m, rejected.Exposure);
        Assert.Equal(OrderProcessingStatus.Accepted, acceptedAfterRejection.Status);
        Assert.Equal(999_999.00m, acceptedAfterRejection.Exposure);
    }

    [Fact]
    public void Ordem_com_quantidade_invalida_deve_ser_rejeitada()
    {
        var service = CreateService();

        service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 100,
            Preco = 10.00m
        });

        var result = service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 100_000,
            Preco = 10.00m
        });

        var probe = service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 1,
            Preco = 1.00m
        });

        Assert.Equal(OrderProcessingStatus.Invalid, result.Status);
        Assert.False(result.Success);
        Assert.Equal(1000.00m, result.Exposure);
        Assert.Equal("Quantidade deve ser um número inteiro positivo menor que 100.000.", result.ErrorMessage);
        Assert.Equal(OrderProcessingStatus.Accepted, probe.Status);
        Assert.Equal(1001.00m, probe.Exposure);
    }

    [Fact]
    public void Ordem_com_preco_invalido_deve_ser_rejeitada()
    {
        var service = CreateService();

        service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 100,
            Preco = 10.00m
        });

        var result = service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 1,
            Preco = 10.005m
        });

        var probe = service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 1,
            Preco = 1.00m
        });

        Assert.Equal(OrderProcessingStatus.Invalid, result.Status);
        Assert.False(result.Success);
        Assert.Equal(1000.00m, result.Exposure);
        Assert.Equal("Preço deve ser múltiplo de 0,01.", result.ErrorMessage);
        Assert.Equal(OrderProcessingStatus.Accepted, probe.Status);
        Assert.Equal(1001.00m, probe.Exposure);
    }

    [Fact]
    public void Ordem_com_ativo_invalido_deve_ser_rejeitada()
    {
        var service = CreateService();

        var result = service.ProcessOrder(new OrderRequest
        {
            Ativo = "ABCD4",
            Lado = "C",
            Quantidade = 1,
            Preco = 10.00m
        });

        Assert.Equal(OrderProcessingStatus.Invalid, result.Status);
        Assert.False(result.Success);
        Assert.Null(result.Exposure);
        Assert.Equal("Ativo inválido. Valores permitidos: PETR4, VALE3 e VIIA4.", result.ErrorMessage);
    }

    [Fact]
    public void Ordem_com_ativo_em_minusculas_ou_com_espacos_deve_ser_aceita()
    {
        var service = CreateService();

        var petr4 = service.ProcessOrder(new OrderRequest
        {
            Ativo = " petr4 ",
            Lado = "C",
            Quantidade = 100,
            Preco = 10.00m
        });

        var vale3 = service.ProcessOrder(new OrderRequest
        {
            Ativo = "vale3",
            Lado = "C",
            Quantidade = 20,
            Preco = 5.00m
        });

        var exposures = service.GetExposures();

        Assert.Equal(OrderProcessingStatus.Accepted, petr4.Status);
        Assert.Equal(1000.00m, petr4.Exposure);
        Assert.Equal(OrderProcessingStatus.Accepted, vale3.Status);
        Assert.Equal(100.00m, vale3.Exposure);
        Assert.Equal(1000.00m, exposures["PETR4"]);
        Assert.Equal(100.00m, exposures["VALE3"]);
        Assert.Equal(0m, exposures["VIIA4"]);
    }

    [Fact]
    public void Ordem_com_payload_nulo_deve_ser_invalida()
    {
        var service = CreateService();

        var result = service.ProcessOrder(null);

        Assert.Equal(OrderProcessingStatus.Invalid, result.Status);
        Assert.False(result.Success);
        Assert.Null(result.Exposure);
        Assert.Equal("Corpo da requisição é obrigatório.", result.ErrorMessage);

        var exposures = service.GetExposures();

        Assert.Equal(0m, exposures["PETR4"]);
        Assert.Equal(0m, exposures["VALE3"]);
        Assert.Equal(0m, exposures["VIIA4"]);
    }

    [Fact]
    public void Ordem_com_lado_invalido_deve_ser_rejeitada()
    {
        var service = CreateService();

        service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 100,
            Preco = 10.00m
        });

        var result = service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "X",
            Quantidade = 1,
            Preco = 10.00m
        });

        var probe = service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 1,
            Preco = 1.00m
        });

        Assert.Equal(OrderProcessingStatus.Invalid, result.Status);
        Assert.False(result.Success);
        Assert.Equal(1000.00m, result.Exposure);
        Assert.Equal("Lado inválido. Valores permitidos: C (compra) e V (venda).", result.ErrorMessage);
        Assert.Equal(OrderProcessingStatus.Accepted, probe.Status);
        Assert.Equal(1001.00m, probe.Exposure);
    }

    [Fact]
    public void Requisicoes_simultaneas_nao_devem_ultrapassar_o_limite()
    {
        var service = CreateService();

        var initial = service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 9_000,
            Preco = 100.00m
        });

        Assert.Equal(OrderProcessingStatus.Accepted, initial.Status);
        Assert.Equal(900_000.00m, initial.Exposure);

        var results = new OrderProcessingResult[200];

        Parallel.For(0, 200, index =>
        {
            results[index] = service.ProcessOrder(new OrderRequest
            {
                Ativo = "PETR4",
                Lado = "C",
                Quantidade = 10,
                Preco = 100.00m
            });
        });

        var acceptedCount = results.Count(result => result.Status == OrderProcessingStatus.Accepted);
        var rejectedCount = results.Count(result => result.Status == OrderProcessingStatus.RejectedByLimit);
        var invalidCount = results.Count(result => result.Status == OrderProcessingStatus.Invalid);
        var maxAcceptedExposure = results
            .Where(result => result.Status == OrderProcessingStatus.Accepted)
            .Select(result => result.Exposure!.Value)
            .DefaultIfEmpty(0m)
            .Max();

        Assert.Equal(100, acceptedCount);
        Assert.Equal(100, rejectedCount);
        Assert.Equal(0, invalidCount);
        Assert.Equal(1_000_000.00m, maxAcceptedExposure);
        Assert.All(results.Where(result => result.Status == OrderProcessingStatus.RejectedByLimit),
            result => Assert.Equal(1_000_000.00m, result.Exposure));

        var probe = service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 1,
            Preco = 0.01m
        });

        Assert.Equal(OrderProcessingStatus.RejectedByLimit, probe.Status);
        Assert.Equal(1_000_000.00m, probe.Exposure);
    }

    [Fact]
    public void GetExposures_deve_retornar_zero_para_todos_os_ativos_no_estado_inicial()
    {
        var service = CreateService();

        var exposures = service.GetExposures();

        Assert.Equal(3, exposures.Count);
        Assert.Equal(0m, exposures["PETR4"]);
        Assert.Equal(0m, exposures["VALE3"]);
        Assert.Equal(0m, exposures["VIIA4"]);
    }

    [Fact]
    public void GetExposures_deve_retornar_exposicoes_atuais_por_ativo()
    {
        var service = CreateService();

        service.ProcessOrder(new OrderRequest { Ativo = "PETR4", Lado = "C", Quantidade = 100, Preco = 10.00m });
        service.ProcessOrder(new OrderRequest { Ativo = "VALE3", Lado = "C", Quantidade = 20, Preco = 5.00m });
        service.ProcessOrder(new OrderRequest { Ativo = "VIIA4", Lado = "V", Quantidade = 30, Preco = 2.00m });

        var exposures = service.GetExposures();

        Assert.Equal(1000.00m, exposures["PETR4"]);
        Assert.Equal(100.00m, exposures["VALE3"]);
        Assert.Equal(-60.00m, exposures["VIIA4"]);
    }

    [Fact]
    public void GetExposures_nao_deve_mudar_apos_ordem_rejeitada_ou_invalida()
    {
        var service = CreateService();

        service.ProcessOrder(new OrderRequest { Ativo = "PETR4", Lado = "C", Quantidade = 10_000, Preco = 100.00m });

        service.ProcessOrder(new OrderRequest { Ativo = "PETR4", Lado = "C", Quantidade = 1, Preco = 0.01m }); // rejeitada
        service.ProcessOrder(new OrderRequest { Ativo = "PETR4", Lado = "C", Quantidade = 100_000, Preco = 1.00m }); // inválida
        service.ProcessOrder(new OrderRequest { Ativo = "ABCD4", Lado = "C", Quantidade = 1, Preco = 1.00m }); // ativo inválido

        var exposures = service.GetExposures();

        Assert.Equal(1_000_000.00m, exposures["PETR4"]);
        Assert.Equal(0m, exposures["VALE3"]);
        Assert.Equal(0m, exposures["VIIA4"]);
    }

    [Fact]
    public async Task Duas_requisicoes_simultaneas_devem_ser_processadas_sequencialmente()
    {
        var service = CreateService();

        service.ProcessOrder(new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 9_990,
            Preco = 100.00m
        });

        using var start = new ManualResetEventSlim(false);
        using var ready = new CountdownEvent(2);

        var request = new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 10,
            Preco = 100.00m
        };

        Task<OrderProcessingResult> SendOrder()
        {
            return Task.Run(() =>
            {
                ready.Signal();
                start.Wait();

                return service.ProcessOrder(request);
            });
        }

        var task1 = SendOrder();
        var task2 = SendOrder();

        ready.Wait();

        start.Set();

        var results = await Task.WhenAll(task1, task2);

        Assert.Single(results.Where(
            r => r.Status == OrderProcessingStatus.Accepted));

        Assert.Single(results.Where(
            r => r.Status == OrderProcessingStatus.RejectedByLimit));

        Assert.All(results, result =>
            Assert.Equal(1_000_000.00m, result.Exposure));
    }

    private static OrderAccumulatorService CreateService()
    {
        return new OrderAccumulatorService(new OrderValidator());
    }
}
