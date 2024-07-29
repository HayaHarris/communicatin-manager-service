#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM eltvxartifactory01:8081/docker-local/mcr.microsoft.com/dotnet/aspnet:5.0-buster-slim AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

ENV CONFITOUR_URL http://128.108.80.99:2100
ENV CONFITOUR_ALERTS_PATHNAME "/api/runtime/RoboticC4IConfiguration/config-entries/<complete>"

ENV RABBIT_HOST "localhost"
ENV RABBIT_PORT "5672"
ENV RABBIT_USER "guest"
ENV RABBIT_PASS "guest"

FROM eltvxartifactory01:8081/docker-local/mcr.microsoft.com/dotnet/sdk:5.0-buster-slim AS build
WORKDIR /src
COPY ["CommunicationManageService/CommunicationManageService.API/CommunicationManageService.API.csproj", "CommunicationManageService/CommunicationManageService.API/"]
COPY ["CommunicationManageService/CommunicationManageService.Component/CommunicationManageService.Component.csproj", "CommunicationManageService/CommunicationManageService.Component/"]
RUN dotnet restore "CommunicationManageService/CommunicationManageService.API/CommunicationManageService.API.csproj"
COPY . .
WORKDIR "/src/CommunicationManageService/CommunicationManageService.API"
RUN dotnet build "CommunicationManageService.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CommunicationManageService.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CommunicationManageService.API.dll"]