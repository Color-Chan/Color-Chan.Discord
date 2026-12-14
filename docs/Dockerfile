# Builds and serves the DocFX documentation site locally.
#
# Run from the repository root (the API docs are generated from the projects in src/):
#   docker build -f docs/Dockerfile -t color-chan-docs .
#   docker run --rm -p 8080:8080 color-chan-docs
# Then open http://localhost:8080

FROM mcr.microsoft.com/dotnet/sdk:11.0

LABEL maintainer="BrammyS <https://github.com/BrammyS>"
LABEL org.label-schema.name="Color-Chan.Discord docs"
LABEL org.label-schema.description="Local preview of the Color-Chan.Discord documentation"
LABEL org.label-schema.url="https://github.com/Color-Chan/Color-Chan.Discord"

ARG DOCFX_VERSION=2.82.0
RUN dotnet tool install --global docfx --version ${DOCFX_VERSION}
ENV PATH="${PATH}:/root/.dotnet/tools"

WORKDIR /repo
COPY . .

# Restore first, DocFX needs the packages to generate the API metadata.
RUN dotnet restore Color-Chan.Discord.sln

WORKDIR /repo/docs
RUN docfx docfx.json

EXPOSE 8080
ENTRYPOINT ["docfx", "serve", "_site", "--hostname", "0.0.0.0", "--port", "8080"]
