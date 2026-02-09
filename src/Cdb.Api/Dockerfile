FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Cdb.Api/Cdb.Api.csproj", "Cdb.Api/"]
COPY ["Cdb.Application/Cdb.Application.csproj", "Cdb.Application/"]
COPY ["Cdb.Domain/Cdb.Domain.csproj", "Cdb.Domain/"]
RUN dotnet restore "Cdb.Api/Cdb.Api.csproj"
COPY . .
RUN dotnet publish "Cdb.Api/Cdb.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Cdb.Api.dll"]
ENV ASPNETCORE_URLS=http://+:8080
