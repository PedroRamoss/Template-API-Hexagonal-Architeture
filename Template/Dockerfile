FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copia tudo e restaura
COPY ./src ./src
WORKDIR /src/Adapters/Driving/Template.Api
RUN dotnet restore
RUN dotnet publish -c Release -o /out

# Runtime para execução
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "Template.Api.dll"]
