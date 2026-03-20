FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["FridgeGen.API/FridgeGen.API.csproj", "FridgeGen.API/"]
COPY ["FridgeGen.Application/FridgeGen.Application.csproj", "FridgeGen.Application/"]
COPY ["FridgeGen.Domain/FridgeGen.Domain.csproj", "FridgeGen.Domain/"]
COPY ["FridgeGen.Infrastructure/FridgeGen.Infrastructure.csproj", "FridgeGen.Infrastructure/"]
RUN dotnet restore "FridgeGen.API/FridgeGen.API.csproj"
COPY . .
WORKDIR /src
RUN dotnet build "FridgeGen.API/FridgeGen.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FridgeGen.API/FridgeGen.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=publish /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "FridgeGen.API.dll"]
