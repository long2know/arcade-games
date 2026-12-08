# Arcade Games

The homepage lists the titles from the original arcade menu. Select **Play Galaga** to start, use the arrow keys to move and hold Space to fire. Choose **Back to game menu** or press Escape to return. Space Invaders, Arkanoid, Pac-Man and Donkey Kong are listed but not playable: the repository contains their names, not their game implementations.

Set `DOCKER_DATA` to your Docker data directory, then run:

```sh
docker compose pull
docker compose up -d
```

Open **http://localhost:8915/arcade-games/**. The service listens on port 8080 inside the container. `BASE_URL` selects the deployment prefix; leave it unset to serve at `/`. Compose's `user: "1000:1000"` sets the process identity.

Galaga draws its sprites in code. `src/Assets/` and `src/Audio/` contain manager classes, not artwork or sound files. Browser media belongs under `src/wwwroot/` and must be referenced by the game. The WebAssembly runtime, game code and this web directory ship in the image. `/app/data` is a separate data mount, not a public asset directory.

Pushes to `main` build the image, start it with `docker-compose.yml`, check the served asset hashes and boot the game in Chrome before publishing `ghcr.io/long2know/arcade-games:latest` and a matching commit-SHA tag.
