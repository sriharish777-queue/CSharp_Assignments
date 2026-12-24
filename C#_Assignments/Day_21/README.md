# Set 1 – Retail Application Deployment on Cloud

## Business scenario
Host a C# order-management application and SQL Server 2025 database with a peak target of 5,000 concurrent users during sales events. Azure is the primary platform. The supplied application is a sample read-only order API because the existing application was not provided.

## Task 1 – Deployment architecture (Azure)
![Azure deployment architecture](architecture.svg)


```mermaid
flowchart TD
    U[Customers - peak 5000 concurrent users] --> G[Azure Application Gateway v2 + WAF]
    subgraph V[Azure virtual network]
      G --> A[Azure Container Apps - stateless replicas]
      A --> L[Internal SQL listener]
      L --> P[SQL Server 2025 on Azure VM - primary]
      L -. failover .-> S[SQL Server 2025 on Azure VM - secondary]
      P -->|Availability group replication| S
      P --> D[Managed disks]
      S --> E[Managed disks]
    end
    A --> B[Azure Blob Storage]
    P --> B
    K[Azure Key Vault] --> A
    R[Azure Container Registry] --> A
    G --> M[Azure Monitor / Log Analytics]
    A --> M
    P --> M
    S --> M
```

Application Gateway terminates HTTPS and distributes traffic to the internal Container Apps ingress. Use a VNet-integrated environment and private database subnets. SQL Server 2025 runs on VMs to preserve the exact database engine version; use a supported availability-group configuration, quorum witness and private listener across availability zones where supported. Configure encrypted connections, backups and restore drills. Blob Storage holds exports and backups; managed disks hold database files. Key Vault stores secrets; use managed identities where supported. Monitor request latency, error rate, CPU, SQL waits, connections and replication health.

### Capacity planning
5,000 concurrent users is a target, not a measured capacity or requests-per-second figure. Start with a provisional 3 minimum and 20 maximum application replicas, then tune using realistic load tests, connection pooling, indexes and measured SQL capacity. Pre-scale before sales, test ramp-up and sustained load, and verify failover. Example acceptance targets: p95 latency under 500 ms and error rate below 1% for the agreed workload. VM sizes, storage IOPS and replica limits must be selected after benchmarking. No cloud resources have been provisioned.

## Tasks 2 and 3 – Cloud comparison and service models

| Component | Azure | AWS equivalent | Model | Justification |
|---|---|---|---|---|
| Load balancer / WAF | Application Gateway v2 + WAF | Application Load Balancer + AWS WAF | PaaS | Managed routing and web filtering |
| Application tier | Azure Container Apps | Amazon ECS on AWS Fargate | PaaS | Managed container execution and scaling |
| Database tier | SQL Server 2025 on Azure VMs | SQL Server 2025 on EC2 (supported installation) | IaaS | Control of exact SQL version, OS and HA configuration |
| Database disks | Azure Managed Disks | Amazon EBS | IaaS | Persistent block storage for VM database files |
| Object storage | Azure Blob Storage | Amazon S3 | PaaS | Managed object storage for exports and backups |
| Monitoring | Azure Monitor / Log Analytics | Amazon CloudWatch | PaaS | Managed metrics, logs and alerts |
| Secrets | Azure Key Vault | AWS Secrets Manager | PaaS | Central secret storage and rotation support |
| Container registry | Azure Container Registry | Amazon ECR | PaaS | Managed image storage |
| Network | Azure Virtual Network | Amazon VPC | IaaS | Private subnets and network isolation |

IaaS provides infrastructure while the team manages SQL Server and its operating system. PaaS manages the underlying platform while the team manages application configuration and data. SaaS is a ready-to-use application; no SaaS component is necessary here. Managed infrastructure services can be classified differently by different textbooks; this table uses PaaS for managed application-support services. AWS mapping is functional, not a claim of identical features or licensing. Confirm regional availability and SQL licensing before deployment.

## Task 4 – Multi-stage Dockerfile


```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY RetailCloud.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /out --no-restore /p:UseAppHost=false
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "RetailCloud.dll"]
```

The SDK stage restores and publishes the project; the smaller ASP.NET runtime stage runs the compiled application. `USER $APP_UID` uses the non-root user supplied by the .NET Linux image. Port 8080 avoids privileged ports.

## Task 5 – Docker Compose and connectivity


```yaml
services:
  db:
    image: mcr.microsoft.com/mssql/server:2025-latest
    environment:
      ACCEPT_EULA: "Y"
      MSSQL_PID: Developer
      MSSQL_SA_PASSWORD: ${MSSQL_SA_PASSWORD:?Set password in .env}
    volumes:
      - sql-data:/var/opt/mssql
    healthcheck:
      test: ["CMD-SHELL", "/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P \"$$MSSQL_SA_PASSWORD\" -C -Q 'SELECT 1' -b"]
      interval: 10s
      timeout: 5s
      retries: 30
      start_period: 30s
  db-init:
    image: mcr.microsoft.com/mssql/server:2025-latest
    depends_on:
      db:
        condition: service_healthy
    environment:
      MSSQL_SA_PASSWORD: ${MSSQL_SA_PASSWORD:?Set password in .env}
    volumes:
      - ./Data/init.sql:/init.sql:ro
    entrypoint: ["/bin/bash", "-c", "/opt/mssql-tools18/bin/sqlcmd -S db -U sa -P \"$$MSSQL_SA_PASSWORD\" -C -b -i /init.sql"]
  app:
    build: .
    depends_on:
      db-init:
        condition: service_completed_successfully
    environment:
      ConnectionStrings__RetailDb: "Server=db,1433;Database=RetailDb;User ID=sa;Password=${MSSQL_SA_PASSWORD};Encrypt=True;TrustServerCertificate=True;Connect Timeout=5"
    ports:
      - "127.0.0.1:8080:8080"
volumes:
  sql-data:
```

The database health check waits for SQL Server to accept queries. The initialization container creates the database and sample orders before the API starts. The API connects using the Compose service name `db`, not localhost. The SQL port is not published to the host. Developer edition is for development/testing only. The local demo uses `sa` and trusts the local SQL certificate; production must use a least-privilege identity, validated TLS certificates and managed secrets. Do not reuse the example password in production.

### Run locally

Prerequisites: Docker Desktop or Docker Engine with Compose v2, supported x86-64 Linux container environment and sufficient memory (allocate at least 4 GB to Docker). In the project directory, copy `.env.example` to `.env` and choose a strong local password without semicolons or dollar signs for this example connection string.

```bash
cp .env.example .env
docker compose config --quiet
docker compose up --build -d
docker compose ps -a
docker compose logs db-init app
curl -i http://localhost:8080/health/ready
curl -i http://localhost:8080/orders
docker compose exec app id
```

On PowerShell use `Copy-Item .env.example .env` and `curl.exe` instead of `curl`.

### Expected results (not actual execution evidence)

- `db` is healthy, `db-init` exits with code 0 and `app` is running.
- `/health/ready` returns HTTP 200 and `{"database":"connected"}` after querying the Orders table.
- `/orders` returns HTTP 200 and `[ {"id":1,"product":"Rice","amount":120.00}, {"id":2,"product":"Milk","amount":90.00} ]` (numeric formatting may differ).
- `id` reports a nonzero UID for the application container.

### Collect genuine run evidence

```bash
{
  docker compose ps -a
  docker compose logs db-init app
  curl -i http://localhost:8080/health/ready
  curl -i http://localhost:8080/orders
  docker compose exec -T app id
} > run-evidence.txt 2>&1
```

Run this Git Bash/Linux command after the API starts. Capture screenshots of the same outputs. Review logs before sharing to ensure no secrets appear. Docker and .NET are unavailable in the authoring environment, so actual execution, image/package availability and connectivity have not been verified. Do not submit the expected output as actual evidence.

Stop the containers with `docker compose down`. The named volume retains data. Only use `docker compose down -v` if you intentionally want to delete the local database.

## Project structure

```text
RetailCloud.csproj
Program.cs
Models/Order.cs
Services/OrderService.cs
Data/OrderRepository.cs
Data/init.sql
Dockerfile
docker-compose.yml
.env.example
.gitignore
.dockerignore
README.md
architecture.svg
```

## Conclusion
The proposed architecture separates traffic routing, scalable application execution, SQL Server storage and monitoring. Docker Compose provides a repeatable local demonstration of database connectivity. Production capacity and availability must be validated with load and failover tests before launch.
