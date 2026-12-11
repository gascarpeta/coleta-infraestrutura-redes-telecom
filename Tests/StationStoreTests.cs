using System.ComponentModel.DataAnnotations;

namespace InfraRede.Demo.Tests;

public sealed class StationStoreTests
{
    [Fact]
    public void CadastraEditaEExcluiEstacao()
    {
        var store = new StationStore();
        var draft = NovaEstacao();

        Assert.Null(store.Save(null, draft));
        var station = Assert.Single(store.List(), item => item.Code == draft.Code);
        Assert.Equal("00000999", station.Cep);
        Assert.Equal(-23.5m, station.Latitude);
        Assert.Equal(-51.25m, station.Longitude);

        var update = StationDraft.From(station);
        update.Altitude = "541.3";
        Assert.Null(store.Save(station.Id, update));
        Assert.Equal(541.3m, Assert.Single(store.List(), item => item.Id == station.Id).Altitude);

        Assert.True(store.Delete(station.Id));
        Assert.DoesNotContain(store.List(), item => item.Id == station.Id);
    }

    [Fact]
    public void RejeitaIdentificacaoDuplicadaMesmoComCaixaEEspacosDiferentes()
    {
        var store = new StationStore();
        var draft = NovaEstacao();
        draft.Code = " est-01 ";

        Assert.NotNull(store.Save(null, draft));
        Assert.Equal(4, store.List().Length);
    }

    [Theory]
    [InlineData("100", "-51,2", nameof(StationDraft.Latitude))]
    [InlineData("-23,5", "-181", nameof(StationDraft.Longitude))]
    public void RejeitaCoordenadasForaDaFaixa(string latitude, string longitude, string campo)
    {
        var draft = NovaEstacao();
        draft.Latitude = latitude;
        draft.Longitude = longitude;
        var results = new List<ValidationResult>();

        Assert.False(Validator.TryValidateObject(draft, new ValidationContext(draft), results, true));
        Assert.Contains(results, result => result.MemberNames.Contains(campo));
    }

    private static StationDraft NovaEstacao() => new()
    {
        Code = "EST-TESTE",
        Address = "Rua Fictícia, 10",
        City = "Cidade Teste / PR",
        Cep = "00000-999",
        Latitude = "-23,5",
        Longitude = "-51.25",
        Altitude = "540,2"
    };
}
