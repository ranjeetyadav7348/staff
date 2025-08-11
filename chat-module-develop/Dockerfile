FROM mcr.microsoft.com/dotnet/core/sdk:2.2 AS build

EXPOSE 5006
WORKDIR /src/ChatModule/
COPY . .

ENTRYPOINT ["/bin/bash", "init.sh"]