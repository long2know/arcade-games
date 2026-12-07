# Use the official .NET SDK image as the base image
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /app

# Copy csproj and restore dependencies
COPY src/*.csproj ./
COPY src/Assets/*.csproj src/Assets/
COPY src/Audio/*.csproj src/Audio/
COPY src/GameCore/*.csproj src/GameCore/
COPY src/Graphics/*.csproj src/Graphics/
COPY src/Input/*.csproj src/Input/
COPY src/Physics/*.csproj src/Physics/
COPY src/Platform/*.csproj src/Platform/

RUN dotnet restore

# Copy everything else and build
COPY src/. ./
RUN dotnet publish -c Release -o out

# Use the official ASP.NET Core runtime image for the final image
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=build /app/out .

# Expose port 8080 (you can change this as needed)
EXPOSE 8080

# Run the application
ENTRYPOINT ["dotnet", "GamePortal.dll"]