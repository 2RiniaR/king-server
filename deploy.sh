#!/bin/bash
set -euo pipefail
cd "$HOME/services/king"

read -r actor

# GitHubの一時トークンを既存サービスのDocker設定に残さない
DOCKER_CONFIG=$(mktemp -d)
export DOCKER_CONFIG
trap 'rm -f "$DOCKER_CONFIG/config.json"; rmdir "$DOCKER_CONFIG"' EXIT
docker login ghcr.io --username "$actor" --password-stdin
docker compose up -d --pull always --wait app
