FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /application
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS compiler
ARG CONFIG=Release
WORKDIR /source
COPY ["ApiGateway.csproj", "./"]
RUN dotnet restore "ApiGateway.csproj"
COPY . .
WORKDIR "/source"
RUN dotnet build "ApiGateway.csproj" -c $CONFIG -o /output/build

FROM compiler AS publisher
ARG CONFIG=Release
RUN dotnet publish "ApiGateway.csproj" -c $CONFIG -o /output/publish /p:UseAppHost=false

FROM runtime AS deploy
WORKDIR /application
COPY --from=publisher /output/publish .
CMD ["dotnet", "ApiGateway.dll"]