# EvoTech · Sistema de ventas e inventario

Aplicativo de escritorio que automatiza **la venta en mostrador y el control de inventario** de EvoTech, tienda de equipos y accesorios tecnológicos.

**Tecnología:** C# · .NET 8 · Windows Forms · SQLite (`Microsoft.Data.Sqlite`) · inyección de dependencias (`Microsoft.Extensions.DependencyInjection`) · principios SRP, OCP y DIP.

**Versión actual:** `v3.0-EF` (evaluación final) · 19 pantallas · 9 tablas.

## Pantallas nuevas de la evaluación final (EF)

Cada integrante agregó una pantalla conectada a la base de datos, en su propia rama y con su pull request hacia `dev`.

| Pantalla | Integrante | Rama | PR | Cómo se abre |
|---|---|---|---|---|
| Comprobante de venta | Mirella | `feature/comprobante-venta-mirella` | #10 | Historial de ventas → Ver comprobante |
| Kardex de producto | Rogelio | `rogelio-dev` | #9 | Productos → Ver movimientos |
| Pedido de reposición por proveedor | Mauro | `feature/mauro-pedido-reposicion` | #11 | Menú → Pedido de reposición |
| Bitácora de accesos | Fabricio | `feature/bitacora-accesos` | #13 | Menú → Bitácora de accesos (administrador) |
| Ficha del cliente | Castillo | `feature/ficha-cliente-castillo` | #12 | Clientes → doble clic en un cliente |
| Panel de indicadores | Alonso | `feature/alonso-panel-indicadores` | #14 | Menú → Panel de indicadores |

El líder integró las pantallas en el menú (PR #15) y pasó la versión final de `dev` a `main` (PR #16).

## Ramas

| Rama | Uso |
|---|---|
| `main` | Solo el aplicativo funcionando (cada entrega lleva un tag) |
| `dev` | Integración del líder: aquí entran los pull requests de cada integrante |
| `feature/...` y `rogelio-dev` | Una rama por integrante, creada desde `dev` |

Para ver todas las ramas y los commits de cada integrante desde una terminal:

```
git fetch --all --prune --tags
git branch -r
git --no-pager log --graph --remotes --date=short --format="%h %ad %an: %s%d" -40
git shortlog -sn --remotes --no-merges
```

## Estructura

```
EvoTech_Proyecto/
├── TiendaTech/                 Solución del aplicativo (abrir TiendaTech.sln)
│   ├── TiendaTech.Models/      Entidades (Cliente, Producto, Venta...)
│   ├── TiendaTech.Data/        Repositorios: BaseDatos/ (SQLite) y Memoria/
│   ├── TiendaTech.Business/    Servicios con las reglas del negocio
│   ├── TiendaTech.UI/          19 pantallas + Program.cs (composition root)
│   ├── BaseDatos/TiendaTech.sql  Script de las tablas principales
│   └── LEEME.txt               Detalle de pantallas y cambios de la versión 2
├── docs/                       Guía de Git y documentación del proyecto
└── .github/                    Plantilla de pull request
```

## Cómo ejecutar

1. Instalar **Visual Studio 2022** con la carga *Desarrollo de escritorio con .NET* (o el SDK de .NET 8 o superior).
2. Abrir `TiendaTech/TiendaTech.sln`. La primera vez se necesita internet para restaurar los paquetes NuGet.
3. Ejecutar con **F5** (el proyecto de inicio es `TiendaTech.UI`).
   - También desde una terminal: `dotnet run --project TiendaTech/TiendaTech.UI`
4. Los usuarios de demostración están definidos en los datos iniciales (`DbInicializador.cs`). Son credenciales **solo de prueba** y no deben usarse en un entorno real.

La base de datos `EvoTech.db` se crea sola junto al ejecutable (`TiendaTech.UI/bin/Debug/net8.0-windows/`). **No se versiona**: para volver a los datos de ejemplo, cierren el programa y borren ese archivo. Las claves se guardan con hash (PBKDF2), nunca en texto plano.

## Versiones

| Tag | Descripción |
|---|---|
| `v1.0-T2` | Versión presentada en la T2 (línea base) |
| `v2.0-T3` | Versión con las mejoras de la T3 |
| `v3.0-EF` | Evaluación final: 6 pantallas nuevas, una por integrante |

Para comparar las versiones: `git diff v2.0-T3 v3.0-EF --stat`

## Cómo contribuir

Ver [docs/GUIA_GIT.md](docs/GUIA_GIT.md): cada mejora se trabaja en su propia rama creada desde `dev` y entra mediante un pull request que revisa el líder.
