using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace InfraRede.Demo;

public enum StationType { Própria, Terceira, Virtual, Nuvem }
public enum AccessMethod { Fibra, Rádio, Satélite, CaboCoaxial, CaboMetálico }

public sealed record Station(Guid Id, string Code, string Address, string City, string Cep,
    decimal Latitude, decimal Longitude, decimal Altitude, StationType Type, AccessMethod Access);

public sealed class StationDraft : IValidatableObject
{
    public static readonly CultureInfo DisplayCulture = CultureInfo.GetCultureInfo("pt-BR");

    [Required(ErrorMessage = "Informe a identificação.")]
    [StringLength(24, ErrorMessage = "Use até 24 caracteres na identificação.")]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "Informe o endereço.")]
    [StringLength(120, ErrorMessage = "Use até 120 caracteres no endereço.")]
    public string Address { get; set; } = "";

    [Required(ErrorMessage = "Informe o município e a UF.")]
    [StringLength(70, ErrorMessage = "Use até 70 caracteres no município e na UF.")]
    public string City { get; set; } = "";

    [Required(ErrorMessage = "Informe o CEP.")]
    [RegularExpression("[0-9]{5}-?[0-9]{3}", ErrorMessage = "Informe um CEP com 8 dígitos.")]
    public string Cep { get; set; } = "";

    public string Latitude { get; set; } = "";
    public string Longitude { get; set; } = "";
    public string Altitude { get; set; } = "";
    public StationType Type { get; set; } = StationType.Própria;
    public AccessMethod Access { get; set; } = AccessMethod.Fibra;

    public static StationDraft From(Station station) => new()
    {
        Code = station.Code,
        Address = station.Address,
        City = station.City,
        Cep = station.Cep,
        Latitude = station.Latitude.ToString(DisplayCulture),
        Longitude = station.Longitude.ToString(DisplayCulture),
        Altitude = station.Altitude.ToString(DisplayCulture),
        Type = station.Type,
        Access = station.Access
    };

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!TryDecimal(Latitude, out var latitude) || latitude is < -90 or > 90)
            yield return new ValidationResult("Informe uma latitude entre -90 e 90.", [nameof(Latitude)]);

        if (!TryDecimal(Longitude, out var longitude) || longitude is < -180 or > 180)
            yield return new ValidationResult("Informe uma longitude entre -180 e 180.", [nameof(Longitude)]);

        if (!TryDecimal(Altitude, out _))
            yield return new ValidationResult("Informe a altitude em metros.", [nameof(Altitude)]);
    }

    public static decimal ReadDecimal(string value) => decimal.Parse(value.Trim().Replace(',', '.'),
        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);

    private static bool TryDecimal(string value, out decimal number) => decimal.TryParse(value.Trim().Replace(',', '.'),
        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out number);
}

public sealed class StationStore
{
    private readonly Lock gate = new();
    private readonly Dictionary<Guid, Station> stations = new[]
    {
        Sample("EST-01", "Rua do Sinal, 100 · Centro", "Santa Rede / PR", "00000001", -23.1234m, -51.1234m, 540m, StationType.Própria, AccessMethod.Fibra),
        Sample("EST-02", "Av. da Conexão, 240 · Jardim Norte", "Vila Enlace / SP", "00000002", -22.2345m, -48.2345m, 612m, StationType.Terceira, AccessMethod.Rádio),
        Sample("EST-03", "Rua da Antena, 35 · Setor Leste", "Vale do Sinal / MG", "00000003", -19.3456m, -45.3456m, 815m, StationType.Virtual, AccessMethod.Fibra),
        Sample("EST-04", "Rua Horizonte, 62 · Centro", "Campo de Dados / SC", "00000004", -27.4567m, -51.4567m, 762m, StationType.Nuvem, AccessMethod.Satélite)
    }.ToDictionary(station => station.Id);

    public Station[] List()
    {
        lock (gate)
            return stations.Values.OrderBy(station => station.Code, StringComparer.OrdinalIgnoreCase).ToArray();
    }

    public string? Save(Guid? id, StationDraft draft)
    {
        var code = draft.Code.Trim();

        lock (gate)
        {
            if (id.HasValue && !stations.ContainsKey(id.Value))
                return "A estação já foi removida. Cancele a edição para atualizar a lista.";

            if (stations.Values.Any(station => station.Id != id && station.Code.Equals(code, StringComparison.OrdinalIgnoreCase)))
                return "Essa identificação já está em uso.";

            var key = id ?? Guid.NewGuid();
            stations[key] = new Station(key, code, draft.Address.Trim(), draft.City.Trim(), draft.Cep.Replace("-", ""),
                StationDraft.ReadDecimal(draft.Latitude), StationDraft.ReadDecimal(draft.Longitude),
                StationDraft.ReadDecimal(draft.Altitude), draft.Type, draft.Access);
            return null;
        }
    }

    public bool Delete(Guid id)
    {
        lock (gate)
            return stations.Remove(id);
    }

    private static Station Sample(string code, string address, string city, string cep,
        decimal latitude, decimal longitude, decimal altitude, StationType type, AccessMethod access) =>
        new(Guid.NewGuid(), code, address, city, cep, latitude, longitude, altitude, type, access);
}
