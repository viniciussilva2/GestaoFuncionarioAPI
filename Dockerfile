FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["GestaoFuncionario/GestaoFuncionario.csproj", "GestaoFuncionario/"]
RUN dotnet restore "GestaoFuncionario/GestaoFuncionario.csproj"

COPY . .
WORKDIR /src/GestaoFuncionario
RUN dotnet publish "GestaoFuncionario.csproj" --configuration Release --output /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "GestaoFuncionario.dll"]
