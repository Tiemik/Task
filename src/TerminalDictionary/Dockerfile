FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["TerminalDictionary.csproj", "./"]
RUN dotnet restore "TerminalDictionary.csproj"
COPY . .
WORKDIR "/src/"
RUN dotnet build "TerminalDictionary.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TerminalDictionary.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TerminalDictionary.dll"]
