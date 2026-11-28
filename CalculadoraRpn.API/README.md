# Calculadora RPN — Web API

* **Estudiante:** Cesia Maria Navarrete Gavarrete
* **N° de cuenta:** 20202100171

## Descripción API

API REST hecha en .NET 10 con C# para evaluar expresiones en notación polaca inversa (RPN), ir guardando el estado de la pila paso a paso y mantener un historial en SQLite usando Entity Framework Core. El proyecto está organizado en capas (controladores, servicios, operadores, entidades, DTOs, mappers y base de datos) para mantener cada parte separada.

## Endpoints

* `POST /api/calculadora/evaluar` — Evalúa una expresión RPN, guarda la operación y sus pasos en la base de datos y devuelve el resultado.
* `GET /api/calculadora/historial` — Lista las operaciones registradas.
* `GET /api/calculadora/historial/{id}` — Muestra el detalle de una operación junto con sus pasos en orden.
* `DELETE /api/calculadora/historial/{id}` — Borra una operación del historial.
* `GET /api/calculadora/operadores` — Devuelve los operadores disponibles.

## Cómo correrlo

Desde la carpeta `CalculadoraRpn.API`:

dotnet restore
dotnet ef database update
dotnet run