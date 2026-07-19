//  MONITOR DE SERVICIOS - Dashboard Web

// Convierte bytes a una unidad legible (MB, GB...)
function formatearBytes(bytes) {
  if (bytes === 0) return "0 B";
  const unidades = ["B", "KB", "MB", "GB", "TB"];
  const i = Math.floor(Math.log(bytes) / Math.log(1024));
  return (bytes / Math.pow(1024, i)).toFixed(2) + " " + unidades[i];
}

// Devuelve la clase de color de Bootstrap segun el estado del servicio
function claseEstado(estado) {
  switch (estado) {
    case "Activo":      return "bg-success";
    case "Detenido":    return "bg-danger";
    case "Reiniciando": return "bg-warning text-dark";
    default:            return "bg-secondary";
  }
}

// Cambia el color de una barra de progreso segun el porcentaje
function colorBarra(porcentaje) {
  if (porcentaje < 60) return "bg-success";
  if (porcentaje < 85) return "bg-warning";
  return "bg-danger";
}

// ------------------------- 1. Estado general -------------------------
async function cargarEstado() {
  const r = await fetch("/api/estado");
  const d = await r.json();

  document.getElementById("nombreServidor").textContent = d.nombreServidor;
  document.getElementById("so").textContent = d.sistemaOperativo;
  document.getElementById("versionSO").textContent = d.versionSO;
  document.getElementById("arquitectura").textContent = d.arquitectura;
  document.getElementById("fecha").textContent = d.fecha;
  document.getElementById("hora").textContent = d.hora;

  const badge = document.getElementById("badgeEstado");
  badge.textContent = d.estado;
  badge.className = "badge badge-estado " + claseEstado(d.estado);
}

// ------------------------- 2. CPU -------------------------
async function cargarCpu() {
  const r = await fetch("/api/cpu");
  const d = await r.json();

  document.getElementById("cpuUso").textContent = d.usoCPU;
  document.getElementById("cpuNucleos").textContent = d.nucleos;
  document.getElementById("cpuFrecuencia").textContent = d.frecuenciaGHz;
  document.getElementById("cpuTemperatura").textContent = d.temperatura;

  const barra = document.getElementById("cpuBarra");
  barra.style.width = d.usoCPU + "%";
  barra.className = "progress-bar " + colorBarra(d.usoCPU);
}

// ------------------------- 3. Memoria -------------------------
async function cargarMemoria() {
  const r = await fetch("/api/memoria");
  const d = await r.json();

  document.getElementById("ramPorcentaje").textContent = d.porcentajeUso;
  document.getElementById("ramTotal").textContent = d.totalGB;
  document.getElementById("ramUsada").textContent = d.usadoGB;
  document.getElementById("ramDisponible").textContent = d.disponibleGB;

  const barra = document.getElementById("ramBarra");
  barra.style.width = d.porcentajeUso + "%";
  barra.className = "progress-bar " + colorBarra(d.porcentajeUso);
}

// ------------------------- 4. Disco -------------------------
async function cargarDisco() {
  const r = await fetch("/api/disco");
  const d = await r.json();

  document.getElementById("discoPorcentaje").textContent = d.porcentajeUso;
  document.getElementById("discoUnidad").textContent = d.unidad;
  document.getElementById("discoTotal").textContent = d.totalGB;
  document.getElementById("discoLibre").textContent = d.libreGB;
  document.getElementById("discoUsado").textContent = d.usadoGB;

  const barra = document.getElementById("discoBarra");
  barra.style.width = d.porcentajeUso + "%";
  barra.className = "progress-bar " + colorBarra(d.porcentajeUso);
}

// ------------------------- 5. Red -------------------------
async function cargarRed() {
  const r = await fetch("/api/red");
  const d = await r.json();

  document.getElementById("redIp").textContent = d.direccionIP;
  document.getElementById("redInterfaz").textContent = d.interfaz;
  document.getElementById("redEnviados").textContent = formatearBytes(d.bytesEnviados);
  document.getElementById("redRecibidos").textContent = formatearBytes(d.bytesRecibidos);

  const badge = document.getElementById("redEstado");
  badge.textContent = d.estadoConexion;
  badge.className = "badge ms-1 " + (d.estadoConexion === "Conectado" ? "bg-success" : "bg-danger");
}

// ------------------------- 6. Servicios -------------------------
async function cargarServicios() {
  const r = await fetch("/api/servicios");
  const lista = await r.json();

  const tbody = document.getElementById("tablaServicios");
  tbody.innerHTML = "";

  lista.forEach(s => {
    tbody.innerHTML += `
      <tr>
        <td>${s.idServicio}</td>
        <td><strong>${s.nombreServicio}</strong></td>
        <td><span class="badge ${claseEstado(s.estado)}">${s.estado}</span></td>
        <td>${s.puerto}</td>
        <td>${s.protocolo}</td>
      </tr>`;
  });
}

// ------------------------- Carga general -------------------------
async function cargarTodo() {
  try {
    await Promise.all([
      cargarEstado(), cargarCpu(), cargarMemoria(),
      cargarDisco(), cargarRed(), cargarServicios()
    ]);
    document.getElementById("ultimaActualizacion").textContent =
      new Date().toLocaleString("es-HN");
  } catch (error) {
    console.error("Error al consultar la API:", error);
    document.getElementById("badgeEstado").textContent = "API no disponible";
    document.getElementById("badgeEstado").className = "badge bg-danger badge-estado";
  }
}

// Carga inicial + actualizacion automatica cada 10 segundos
cargarTodo();
setInterval(cargarTodo, 10000);
