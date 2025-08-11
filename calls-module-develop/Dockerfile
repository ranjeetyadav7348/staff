FROM mcr.microsoft.com/dotnet/core/sdk:2.2 AS build

EXPOSE 5007
WORKDIR /src/CallModule/
COPY . .

ENTRYPOINT ["/bin/bash", "init.sh"]
