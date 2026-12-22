FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY Igromania.Web/Igromania.Web.csproj Igromania.Web/
RUN dotnet restore Igromania.Web/Igromania.Web.csproj

COPY . .
RUN dotnet publish Igromania.Web/Igromania.Web.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app

COPY --from=build /app/publish .
RUN mkdir -p /app/umbraco /app/wwwroot/media \
    && chown -R 1654:1654 /app

USER 1654
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true

EXPOSE 8080
ENTRYPOINT ["dotnet", "Igromania.Web.dll"]
