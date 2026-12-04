FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["OrderAccumulator.API.csproj", "./"]
RUN dotnet restore "OrderAccumulator.API.csproj"

COPY . .
RUN dotnet publish "OrderAccumulator.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["sh", "-c", "dotnet OrderAccumulator.API.dll --urls http://0.0.0.0:${PORT:-8080}"]
