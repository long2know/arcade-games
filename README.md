# Arcade Games

The image serves the repository's Galaga-style game in a browser. Use the arrow keys to move and hold Space to fire. The other titles in the original menu do not have game implementations in this repository.

Set `DOCKER_DATA` to your Docker data directory, then run:

```sh
docker compose pull
docker compose up -d
```

Open **http://localhost:8915/arcade-games/**. The service listens on port 8080 inside the container. `BASE_URL` selects the deployment prefix; leave it unset to serve at `/`. Compose's `user: "1000:1000"` sets the process identity.

The game draws its sprites in code. The WebAssembly runtime, game code and all files under `src/wwwroot/` ship in the image, separate from the `/app/data` mount. No CDN or asset download is needed at runtime.

Pushes to `main` build the image, start it with `docker-compose.yml`, check the served asset hashes and boot the game in Chrome before publishing `ghcr.io/long2know/arcade-games:latest` and a matching commit-SHA tag.
