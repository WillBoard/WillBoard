# Docker

The `docker` folder contains a simple demonstration Dockerfile (`demonstration.dockerfile`).

## Build

Execute from the repository root:

```
docker build --file docker/demonstration.dockerfile --tag willboard-demonstration .
```

## Run

```
docker run --name willboard-demonstration --publish 5000:5000 willboard-demonstration
```

WillBoard should be available at `http://localhost:5000`. The default administrator `AccountId` is `00000000-0000-0000-0000-000000000000` and `Password` is `password`.

Add named volumes to keep the database and uploaded files after the container is removed:

```
docker run --name willboard-demonstration --publish 5000:5000 --volume willboard-demonstration-database:/var/lib/mysql --volume willboard-demonstration-files:/willboard/wwwroot/boards willboard-demonstration
```
