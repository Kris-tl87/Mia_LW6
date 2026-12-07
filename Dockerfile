# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Спочатку копіюємо лише файл проєкту, щоб кешувати відновлення пакетів
COPY ["завдання2.csproj", "./"]
RUN dotnet restore "завдання2.csproj"

# Далі — весь код і публікація
COPY . .
RUN dotnet publish "завдання2.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "завдання2.dll"]
