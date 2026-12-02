using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;

var builder = WebApplication.CreateBuilder(args);

// ==================== FIREBASE ====================
// Cambia el valor por defecto por el ID de tu proyecto de Firebase (o usa la variable FIREBASE_PROJECT_ID).
var projectId = Environment.GetEnvironmentVariable("FIREBASE_PROJECT_ID") ?? "mi-supermercado-fcc84";

FirestoreDb CrearDb()
{
    // En Render: el JSON completo de la clave va en la variable FIREBASE_SERVICE_ACCOUNT_JSON.
    var json = Environment.GetEnvironmentVariable("FIREBASE_SERVICE_ACCOUNT_JSON");
    if (!string.IsNullOrWhiteSpace(json))
        return new FirestoreDbBuilder { ProjectId = projectId, Credential = GoogleCredential.FromJson(json) }.Build();

    // En local: la ruta del archivo JSON va en GOOGLE_APPLICATION_CREDENTIALS.
    var ruta = Environment.GetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS");
    if (!string.IsNullOrWhiteSpace(ruta))
        return new FirestoreDbBuilder { ProjectId = projectId, Credential = GoogleCredential.FromFile(ruta) }.Build();

    throw new InvalidOperationException(
        "Falta FIREBASE_SERVICE_ACCOUNT_JSON (Render) o GOOGLE_APPLICATION_CREDENTIALS (local).");
}

var db = CrearDb();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();
app.UseCors();

// ==================== REPOSITORIOS (colecciones de Firestore) ====================
var productos = new Repositorio<Producto>(db, "productos");
var categorias = new Repositorio<Categoria>(db, "categorias");
var clientes = new Repositorio<Cliente>(db, "clientes");
var pedidos = new Repositorio<Pedido>(db, "pedidos");
var promociones = new Repositorio<Promocion>(db, "promociones");

// ==================== DATOS INICIALES (solo si la colección está vacía) ====================
await SembrarAsync();

async Task SembrarAsync()
{
    var t0 = DateTime.UtcNow;

    if (!await productos.TieneDatosAsync())
    {
        var lista = new List<Producto>
        {
            P("1", "LAC001", "Leche entera 1L",   "Lácteos",   4.50,  40, "Gloria",       0,  "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRLDPnlDEQz5U98aFqk5Ys2hnRaT9Uj7X9fRm-qEL5c9mbM1jn9Y0z97hI&s=10", "Leche entera en envase de 1 litro."),
            P("2", "LAC002", "Yogurt fresa 1L",   "Lácteos",   6.80,  8,  "Laive",        10, "https://vegaperu.vtexassets.com/arquivos/ids/159174/7750151005548.jpg?v=637660223633330000", "Yogurt bebible sabor fresa."),
            P("3", "ABA001", "Arroz extra 1kg",   "Abarrotes", 4.20,  80, "Costeño",      0,  "https://plazavea.vteximg.com.br/arquivos/ids/27552446-512-512/433778.jpg", "Arroz extra de grano largo."),
            P("4", "ABA002", "Aceite vegetal 1L", "Abarrotes", 10.50, 35, "Primor",       5,  "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQwB_OrMatGEJ1bAnLAnkN6luP1IMCyg3otjjUgL3I6yPYs1xT_T5GWZaxk&s=10", "Aceite vegetal para cocina."),
            P("5", "FRU001", "Manzana (kg)",      "Frutas",    5.50,  50, "Fresco",       0,  "https://www.shutterstock.com/shutterstock/photos/2088601369/display_1500/stock-photo-a-lot-of-apples-in-a-cardboard-box-image-of-fruit-delivery-2088601369.jpg", "Manzana roja por kilo."),
            P("6", "BEB001", "Gaseosa 2L",        "Bebidas",   7.50,  6,  "Inca Kola",    0,  "https://www.popeyes.com.pe/media/catalog/product/2/1/2146464550.png?optimize=medium&bg-color=255,255,255&fit=bounds&height=700&width=700&canvas=700:700&format=jpeg", "Gaseosa de 2 litros."),
            P("7", "CAR001", "Pollo entero (kg)", "Carnes",    11.90, 20, "San Fernando", 0,  "https://wongfood.vtexassets.com/arquivos/ids/711762-800-auto?v=638539510164570000&width=800&height=auto&aspect=true", "Pollo fresco por kilo."),
            P("8", "LIM001", "Detergente 1kg",    "Limpieza",  12.90, 30, "Bolívar",      15, "https://promart.vteximg.com.br/arquivos/ids/8725249-1000-1000/130955.jpg?v=639214524475600000", "Detergente en polvo.")
        };
        for (var i = 0; i < lista.Count; i++)
            await productos.GuardarConIdAsync(lista[i], lista[i].Id, t0.AddSeconds(i));
    }

    if (!await categorias.TieneDatosAsync())
    {
        var lista = new List<Categoria>
        {
            new() { Id = "1", Nombre = "Lácteos",   Descripcion = "Productos derivados de la leche" },
            new() { Id = "2", Nombre = "Abarrotes", Descripcion = "Productos de despensa básicos" },
            new() { Id = "3", Nombre = "Frutas",    Descripcion = "Frutas frescas por kilo" },
            new() { Id = "4", Nombre = "Bebidas",   Descripcion = "Gaseosas, jugos y aguas" },
            new() { Id = "5", Nombre = "Carnes",    Descripcion = "Carnes frescas y embutidos" },
            new() { Id = "6", Nombre = "Limpieza",  Descripcion = "Artículos de limpieza del hogar" }
        };
        for (var i = 0; i < lista.Count; i++)
            await categorias.GuardarConIdAsync(lista[i], lista[i].Id, t0.AddSeconds(i));
    }

    if (!await clientes.TieneDatosAsync())
    {
        var lista = new List<Cliente>
        {
            new() { Id = "1", Nombre = "Juan Pérez",  Dni = "12345678", Email = "juan@email.com",  Telefono = "987654321" },
            new() { Id = "2", Nombre = "María López", Dni = "87654321", Email = "maria@email.com", Telefono = "912345678" }
        };
        for (var i = 0; i < lista.Count; i++)
            await clientes.GuardarConIdAsync(lista[i], lista[i].Id, t0.AddSeconds(i));
    }

    if (!await promociones.TieneDatosAsync())
    {
        // Las fechas se guardan a las 12:00 UTC para que no cambien de día por la zona horaria.
        var lista = new List<Promocion>
        {
            new() { Id = "1", Titulo = "Semana del Pollo", Descripcion = "10% de descuento en pollo entero", DescuentoPorcentaje = 10, FechaInicio = Utc(2026, 10, 1), FechaFin = Utc(2026, 10, 10) },
            new() { Id = "2", Titulo = "Lácteos Frescos",  Descripcion = "15% en yogurt Laive",             DescuentoPorcentaje = 15, FechaInicio = Utc(2026, 10, 5), FechaFin = Utc(2026, 10, 15) }
        };
        for (var i = 0; i < lista.Count; i++)
            await promociones.GuardarConIdAsync(lista[i], lista[i].Id, t0.AddSeconds(i));
    }
}

static Producto P(string id, string codigo, string nombre, string categoria, double precio, int stock,
                  string marca, int descuento, string imagen, string descripcion) => new()
{
    Id = id, Codigo = codigo, Nombre = nombre, Categoria = categoria, Precio = precio, Stock = stock,
    Marca = marca, Descuento = descuento, Imagen = imagen, Descripcion = descripcion
};

static DateTime Utc(int anio, int mes, int dia) =>
    DateTime.SpecifyKind(new DateTime(anio, mes, dia, 12, 0, 0), DateTimeKind.Utc);

// Número correlativo de pedido (1, 2, 3...) usando una transacción.
async Task<int> SiguienteNumeroAsync(string nombre) =>
    await db.RunTransactionAsync(async t =>
    {
        var doc = db.Collection("contadores").Document(nombre);
        var snap = await t.GetSnapshotAsync(doc);
        var n = (snap.Exists ? snap.GetValue<int>("valor") : 0) + 1;
        t.Set(doc, new Dictionary<string, object> { ["valor"] = n });
        return n;
    });

static string? ValidarProducto(Producto p)
{
    if (string.IsNullOrWhiteSpace(p.Nombre)) return "El nombre es obligatorio.";
    if (p.Precio < 0 || p.Stock < 0) return "Precio y stock no pueden ser negativos.";
    return null;
}

// ==================== GENERAL ====================
app.MapGet("/", () => "API Supermercado funcionando");
app.MapGet("/health", () => Results.Ok(new { status = "ok", firebaseProject = projectId }));

// ==================== PRODUCTOS ====================
app.MapGet("/api/supermercado", async (CancellationToken ct) =>
    Results.Ok(await productos.ListarAsync(ct)));

app.MapGet("/api/supermercado/{id}", async (string id, CancellationToken ct) =>
{
    var producto = await productos.ObtenerAsync(id, ct);
    return producto is null
        ? Results.NotFound(new { message = "Producto no encontrado." })
        : Results.Ok(producto);
});

app.MapPost("/api/supermercado", async (Producto datos, CancellationToken ct) =>
{
    var error = ValidarProducto(datos);
    if (error is not null) return Results.BadRequest(new { message = error });

    var nuevo = await productos.CrearAsync(datos, ct);
    return Results.Created($"/api/supermercado/{nuevo.Id}", nuevo);
});

app.MapPut("/api/supermercado/{id}", async (string id, Producto datos, CancellationToken ct) =>
{
    var error = ValidarProducto(datos);
    if (error is not null) return Results.BadRequest(new { message = error });

    var actualizado = await productos.ActualizarAsync(id, datos, ct);
    return actualizado is null
        ? Results.NotFound(new { message = "Producto no encontrado." })
        : Results.Ok(actualizado);
});

app.MapDelete("/api/supermercado/{id}", async (string id, CancellationToken ct) =>
{
    var eliminado = await productos.EliminarAsync(id, ct);
    return eliminado
        ? Results.NoContent()
        : Results.NotFound(new { message = "Producto no encontrado." });
});

// ==================== CATEGORÍAS ====================
app.MapGet("/api/categorias", async (CancellationToken ct) =>
    Results.Ok(await categorias.ListarAsync(ct)));

app.MapGet("/api/categorias/{id}", async (string id, CancellationToken ct) =>
{
    var cat = await categorias.ObtenerAsync(id, ct);
    return cat is null ? Results.NotFound(new { message = "Categoría no encontrada" }) : Results.Ok(cat);
});

// ==================== CLIENTES ====================
app.MapGet("/api/clientes", async (CancellationToken ct) =>
    Results.Ok(await clientes.ListarAsync(ct)));

app.MapGet("/api/clientes/{id}", async (string id, CancellationToken ct) =>
{
    var cli = await clientes.ObtenerAsync(id, ct);
    return cli is null ? Results.NotFound(new { message = "Cliente no encontrado" }) : Results.Ok(cli);
});

app.MapPost("/api/clientes", async (Cliente datos, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(datos.Nombre))
        return Results.BadRequest(new { message = "El nombre es obligatorio." });

    var nuevo = await clientes.CrearAsync(datos, ct);
    return Results.Created($"/api/clientes/{nuevo.Id}", nuevo);
});

// ==================== PEDIDOS ====================
app.MapGet("/api/pedidos", async (CancellationToken ct) =>
    Results.Ok(await pedidos.ListarAsync(ct)));

app.MapGet("/api/pedidos/{id}", async (string id, CancellationToken ct) =>
{
    var ped = await pedidos.ObtenerAsync(id, ct);
    return ped is null ? Results.NotFound(new { message = "Pedido no encontrado" }) : Results.Ok(ped);
});

app.MapPost("/api/pedidos", async (Pedido datos, CancellationToken ct) =>
{
    if (datos.Detalles.Count == 0)
        return Results.BadRequest(new { message = "El pedido no tiene productos." });

    datos.Fecha = DateTime.UtcNow;
    datos.Numero = await SiguienteNumeroAsync("pedidos");

    var nuevo = await pedidos.CrearAsync(datos, ct);
    return Results.Created($"/api/pedidos/{nuevo.Id}", nuevo);
});

// ==================== PROMOCIONES ====================
app.MapGet("/api/promociones", async (CancellationToken ct) =>
    Results.Ok(await promociones.ListarAsync(ct)));

app.MapGet("/api/promociones/{id}", async (string id, CancellationToken ct) =>
{
    var promo = await promociones.ObtenerAsync(id, ct);
    return promo is null ? Results.NotFound(new { message = "Promoción no encontrada" }) : Results.Ok(promo);
});

// ==================== CONFIGURACIÓN DE PUERTO ====================
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Run($"http://0.0.0.0:{port}");
