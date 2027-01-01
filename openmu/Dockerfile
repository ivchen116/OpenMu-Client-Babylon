# The official OpenMU image plus our plugins: one extra folder and a startup hook, nothing of OpenMU rebuilt.
ARG OPENMU_IMAGE=munique/openmu:0.9.10

FROM ${OPENMU_IMAGE} AS openmu

FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
COPY --from=openmu /app /openmu
WORKDIR /src
COPY plugins/ ./
RUN dotnet publish MuPlugins.csproj -c Release -o /out -p:OpenMuDir=/openmu
COPY localization/ /loc/
RUN dotnet build /loc/MuLocalization.csproj -c Release -o /loc/out

FROM ${OPENMU_IMAGE}
# The Alpine base only ships English ICU data, so .NET sees just en/en-US cultures and
# account languages like "zh" never resolve (LocalizedString translations stay English).
# icu-data-full brings the full culture list.
USER root
RUN apk add --no-cache icu-data-full
USER 1000
COPY --from=build /out/MUnique.OpenMU.MuPlugins.dll /out/Serilog.Formatting.Compact.dll /app/plugins/
# zh-CN satellite of GameLogic: the official one has no PlayerMessage table (server chat messages).
COPY --from=build /loc/out/zh-CN/MUnique.OpenMU.GameLogic.resources.dll /app/zh-CN/MUnique.OpenMU.GameLogic.resources.dll
# Accounts use the neutral 'zh' culture; add the same tables as a 'zh' satellite (ResourceManager does not upgrade zh -> zh-CN).
COPY --from=build /loc/out/zh/MUnique.OpenMU.GameLogic.resources.dll /app/zh/MUnique.OpenMU.GameLogic.resources.dll
COPY appsettings.Production.json /app/
ENV DOTNET_STARTUP_HOOKS=/app/plugins/MUnique.OpenMU.MuPlugins.dll
