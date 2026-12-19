#!/usr/bin/env bash
# Creates the MongoDB indexes of the application, which never creates them itself.
# It can run again at any time: an index that is already there is left as it is.
#
# Usage: scripts/create_mongodb_indexes.sh [connection_string] [database_name]
# Defaults: mongodb://localhost:27017 and todolist.
# Needs mongosh.

set -euo pipefail

connection_string="${1:-mongodb://localhost:27017}"
database_name="${2:-todolist}"

# gives the database name through the environment, so that no value is put inside the script text
DATABASE_NAME="$database_name" mongosh "$connection_string" --quiet --eval '
const database = db.getSiblingDB(process.env.DATABASE_NAME);

// matches the filter and the sort of the task list query
database.todo_item.createIndex({ userId: 1, _id: -1 }, { name: "userId_1__id_-1" });

// serves the sign-in, which finds the user by name, and the forms that find the user by email
database.users.createIndex({ normalized_username: 1 }, { name: "normalized_username_1" });
database.users.createIndex({ normalized_emailaddress: 1 }, { name: "normalized_emailaddress_1" });

for (const name of ["todo_item", "users"]) {
  print(name + ": " + database.getCollection(name).getIndexes().map(i => i.name).join(", "));
}
'
