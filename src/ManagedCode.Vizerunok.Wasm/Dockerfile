FROM mcr.microsoft.com/dotnet/sdk:10.0.405-noble@sha256:20ea3ff66cb468380b277c332b64cf816a385e44179a11f43fbd9385de4b0f60 AS sdk
FROM emscripten/emsdk:3.1.56@sha256:f9479effb0d095fea1c8501b57c18d13876a5e3bfebcb71f0da68a0fe49c935f AS compiler
COPY --from=sdk /usr/share/dotnet /usr/share/dotnet
ENV PATH="/usr/share/dotnet:${PATH}" DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    MSBuildEnableWorkloadResolver=false DOTNET_PROCESSOR_COUNT=3 EMCC_CORES=2 BINARYEN_CORES=2

# Cache the pinned compiler and runtime independently of engine changes.
WORKDIR /repo
COPY Directory.Build.props Directory.Packages.props ./
COPY src/ManagedCode.Vizerunok/*.csproj src/ManagedCode.Vizerunok/
COPY src/ManagedCode.Vizerunok.Wasm/*.csproj src/ManagedCode.Vizerunok.Wasm/llvm.nuget.config src/ManagedCode.Vizerunok.Wasm/
RUN dotnet restore src/ManagedCode.Vizerunok.Wasm -p:RuntimeIdentifier=browser-wasm \
    --configfile src/ManagedCode.Vizerunok.Wasm/llvm.nuget.config
COPY src/ src/
RUN dotnet publish src/ManagedCode.Vizerunok.Wasm -c Release -r browser-wasm --no-restore -warnaserror -m:2 -o /module

FROM scratch
COPY --from=compiler /module/vizerunok.wasm /module/vizerunok.js /
