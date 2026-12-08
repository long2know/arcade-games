FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY arcade-game-clone.csproj ./
COPY src/GameClient.csproj src/
RUN dotnet restore arcade-game-clone.csproj -p:Configuration=Release

COPY Program.cs ./
COPY src/ src/
RUN dotnet publish arcade-game-clone.csproj -c Release --no-restore -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
LABEL org.opencontainers.image.source="https://github.com/long2know/arcade-games"
WORKDIR /app
COPY --from=build /out/ ./
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "GamePortal.dll"]
