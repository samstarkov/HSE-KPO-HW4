FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /application
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS compiler
ARG CONFIG=Release
WORKDIR /source
COPY ["OrdersService.csproj", "./"]
RUN dotnet restore "OrdersService.csproj"
COPY . .
WORKDIR "/source"
RUN dotnet build "OrdersService.csproj" -c $CONFIG -o /output/build

FROM compiler AS publisher
ARG CONFIG=Release
RUN dotnet publish "OrdersService.csproj" -c $CONFIG -o /output/publish /p:UseAppHost=false

FROM runtime AS deploy
WORKDIR /application
COPY --from=publisher /output/publish .
CMD ["dotnet", "OrdersService.dll"]