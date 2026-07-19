//  MONITOR DE SERVICIOS - 

using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;

var builder = WebApplication.CreateBuilder(args);

// CORS permisivo: permite consumir la API desde cualquier origen
builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy("PermitirTodo", politica =>
        politica.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();
app.UseCors("PermitirTodo");

var random = new Random();

// Contadores acumulativos para simular el trafico de red
long bytesEnviados = random.NextInt64(100_000_000, 500_000_000);
long bytesRecibidos = random.NextInt64(500_000_000, 2_000_000_000);

// Catalogo de servicios monitoreados
var catalogoServicios = new List<(string Nombre, int Puerto, string Protocolo)>
{
    ("Apache", 80,   "HTTP"),
    ("MySQL",  3306, "TCP"),
    ("Docker", 2375, "TCP"),
    ("Nginx",  443,  "HTTPS"),
    ("SSH",    22,   "SSH")
};

// Genera un estado aleatorio 
string EstadoAleatorio() => random.Next(0, 10) switch
{
    < 7 => "Activo",
    < 9 => "Detenido",
    _   => "Reiniciando"
};

// Obtiene la IP real del contenedor dentro de la red Docker (eth0).
string ObtenerIpLocal()
{
    try
    {
        return Dns.GetHostAddresses(Dns.GetHostName())
                  .FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork)
                  ?.ToString() ?? "No disponible";
    }
    catch
    {
        return "No disponible";
    }
}

//  CONFIGURACIONES ALEATORIAS DE SISTEMAS OPERATIVOS

var sistemasOperativos = new[]
{
    // Windows
    (Nombre: "Windows", Version: "Windows 10 Pro 22H2", Arquitectura: "X64"),
    (Nombre: "Windows", Version: "Windows 11 Pro 23H2", Arquitectura: "X64"),
    (Nombre: "Windows", Version: "Windows Server 2019 Standard", Arquitectura: "X64"),
    (Nombre: "Windows", Version: "Windows Server 2022 Datacenter", Arquitectura: "X64"),
    (Nombre: "Windows", Version: "Windows Server 2025", Arquitectura: "Arm64"),
    // Linux
    (Nombre: "Linux", Version: "Ubuntu 22.04.4 LTS (Jammy Jellyfish)", Arquitectura: "X64"),
    (Nombre: "Linux", Version: "Ubuntu 24.04 LTS (Noble Numbat)", Arquitectura: "X64"),
    (Nombre: "Linux", Version: "Debian 12 (Bookworm)", Arquitectura: "X64"),
    (Nombre: "Linux", Version: "CentOS Stream 9", Arquitectura: "X64"),
    (Nombre: "Linux", Version: "Fedora 40", Arquitectura: "X64"),
    (Nombre: "Linux", Version: "AlmaLinux 9.4", Arquitectura: "X64"),
    (Nombre: "Linux", Version: "Rocky Linux 9.4", Arquitectura: "Arm64"),
    (Nombre: "Linux", Version: "Alpine Linux 3.19", Arquitectura: "X64"),
    (Nombre: "Linux", Version: "Red Hat Enterprise Linux 9.4", Arquitectura: "X64"),
    (Nombre: "Linux", Version: "openSUSE Leap 15.5", Arquitectura: "X64")
};

// Genera un servidor aleatorio con SO variado
object GenerarEstadoServidor()
{
    var so = sistemasOperativos[random.Next(sistemasOperativos.Length)];
    var zonaHoraria = TimeZoneInfo.FindSystemTimeZoneById("America/Tegucigalpa");
    var ahora = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zonaHoraria);

    return new
    {
        IdServidor = random.Next(1, 100),
        NombreServidor = $"SRV-{random.Next(100, 999)}-{so.Nombre.ToUpper().Substring(0, 3)}",
        SistemaOperativo = so.Nombre,
        VersionSO = so.Version,
        Arquitectura = so.Arquitectura,
        Estado = "Activo",
        Fecha = ahora.ToString("dd/MM/yyyy"),
        Hora = ahora.ToString("HH:mm:ss"),
        FechaConsulta = ahora
    };
}

// ----------------------------------------------------------------------------
//  Endpoint raiz: ficha descriptiva de la API y lista de endpoints
// ----------------------------------------------------------------------------
app.MapGet("/", () => Results.Ok(new
{
    api = "Monitor de Servicios - MC Infrastructure",
    version = "1.0",
    descripcion = "API REST que simula informacion del estado del sistema operativo",
    endpoints = new[]
    {
        "GET /api/estado     -> Informacion general del servidor",
        "GET /api/cpu        -> Uso, nucleos, frecuencia y temperatura del CPU",
        "GET /api/memoria    -> Memoria RAM total, usada, disponible y porcentaje",
        "GET /api/disco      -> Capacidad, espacio libre, usado y porcentaje",
        "GET /api/red        -> IP, interfaz y paquetes enviados/recibidos",
        "GET /api/servicios  -> Lista de servicios con su estado"
    }
}));

// ----------------------------------------------------------------------------
//  1. ESTADO GENERAL del servidor (VARIEDAD DE SO)
// ----------------------------------------------------------------------------
app.MapGet("/api/estado", () =>
{
    return Results.Ok(GenerarEstadoServidor());
});

// ----------------------------------------------------------------------------
//  2. CPU: porcentaje de uso, nucleos, frecuencia y temperatura
// ----------------------------------------------------------------------------
app.MapGet("/api/cpu", () =>
{
    double usoCpu = Math.Round(random.NextDouble() * 90 + 5, 1);   
    double frecuencia = Math.Round(random.NextDouble() * 2.4 + 2.4, 2);   
    double temperatura = Math.Round(random.NextDouble() * 40 + 35, 1);   

    return Results.Ok(new
    {
        IdCPU = 1,
        UsoCPU = usoCpu,
        Nucleos = Environment.ProcessorCount,             
        FrecuenciaGHz = frecuencia,
        Temperatura = temperatura
    });
});

// ----------------------------------------------------------------------------
//  3. MEMORIA RAM: total, usada, disponible y porcentaje de uso
// ----------------------------------------------------------------------------
app.MapGet("/api/memoria", () =>
{
    double totalGB = 16.0;
    double usadoGB = Math.Round(random.NextDouble() * 12 + 2, 2);       
    double disponibleGB = Math.Round(totalGB - usadoGB, 2);
    double porcentaje = Math.Round(usadoGB / totalGB * 100, 1);

    return Results.Ok(new
    {
        IdMemoria = 1,
        TotalGB = totalGB,
        UsadoGB = usadoGB,
        DisponibleGB = disponibleGB,
        PorcentajeUso = porcentaje
    });
});

// ----------------------------------------------------------------------------
//  4. DISCO: capacidad, espacio libre, usado y porcentaje utilizado
// ----------------------------------------------------------------------------
app.MapGet("/api/disco", () =>
{
    double totalGB = 512.0;
    double usadoGB = Math.Round(random.NextDouble() * 300 + 100, 2);     
    double libreGB = Math.Round(totalGB - usadoGB, 2);
    double porcentaje = Math.Round(usadoGB / totalGB * 100, 1);

    return Results.Ok(new
    {
        IdDisco = 1,
        Unidad = "/dev/sda1",
        TotalGB = totalGB,
        LibreGB = libreGB,
        UsadoGB = usadoGB,
        PorcentajeUso = porcentaje
    });
});

// ----------------------------------------------------------------------------
//  5. RED: IP, interfaz y paquetes enviados / recibidos
// ----------------------------------------------------------------------------
app.MapGet("/api/red", () =>
{
    // El trafico crece en cada consulta, simulando un servidor en actividad
    bytesEnviados += random.NextInt64(1_000, 500_000);
    bytesRecibidos += random.NextInt64(5_000, 1_000_000);

    return Results.Ok(new
    {
        IdRed = 1,
        Interfaz = "eth0",
        DireccionIP = ObtenerIpLocal(),                    
        BytesEnviados = bytesEnviados,
        BytesRecibidos = bytesRecibidos,
        EstadoConexion = "Conectado"
    });
});

// ----------------------------------------------------------------------------
//  6. SERVICIOS: lista de servicios del sistema con su estado
// ----------------------------------------------------------------------------
app.MapGet("/api/servicios", () =>
{
    var servicios = catalogoServicios.Select((s, indice) => new
    {
        IdServicio = indice + 1,
        NombreServicio = s.Nombre,
        Estado = EstadoAleatorio(),
        Puerto = s.Puerto,
        Protocolo = s.Protocolo
    });

    return Results.Ok(servicios);
});

app.Run();