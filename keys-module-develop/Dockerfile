FROM mcr.microsoft.com/dotnet/core/sdk:2.2 AS build

EXPOSE 5004
WORKDIR /src/KeysModule/
COPY . .

ENTRYPOINT ["/bin/bash", "init.sh"]
