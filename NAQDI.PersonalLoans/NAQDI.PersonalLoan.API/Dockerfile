# -----------------------------
# 1. Build stage
# -----------------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy everything
COPY . .

# Restore (correct path)
RUN dotnet restore NAQDI.PersonalLoans/NAQDI.PersonalLoan.API/CREDIT.PersonalLoan.API.csproj

# Publish
RUN dotnet publish NAQDI.PersonalLoans/NAQDI.PersonalLoan.API/CREDIT.PersonalLoan.API.csproj \
 -c Release \
 -o /app/publish

# -----------------------------
# 2. Runtime stage
# -----------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "CREDIT.PersonalLoan.API.dll"]