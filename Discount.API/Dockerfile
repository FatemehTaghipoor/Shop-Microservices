FROM docker-mcr-mirror.kargadan.ir/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Discount.API.csproj", "."]

RUN dotnet restore "./Discount.API.csproj" --source https://package-mirror.liara.ir/repository/nuget/index.json

COPY . .
RUN dotnet publish "./Discount.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM docker-mcr-mirror.kargadan.ir/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "Discount.API.dll"]