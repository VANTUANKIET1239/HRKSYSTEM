---
name: hrk-service-scaffold
description: Scaffold or wire a new HRK .NET service into the solution and requested local host, Docker, Compose, or gateway setup. Use for new services, not for ordinary features in an existing service.
---

# Scaffold an HRK service

Start with the [new service guide](../../../docs/new-service-guide.md), [Admin service example](../../../Services/HRKADMIN/README.md), and [Core module map](../../../docs/core-modules.md). Use the service name, capabilities, and deployment surfaces requested by the user; examples in the guide are not defaults to copy literally.

1. Choose the smallest project graph that fits the service: API host, Application, Infrastructure for actual I/O, and Domain when there are independent domain rules to model. Follow the solution's existing .NET target and service naming. Add the projects to the appropriate solution folder.
2. Wire composition through the host's dependency registration. Reuse shared API responses, health checks, and observability; register CQRS handlers only for the assemblies that contain them. Add database, messaging, cache, or internal HTTP modules only when used. Pick non-conflicting local addresses and reuse the host's auth and configuration conventions for any exposed endpoints.
3. For requested Docker wiring, check the build context and make every transitive project available before restore. Match the Compose service hostname, internal container port, and separate local port. If exposing the service through Ocelot, align local and Docker route definitions and expose only the intended methods. Use the [internal API guide](../../../docs/internal-api.md) if adding service-to-service callers.
4. Verify the specific host builds and resolves its registrations. For requested runtime wiring, check health endpoints and the actual local or container route when available; validate the Compose config when changed. Document any configuration or database setup the service actually requires and distinguish validation from a live smoke test.
