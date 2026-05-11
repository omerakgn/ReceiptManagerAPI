FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ReceiptManager.API/ReceiptManager.API.csproj           ReceiptManager.API/
COPY ReceiptManager.Business/ReceiptManager.Business.csproj ReceiptManager.Business/
COPY ReceiptManager.Domain/ReceiptManager.Domain.csproj     ReceiptManager.Domain/
COPY ReceiptManager.Repository/ReceiptManager.Repository.csproj ReceiptManager.Repository/

RUN dotnet restore ReceiptManager.API/ReceiptManager.API.csproj

COPY . .

RUN dotnet publish ReceiptManager.API/ReceiptManager.API.csproj -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5000
ENTRYPOINT ["dotnet", "ReceiptManager.API.dll"]