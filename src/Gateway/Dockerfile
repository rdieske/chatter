FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/Shared/Chatter.Shared.csproj", "src/Shared/"]
COPY ["src/Gateway/Chatter.Gateway.csproj", "src/Gateway/"]
RUN dotnet restore "src/Gateway/Chatter.Gateway.csproj"
COPY . .
WORKDIR "/src/src/Gateway"
RUN dotnet build "Chatter.Gateway.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Chatter.Gateway.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Chatter.Gateway.dll"]
