FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /source
COPY . .

RUN dotnet publish src/WillBoard.Web/WillBoard.Web.csproj --configuration Release --runtime linux-x64 --self-contained --output /publish

RUN apt-get update && apt-get install --yes --no-install-recommends xz-utils

ADD https://github.com/FFmpeg-Builds/FFmpeg-Builds/releases/download/latest/ffmpeg-master-latest-linux64-gpl.tar.xz /ffmpeg.tar.xz
RUN mkdir /ffmpeg
RUN tar --extract --file /ffmpeg.tar.xz --directory /ffmpeg --strip-components 1

FROM debian:trixie-slim

RUN apt-get update && apt-get install --yes --no-install-recommends mariadb-server ca-certificates libssl3t64 && rm --recursive --force /var/lib/apt/lists/*

RUN mariadb-install-db --user=mysql --datadir=/var/lib/mysql

RUN install --directory --owner=mysql --group=mysql /run/mysqld

COPY scripts/MySQL_Initialization.sql /tmp/database-initialization.sql
RUN mariadbd --user=mysql --datadir=/var/lib/mysql --bootstrap < /tmp/database-initialization.sql

WORKDIR /willboard
COPY --from=build /publish .
COPY --from=build /ffmpeg/bin/ffmpeg Assets/FFmpeg/ffmpeg-linux-64
COPY --from=build /ffmpeg/bin/ffprobe Assets/FFprobe/ffprobe-linux-64

COPY <<EOF configuration.json
{
    "logger": {
        "level": "Information",
        "filterCollection": {
            "Microsoft": "Warning"
        }
    },
    "database": {
        "type": "MySQL",
        "connectionString": "Server=/run/mysqld/mysqld.sock;Protocol=Unix;Database=WillBoard;User ID=root"
    },
    "cache": {
        "type": "Memory",
        "configurationString": ""
    },
    "storage": {
        "type": "Instance"
    },
    "administration": {
        "verificationType": "None",
        "verificationPublicKey": "",
        "verificationSecretKey": ""
    }
}
EOF

EXPOSE 5000

ENTRYPOINT ["/bin/sh", "-c", "mariadbd --user=mysql --datadir=/var/lib/mysql --socket=/run/mysqld/mysqld.sock & exec ./WillBoard.Web --urls http://0.0.0.0:5000"]
