FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/EventCatalog/EventCatalog.csproj", "Services/EventCatalog/"]
COPY ["src/SharedKernel/SharedKernel.csproj", "SharedKernel/"]
RUN dotnet restore "Services/EventCatalog/EventCatalog.csproj"
COPY src/ .
WORKDIR "/src/Services/EventCatalog"
RUN dotnet build "EventCatalog.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EventCatalog.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EventCatalog.dll"]
