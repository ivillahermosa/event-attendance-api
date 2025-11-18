# Project Architecture

## System Overview

This document provides an overview of the architecture for the project, detailing the structure, key components, and design principles. The architecture follows a modular monolith approach, incorporating clean architecture, domain-driven design (DDD), Command-Query Responsibility Segregation, Entity Framework Core (EF Core) with a code-first approach, and adherence to SOLID principles, KISS, YAGNI, and DRY.

## High-Level Architecture

- **Clean Architecture**
	- Domain, Application, Infrastructure, Api
- **Command-Query Responsibility Segragation**
	- Commands mutate state
	- Queries return data
	- Pipelines: Logging, Validation
- **Domain-driven approach**
	- Entities
	- Value Objects
	- Domain Events

## Technology Stack
- .Net 10
- MS SQL Server
- EF Core v.10  (https://learn.microsoft.com/en-us/ef/core)
- MediatR (https://github.com/LuckyPennySoftware/MediatR/wiki)
- FluentValidation (https://docs.fluentvalidation.net/en/latest)
- Mapster (https://github.com/MapsterMapper/Mapster)
- Serilog (https://serilog.net/)
- xUnit.net (https://github.com/xunit/xunit)

## Data Flow Overview
1. Controller receives request
2. Converts to Command/Query DTO
3. Sent to MediatR
4. Handler executes business logic
5. Domain events raised
6. Persistent with EF Core
7. Response returned

## Cross-Cutting Concerns
- Logging (Serilog)
- Exception handling (ProblemDetails)
- Validation (FluentValidation)
- Mapping (Mapster)
