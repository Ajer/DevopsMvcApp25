FROM mcr.microsoft.com/dotnet/aspnet:8.0-nanoserver-1809 AS base
WORKDIR /app
EXPOSE 5263

ENV ASPNETCORE_URLS=http://+:5263

FROM mcr.microsoft.com/dotnet/sdk:8.0-nanoserver-1809 AS build
ARG configuration=Release
WORKDIR /src
COPY ["devopsmvc25/devopsmvc25.csproj", "devopsmvc25/"]
RUN dotnet restore "devopsmvc25\devopsmvc25.csproj"
COPY . .
WORKDIR "/src/devopsmvc25"
RUN dotnet build "devopsmvc25.csproj" -c $configuration -o /app/build

FROM build AS publish
ARG configuration=Release
RUN dotnet publish "devopsmvc25.csproj" -c $configuration -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "devopsmvc25.dll"]
