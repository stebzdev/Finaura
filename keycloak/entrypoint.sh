#!/bin/sh
set -e

mkdir -p /opt/keycloak/data/import
cp /opt/keycloak/bootstrap/finaura-realm.json /opt/keycloak/data/import/finaura-realm.json

exec /opt/keycloak/bin/kc.sh "$@"