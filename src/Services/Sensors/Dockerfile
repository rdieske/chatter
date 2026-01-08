FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/Shared/Chatter.Shared.csproj", "src/Shared/"]
COPY ["src/Services/Sensors/Chatter.Service.Sensors.csproj", "src/Services/Sensors/"]
RUN dotnet restore "src/Services/Sensors/Chatter.Service.Sensors.csproj"
COPY . .
WORKDIR "/src/src/Services/Sensors"
RUN dotnet build "Chatter.Service.Sensors.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Chatter.Service.Sensors.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Chatter.Service.Sensors.dll"]
