## Stage 1: Build
#FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
#WORKDIR /app

#COPY *.sln .
#COPY . .

#RUN dotnet restore
#RUN dotnet publish -c Release -o /out

## Stage 2: Runtime
#FROM mcr.microsoft.com/dotnet/aspnet:8.0
#WORKDIR /app

#COPY --from=build /out .

#EXPOSE 8080

#ENTRYPOINT ["dotnet", "CREDIT.YarpGateway.Api.dll"]

#===================================================

# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy everything
COPY . .

# Restore gateway project
RUN dotnet restore Gateway/CREDIT.YarpGateway.Api.csproj

# Publish ONLY gateway project
RUN dotnet publish Gateway/CREDIT.YarpGateway.Api.csproj -c Release -o /app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "CREDIT.YarpGateway.Api.dll"]