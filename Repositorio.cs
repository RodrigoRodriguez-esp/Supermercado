using Google.Cloud.Firestore;

// Un solo repositorio sirve para productos, categorías, clientes, pedidos y promociones.
public sealed class Repositorio<T>(FirestoreDb db, string coleccion) where T : class, IEntidad
{
    private CollectionReference Col => db.Collection(coleccion);

    public async Task<List<T>> ListarAsync(CancellationToken ct = default)
    {
        var snap = await Col.GetSnapshotAsync(ct);
        return snap.Documents
            .Select(d => d.ConvertTo<T>())
            .OrderBy(x => x.CreadoUtc)
            .ToList();
    }

    public async Task<T?> ObtenerAsync(string id, CancellationToken ct = default)
    {
        var snap = await Col.Document(id).GetSnapshotAsync(ct);
        return snap.Exists ? snap.ConvertTo<T>() : null;
    }

    public async Task<T> CrearAsync(T item, CancellationToken ct = default)
    {
        var doc = Col.Document();
        item.Id = doc.Id;
        item.CreadoUtc = DateTime.UtcNow;
        await doc.SetAsync(item, cancellationToken: ct);
        return item;
    }

    public async Task<T?> ActualizarAsync(string id, T item, CancellationToken ct = default)
    {
        var doc = Col.Document(id);
        var actual = await doc.GetSnapshotAsync(ct);
        if (!actual.Exists) return null;

        item.Id = id;
        item.CreadoUtc = actual.ConvertTo<T>().CreadoUtc; // conserva la fecha de creación
        await doc.SetAsync(item, cancellationToken: ct);
        return item;
    }

    public async Task<bool> EliminarAsync(string id, CancellationToken ct = default)
    {
        var doc = Col.Document(id);
        var snap = await doc.GetSnapshotAsync(ct);
        if (!snap.Exists) return false;

        await doc.DeleteAsync(cancellationToken: ct);
        return true;
    }

    // Se usa solo para cargar los datos iniciales con ids fijos ("1", "2", ...).
    public async Task GuardarConIdAsync(T item, string id, DateTime creadoUtc, CancellationToken ct = default)
    {
        item.Id = id;
        item.CreadoUtc = creadoUtc;
        await Col.Document(id).SetAsync(item, cancellationToken: ct);
    }

    public async Task<bool> TieneDatosAsync(CancellationToken ct = default)
    {
        var snap = await Col.Limit(1).GetSnapshotAsync(ct);
        return snap.Count > 0;
    }
}