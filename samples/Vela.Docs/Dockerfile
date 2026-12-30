FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS build
WORKDIR /src
COPY Directory.Build.props ./
COPY src/Vela.Blazor/Vela.Blazor.csproj src/Vela.Blazor/
COPY samples/Vela.Docs/Vela.Docs.csproj samples/Vela.Docs/
COPY samples/Vela.Docs/Localization/Examples.targets samples/Vela.Docs/Localization/
RUN dotnet restore samples/Vela.Docs/Vela.Docs.csproj

# The docs embed a downloadable admin template and the render-mode sample.
COPY . .
RUN dotnet publish samples/Vela.Docs/Vela.Docs.csproj -c Release --no-restore -o /out -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble
WORKDIR /app
RUN apt-get update && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/* \
    && install -d -o app -g app -m 700 /home/app/.aspnet/DataProtection-Keys
COPY --from=build /out/ ./
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER app
HEALTHCHECK --interval=10s --timeout=4s --start-period=15s --retries=5 \
    CMD curl -fsS http://127.0.0.1:8080/healthz || exit 1
ENTRYPOINT ["dotnet", "Vela.Docs.dll"]
