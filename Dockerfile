# -----------------------Stage 1: Build the application -----------------------
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["src/HelloDevOps4.Api/HelloDevOps4.Api.csproj", "src/HelloDevOps4.Api/"]
RUN dotnet restore "src/HelloDevOps4.Api/HelloDevOps4.Api.csproj"

COPY src/ src/
RUN dotnet publish "src/HelloDevOps4.Api/HelloDevOps4.Api.csproj" -c Release -o /app/publish --no-restore

# -----------------------Stage 2: Build the runtime image -----------------------
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "HelloDevOps4.Api.dll"]