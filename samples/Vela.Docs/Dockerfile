FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS build
WORKDIR /src
COPY Directory.Build.props ./
COPY src/Vela.Blazor/Vela.Blazor.csproj src/Vela.Blazor/
# The .NET 10 SDK detects .razor content at restore time to include blazor.web.js.
COPY samples/Vela.Docs/Vela.Docs.csproj samples/Vela.Docs/App.razor samples/Vela.Docs/
COPY samples/Vela.Docs.Client/Vela.Docs.Client.csproj samples/Vela.Docs.Client/DocsRoot.razor samples/Vela.Docs.Client/
COPY samples/Vela.Docs/Localization/Examples.targets samples/Vela.Docs/Localization/
RUN dotnet restore samples/Vela.Docs/Vela.Docs.csproj

# Include the source used by the offline export command and render-mode sample.
COPY . .
RUN dotnet publish samples/Vela.Docs/Vela.Docs.csproj -c Release --no-restore -o /out -p:UseAppHost=false \
    && test -s /out/wwwroot/_framework/blazor.web.js \
    && test -s /out/wwwroot/_framework/Vela.Docs.Client.*.wasm

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble
WORKDIR /app
RUN apt-get update && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/* \
    && install -d -o app -g app -m 700 /home/app/.aspnet/DataProtection-Keys
COPY --from=build /out/ ./
ARG DOCS_VERSION
ARG DOCS_COMMIT
ARG DOCS_BUILT_AT
ENV ASPNETCORE_HTTP_PORTS=8080 \
    Vela__DocsVersion=${DOCS_VERSION} \
    Vela__DocsCommit=${DOCS_COMMIT} \
    Vela__DocsBuiltAt=${DOCS_BUILT_AT}
EXPOSE 8080
USER app
HEALTHCHECK --interval=10s --timeout=4s --start-period=15s --retries=5 \
    CMD curl -fsS http://127.0.0.1:8080/healthz || exit 1
ENTRYPOINT ["dotnet", "Vela.Docs.dll"]
