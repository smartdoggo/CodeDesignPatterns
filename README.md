# CodeDesignPatterns

Aplicación de consola desarrollada en C# que simula la gestión de operaciones aeroportuarias mediante la aplicación de seis patrones de diseño de software.

Permite administrar aeronaves civiles y militares, gestionar rutas, recibir alertas de control aéreo y generar reportes operativos.

## Tecnologías

- C#
- .NET 8
- Visual Studio

## Patrones de diseño implementados

| Patrón | Aplicación |
|---|---|
| **Abstract Factory** | Creación de familias de aeronaves civiles y militares. |
| **Bridge** | Separación entre los tipos de reportes y sus formatos de presentación. |
| **Composite** | Construcción de rutas simples y compuestas, con cálculo de costos. |
| **Observer** | Notificación de alertas desde la torre de control a las aeronaves suscritas. |
| **Proxy** | Control de acceso a la simulación mediante credenciales. |
| **Visitor** | Cálculo de costos operativos y consulta de cantidad de vuelos por aeronave. |

## Funcionalidades

- Acceso a la simulación mediante credenciales.
- Creación y administración de aeronaves civiles y militares.
- Consulta de información y actividad de las aeronaves.
- Suscripción y cancelación de suscripciones a alertas de control aéreo.
- Creación de rutas simples y compuestas.
- Generación de reportes de costos y cantidad de vuelos en PDF o texto plano.

## Ejecución

### Requisitos

- .NET 8 SDK
- Visual Studio o terminal compatible con .NET CLI

### Ejecutar el proyecto

```bash
git clone https://github.com/smartdoggo/CodeDesignPatterns
cd SimulavionFinalPatrones
dotnet run
```

## Objetivo

Demostrar la aplicación práctica de patrones de diseño creacionales, estructurales y de comportamiento, promoviendo la modularidad, reutilización y separación de responsabilidades en el desarrollo de software.
