# Use the official .NET SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["Aurel.Web/Aurel.Web.csproj", "Aurel.Web/"]
RUN dotnet restore "Aurel.Web/Aurel.Web.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/Aurel.Web"
RUN dotnet publish "Aurel.Web.csproj" -c Release -o /app/publish

# Use the ASP.NET runtime image for the final stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Aurel.Web.dll"]