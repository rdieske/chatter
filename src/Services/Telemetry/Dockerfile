FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/Shared/Chatter.Shared.csproj", "src/Shared/"]
COPY ["src/Services/Telemetry/Chatter.Service.Telemetry.csproj", "src/Services/Telemetry/"]
RUN dotnet restore "src/Services/Telemetry/Chatter.Service.Telemetry.csproj"
COPY . .
WORKDIR "/src/src/Services/Telemetry"
RUN dotnet build "Chatter.Service.Telemetry.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Chatter.Service.Telemetry.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Chatter.Service.Telemetry.dll"]
