#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mirror.artifactory.elta.iai/docker/mcr.microsoft.com/dotnet/aspnet:6.0.26-bookworm-slim-amd64 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

ENV CONFITOUR_ALERTS_PATHNAME "/api/runtime/RoboticC4IConfiguration/config-entries/<complete>"

FROM mirror.artifactory.elta.iai/docker/dotnet/sdk:6.0.413-alpine3.18-amd64 AS build
WORKDIR /src
RUN wget --no-check-certificate https://files.devops.elta.iai/scripts/add_elta_cert.sh
RUN chmod +x add_elta_cert.sh
RUN ./add_elta_cert.sh
COPY ["CommunicationManageService/CommunicationManageService.API/CommunicationManageService.API.csproj", "CommunicationManageService/CommunicationManageService.API/"]
RUN wget http://v-robotic-02.elta.iai:18080/nuget.secret && tar -xf nuget.secret && base64 --d nuget.code > CommunicationManageService/CommunicationManageService.API/nuget.config
COPY ["CommunicationManageService/CommunicationManageService.Component/CommunicationManageService.Component.csproj", "CommunicationManageService/CommunicationManageService.Component/"]
RUN dotnet restore --configfile CommunicationManageService/CommunicationManageService.API/nuget.config "CommunicationManageService/CommunicationManageService.API/CommunicationManageService.API.csproj"
COPY . .
WORKDIR "/src/CommunicationManageService/CommunicationManageService.API"
RUN dotnet build --configfile ./nuget.config "CommunicationManageService.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish --configfile ./nuget.config "CommunicationManageService.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CommunicationManageService.API.dll"]