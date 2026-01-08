FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/Shared/Chatter.Shared.csproj", "src/Shared/"]
COPY ["src/Services/Weather/Chatter.Service.Weather.csproj", "src/Services/Weather/"]
RUN dotnet restore "src/Services/Weather/Chatter.Service.Weather.csproj"
COPY . .
WORKDIR "/src/src/Services/Weather"
RUN dotnet build "Chatter.Service.Weather.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Chatter.Service.Weather.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Chatter.Service.Weather.dll"]
