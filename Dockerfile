FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["UnitConversion.sln", "./"]
COPY ["src/UnitConversion.API/UnitConversion.API.csproj", "src/UnitConversion.API/"]
COPY ["src/UnitConversion.Application/UnitConversion.Application.csproj", "src/UnitConversion.Application/"]
COPY ["src/UnitConversion.Domain/UnitConversion.Domain.csproj", "src/UnitConversion.Domain/"]
COPY ["src/UnitConversion.Infrastructure/UnitConversion.Infrastructure.csproj", "src/UnitConversion.Infrastructure/"]
COPY ["tests/UnitConversion.Tests/UnitConversion.Tests.csproj", "tests/UnitConversion.Tests/"]
RUN dotnet restore "UnitConversion.sln"
COPY . .
RUN dotnet publish "src/UnitConversion.API/UnitConversion.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "UnitConversion.API.dll"]
