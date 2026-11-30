FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ProductSearch.Core/ ProductSearch.Core/
COPY ProductSearchApi/ ProductSearchApi/
RUN dotnet publish ProductSearchApi -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "ProductSearchApi.dll"]