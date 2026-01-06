FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
# Consumer não precisa expor porta, mas vamos deixar para health check se necessário
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# Forçar timezone UTC
ENV TZ=UTC
RUN ln -snf /usr/share/zoneinfo/$TZ /etc/localtime && echo $TZ > /etc/timezone

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia todos os .csproj primeiro
COPY ["FCG-Libraries.Consumer/FCG-Libraries.Consumer.csproj", "FCG-Libraries.Consumer/"]
COPY ["FCG-Libraries.Application/FCG-Libraries.Application.csproj", "FCG-Libraries.Application/"]
COPY ["FCG-Libraries.Domain/FCG-Libraries.Domain.csproj", "FCG-Libraries.Domain/"]
COPY ["FCG-Libraries.Infrastructure/FCG-Libraries.Infrastructure.csproj", "FCG-Libraries.Infrastructure/"]

# Restaura o Consumer
RUN dotnet restore "FCG-Libraries.Consumer/FCG-Libraries.Consumer.csproj"

# Copia todo o resto
COPY . .
WORKDIR "/src/FCG-Libraries.Consumer"
RUN dotnet build "FCG-Libraries.Consumer.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FCG-Libraries.Consumer.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FCG-Libraries.Consumer.dll"]