# 🐾 Veterinaria — Sistema de Gestión Clínica
**C# · EF Core · MySQL (Pomelo) · LINQ**

---

## 📁 Estructura del proyecto

```
Veterinaria/
├── Models/
│   ├── Propietario.cs
│   ├── Mascota.cs
│   ├── Veterinario.cs
│   ├── Cita.cs                  ← incluye enum EstadoCita
│   ├── Tratamiento.cs
│   ├── Medicamento.cs
│   └── TratamientoMedicamento.cs  ← tabla pivote (muchos a muchos)
│
├── Data/
│   └── VetDbContext.cs           ← contexto EF Core + config relaciones
│
├── Services/
│   ├── PropietarioService.cs     ← CRUD + validación duplicados
│   ├── MascotaService.cs         ← CRUD
│   ├── VeterinarioService.cs     ← CRUD + verificación horario
│   ├── CitaService.cs            ← CRUD + todas las reglas de negocio
│   ├── TratamientoService.cs     ← registro de diagnóstico + medicamentos
│   ├── HistorialService.cs       ← historial clínico por mascota
│   ├── ReporteService.cs         ← 4 reportes con LINQ
│   └── NotificacionService.cs    ← notificaciones simuladas (correo)
│
├── Exceptions/
│   └── VetException.cs           ← excepción propia para reglas de negocio
│
├── Program.cs                    ← DI + MySQL + demo de uso
└── appsettings.json
```

---

## ⚙️ Paquetes NuGet necesarios

```bash
dotnet add package Pomelo.EntityFrameworkCore.MySql
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.Extensions.DependencyInjection
```

---

## 🗄️ Configurar MySQL (DBeaver)

1. Abre `Program.cs`
2. Cambia el string de conexión:
```csharp
"Server=localhost;Database=veterinaria_db;User=root;Password=TuPassword;"
```

---

## 🚀 Crear tablas con migraciones

```bash
dotnet ef migrations add Inicial
dotnet ef database update
```

Esto crea automáticamente todas las tablas en MySQL.

---

## 📐 Reglas de negocio implementadas

| Módulo       | Regla                                                         |
|--------------|---------------------------------------------------------------|
| Propietario  | No duplicar por documento o email                             |
| Veterinario  | No duplicar por nombre + especialidad                         |
| Cita         | No fechas pasadas                                             |
| Cita         | HoraFin > HoraInicio                                         |
| Cita         | Sin solapamiento por veterinario                              |
| Cita         | Sin solapamiento por mascota                                  |
| Cita         | Veterinario debe estar en su horario de atención              |
| Cita         | Máximo 2 citas activas por mascota                            |
| Cita         | 3 inasistencias → bloqueo de 7 días (Dictionary en memoria)  |
| Tratamiento  | Solo en citas con estado `Atendida`                          |
| Medicamento  | Validar disponibilidad antes de asignar                       |

---

## 🔍 LINQ utilizados

| Servicio        | LINQ                                               |
|-----------------|----------------------------------------------------|
| CitaService     | `AnyAsync`, `CountAsync`, `Where`                  |
| HistorialService| `Where + Include + ThenInclude + OrderBy`          |
| ReporteService  | `GroupBy + Select + OrderByDescending + Take`      |
| PropietarioService | `AnyAsync` para validar duplicados              |
