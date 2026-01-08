FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/Shared/Chatter.Shared.csproj", "src/Shared/"]
COPY ["src/Services/AI/Chatter.Service.AI.csproj", "src/Services/AI/"]
RUN dotnet restore "src/Services/AI/Chatter.Service.AI.csproj"
COPY . .
WORKDIR "/src/src/Services/AI"
RUN dotnet build "Chatter.Service.AI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Chatter.Service.AI.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Chatter.Service.AI.dll"]
