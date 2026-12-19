#!/usr/bin/env bash
# Creates an invitation tied to one email, and prints the path of its link.
# An operator runs it by hand for the first administrator, who has nobody to invite them,
# because an administrator email can only register with an invitation made for it.
#
# Usage: scripts/create_invitation.sh <email> [connection_string] [database_name] [days]
# Defaults: mongodb://localhost:27017, todolist and 7.
# Needs mongosh.

set -euo pipefail

if [[ $# -lt 1 || -z "$1" ]]; then
  echo "Usage: $0 <email> [connection_string] [database_name] [days]" >&2
  exit 1
fi

email="$1"
connection_string="${2:-mongodb://localhost:27017}"
database_name="${3:-todolist}"
days="${4:-7}"

# uses the token format of the application: 32 random bytes in base64url, and its SHA-256 in lower-case hex
token="$(head -c 32 /dev/urandom | base64 | tr '+/' '-_' | tr -d '=\n')"
token_hash="$(printf '%s' "$token" | sha256sum | cut -d ' ' -f 1)"

# gives the values through the environment, so that no value is put inside the script text
INVITATION_EMAIL="$email" INVITATION_TOKEN_HASH="$token_hash" INVITATION_DAYS="$days" DATABASE_NAME="$database_name" \
  mongosh "$connection_string" --quiet --eval '
const now = new Date();
db.getSiblingDB(process.env.DATABASE_NAME).invitation.insertOne({
  token_hash: process.env.INVITATION_TOKEN_HASH,
  email: process.env.INVITATION_EMAIL.trim().toLowerCase(),
  created_by: "operator",
  created_at: now,
  expires_at: new Date(now.getTime() + Number(process.env.INVITATION_DAYS) * 24 * 3600 * 1000)
});
' >/dev/null

echo "/Account/Register?invite=$token"
