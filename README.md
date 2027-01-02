# sample-fusioncache

[![Build & Test](https://github.com/gordon-hung/sample-fusioncache/actions/workflows/build.yml/badge.svg)](https://github.com/gordon-hung/sample-fusioncache/actions/workflows/build.yml) [![Ask DeepWiki](https://img.shields.io/badge/Ask-DeepWiki-blue)](https://deepwiki.com/gordon-hung/sample-fusioncache) [![codecov](https://codecov.io/github/gordon-hung/sample-fusioncache/graph/badge.svg?token=D12HRpI8Yu)](https://codecov.io/github/gordon-hung/sample-fusioncache) [![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=gordon-hung_sample-fusioncache&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gordon-hung_sample-fusioncache) [![OSV-Scanner](https://github.com/gordon-hung/sample-fusioncache/actions/workflows/osv-scanner.yml/badge.svg)](https://github.com/gordon-hung/sample-fusioncache/actions/workflows/osv-scanner.yml)

**English** | [繁體中文](README.zh-TW.md)

SampleFusionCache is a sample project that shows how to integrate [FusionCache](https://github.com/ZiggyCreatures/FusionCache) in **.NET 11** to speed up data access and make the system more resilient.

The sample is an announcement API (create, query, publish, archive, delete) backed by MongoDB. Reads go through FusionCache with a Redis distributed cache and Redis backplane, so multiple instances stay consistent.

## Features

* Simpler cache operations
* Fail-safe mechanism
* Configurable expiration (absolute / sliding)
* Distributed L2 cache and backplane on Redis

## Tech stack

- .NET 11 / ASP.NET Core Web API, OpenAPI + Scalar
- FusionCache (`ZiggyCreatures.FusionCache`) + Redis backplane + System.Text.Json serializer
- MongoDB (`MongoDB.Driver`), MediatR 12, MassTransit 8 (RabbitMQ)
- OpenTelemetry, Serilog (Seq), Sentry, health checks for MongoDB and Redis
- xUnit + NSubstitute

## Project structure

| Project | Responsibility |
|---|---|
| `SampleFusionCache.Domain` | Announcement aggregate and repository interfaces |
| `SampleFusionCache.Application` | MediatR commands and queries |
| `SampleFusionCache.Infrastructure` | MongoDB repository, FusionCache and Redis setup, messaging |
| `SampleFusionCache.SharedKernel` | Shared building blocks |
| `SampleFusionCache.WebApi` | `AnnouncementsController`, `Program.cs`, `Dockerfile` |
| `tests/*` | Application and Web API tests. No MongoDB, Redis or RabbitMQ server is needed. |

## Example

```csharp
var cache = new FusionCache(new FusionCacheOptions());

// Set a value
await cache.SetAsync("user:1", new User { Id = 1, Name = "Gordon" }, TimeSpan.FromMinutes(5));

// Load from the data source automatically when the key is missing
var user = await cache.GetOrSetAsync(
    "user:1",
    async _ => await userService.GetUserAsync(1),
    TimeSpan.FromMinutes(5)
);
```

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download), MongoDB, Redis and RabbitMQ (for example from [ghlearning-easydocker](https://github.com/gordon-hung/ghlearning-easydocker)). Connection strings are in `appsettings.json`.

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/SampleFusionCache.WebApi
```

Endpoints live under `/api/Announcements`.

## When to use it

* Speeding up API responses
* Caching frequently queried data
* Fault tolerance in high-traffic systems

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
