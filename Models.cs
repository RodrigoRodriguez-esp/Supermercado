using System.Text.Json;
using System.Text.Json.Serialization;
using Google.Cloud.Firestore;

// Todos los modelos implementan IEntidad para poder usar un solo repositorio genérico.
public interface IEntidad
{
    string Id { get; set; }
    DateTime CreadoUtc { get; set; }
}

// Acepta tanto "3" como 3 al recibir ids desde el frontend (evita errores 400 por ids numéricos).
public sealed class TextoFlexible : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader r, Type t, JsonSerializerOptions o) =>
        r.TokenType == JsonTokenType.Number
            ? r.GetDouble().ToString(System.Globalization.CultureInfo.InvariantCulture)
            : r.GetString();

    public override void Write(Utf8JsonWriter w, string v, JsonSerializerOptions o) =>
        w.WriteStringValue(v);
}

[FirestoreData]
public sealed class Producto : IEntidad
{
    [FirestoreDocumentId] public string Id { get; set; } = "";
    [FirestoreProperty] public string Codigo { get; set; } = "";
    [FirestoreProperty] public string Nombre { get; set; } = "";
    [FirestoreProperty] public string Categoria { get; set; } = "";
    [FirestoreProperty] public double Precio { get; set; }
    [FirestoreProperty] public int Stock { get; set; }
    [FirestoreProperty] public string Marca { get; set; } = "";
    [FirestoreProperty] public int Descuento { get; set; }
    [FirestoreProperty] public string Imagen { get; set; } = "";
    [FirestoreProperty] public string Descripcion { get; set; } = "";
    [FirestoreProperty] public DateTime CreadoUtc { get; set; }
}

[FirestoreData]
public sealed class Categoria : IEntidad
{
    [FirestoreDocumentId] public string Id { get; set; } = "";
    [FirestoreProperty] public string Nombre { get; set; } = "";
    [FirestoreProperty] public string Descripcion { get; set; } = "";
    [FirestoreProperty] public DateTime CreadoUtc { get; set; }
}

[FirestoreData]
public sealed class Cliente : IEntidad
{
    [FirestoreDocumentId] public string Id { get; set; } = "";
    [FirestoreProperty] public string Nombre { get; set; } = "";
    [FirestoreProperty] public string Dni { get; set; } = "";
    [FirestoreProperty] public string Email { get; set; } = "";
    [FirestoreProperty] public string Telefono { get; set; } = "";
    [FirestoreProperty] public DateTime CreadoUtc { get; set; }
}

[FirestoreData]
public sealed class DetallePedido
{
    [FirestoreProperty, JsonConverter(typeof(TextoFlexible))]
    public string ProductoId { get; set; } = "";
    [FirestoreProperty] public string NombreProducto { get; set; } = "";
    [FirestoreProperty] public int Cantidad { get; set; }
    [FirestoreProperty] public double PrecioUnitario { get; set; }
}

[FirestoreData]
public sealed class Pedido : IEntidad
{
    [FirestoreDocumentId] public string Id { get; set; } = "";
    [FirestoreProperty] public int Numero { get; set; }
    [FirestoreProperty, JsonConverter(typeof(TextoFlexible))]
    public string ClienteId { get; set; } = "";
    [FirestoreProperty] public DateTime Fecha { get; set; }
    [FirestoreProperty] public double Total { get; set; }
    [FirestoreProperty] public List<DetallePedido> Detalles { get; set; } = new();
    [FirestoreProperty] public DateTime CreadoUtc { get; set; }
}

[FirestoreData]
public sealed class Promocion : IEntidad
{
    [FirestoreDocumentId] public string Id { get; set; } = "";
    [FirestoreProperty] public string Titulo { get; set; } = "";
    [FirestoreProperty] public string Descripcion { get; set; } = "";
    [FirestoreProperty] public int DescuentoPorcentaje { get; set; }
    [FirestoreProperty] public DateTime FechaInicio { get; set; }
    [FirestoreProperty] public DateTime FechaFin { get; set; }
    [FirestoreProperty] public DateTime CreadoUtc { get; set; }
}