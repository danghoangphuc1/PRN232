FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PRN232.LMS.API.csproj", "./"]
COPY ["../PRN232.LMS.Services/PRN232.LMS.Services.csproj", "../PRN232.LMS.Services/PRN232.LMS.Services.csproj"]
COPY ["../PRN232.LMS.Repositories/PRN232.LMS.Repositories.csproj", "../PRN232.LMS.Repositories/PRN232.LMS.Repositories.csproj"]
RUN dotnet restore "./PRN232.LMS.API.csproj"
COPY . .
WORKDIR /src
RUN dotnet publish "PRN232.LMS.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PRN232.LMS.API.dll"]