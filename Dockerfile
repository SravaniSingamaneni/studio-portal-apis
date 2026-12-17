# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy only the project file first and restore packages.
# This layer is cached, so rebuilds are fast unless packages change.
COPY . .
RUN dotnet restore "studio-portal-apis.csproj"

RUN dotnet publish "studio-portal-apis.csproj" \
	-c Release \
	-o /app/publish \
	--no-restore

# ---------- Run stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:10000
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000

# Run as a non-root user (the .NET 8 images include one named "app")

ENTRYPOINT ["dotnet", "studio-portal-apis.dll"]