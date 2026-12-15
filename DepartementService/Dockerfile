FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["DepartementService.csproj", "./"]
RUN dotnet restore "DepartementService.csproj"
COPY . .
WORKDIR "/src"
RUN dotnet build "DepartementService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "DepartementService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DepartementService.dll"]