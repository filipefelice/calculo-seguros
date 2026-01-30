FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/CalculoSeguros.WebApi/CalculoSeguros.WebApi.csproj", "CalculoSeguros.WebApi/"]
COPY ["src/CalculoSeguros.Application/CalculoSeguros.Application.csproj", "CalculoSeguros.Application/"]
COPY ["src/CalculoSeguros.Domain/CalculoSeguros.Domain.csproj", "CalculoSeguros.Domain/"]
COPY ["src/CalculoSeguros.Infrastructure/CalculoSeguros.Infrastructure.csproj", "CalculoSeguros.Infrastructure/"]
RUN dotnet restore "CalculoSeguros.WebApi/CalculoSeguros.WebApi.csproj"
COPY src/ .
WORKDIR "/src/CalculoSeguros.WebApi"
RUN dotnet build "CalculoSeguros.WebApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CalculoSeguros.WebApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CalculoSeguros.WebApi.dll"]
