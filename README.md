# Hotwheels Collector - Admin Web

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Supabase-336791?logo=postgresql)
![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?logo=docker)
![Render](https://img.shields.io/badge/Render-Deployed-46E3B7?logo=render)

## 🏎️ Descripción del Sistema

Este módulo constituye la **Administración MVC** de la plataforma "Hotwheels Collector". Su función principal es gestionar la **Base de Datos Maestra** de modelos, tirajes y precios de referencia, la cual sirve como el motor de datos principal para el **Motor de Similitud y Valoración Proyectada (MSVP)** y los análisis de plusvalía del mercado.

## 🚀 Logros Técnicos

Durante el desarrollo de esta fase, se implementaron soluciones robustas para garantizar la calidad y seguridad de los datos:

- **Validación de Seguridad en Back-End**: Implementación de una capa de validación estricta para el `IdTecnico` (formato `HW-XXXXX`). Se utilizan Expresiones Regulares (Regex) y verificaciones lógicas de unicidad directamente en los controladores antes de cualquier persistencia en base de datos.
- **Entradas de Datos Complejas**: Integración de formularios inteligentes con lógica de **Dropdowns en Cascada**. El sistema utiliza AJAX y endpoints JSON para filtrar modelos por categoría, asegurando la integridad referencial y mejorando la experiencia de usuario.
- **Arquitectura de Datos**: Uso de **Entity Framework Core** con migraciones automáticas hacia **Supabase** (PostgreSQL) aprovechando el Session Pooler para optimizar conexiones.
- **Contenerización y DevOps**: Configuración de un **Dockerfile multietapa** optimizado para .NET 8, permitiendo despliegues rápidos y seguros en entornos de nube.

## 🛠️ Stack Tecnológico

- **Framework**: ASP.NET Core 8 MVC
- **ORM**: Entity Framework Core
- **Base de Datos**: PostgreSQL (via Supabase)
- **Infraestructura**: Docker & Render

## 🔗 Enlace de Producción

El sistema se encuentra desplegado y operativo en la siguiente dirección:
[https://hotwheels-collector-admin.onrender.com](https://hotwheels-collector-admin.onrender.com)

---
*Desarrollado como parte del ecosistema Hotwheels Collector para coleccionistas de alto nivel.*
