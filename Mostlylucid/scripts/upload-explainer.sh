#!/usr/bin/env bash
# Publish a self-contained, trusted explainer directory through the site's existing uploads mount.
# Example: scripts/upload-explainer.sh user@web ./learning-lab learning-v1
set -euo pipefail

if [[ $# != 3 ]]; then
    echo "Usage: $0 SSH_DESTINATION LOCAL_DIRECTORY VERSIONED_NAME" >&2
    exit 2
fi

destination=$1
directory=$2
name=$3
if [[ ! $destination =~ ^[A-Za-z0-9][A-Za-z0-9.@_-]*$ || ! $name =~ ^[a-z0-9][a-z0-9-]*$ ]]; then
    echo "Use an SSH hostname or user@hostname and a lowercase versioned name." >&2
    exit 2
fi
cd -- "$directory"
if [[ ! -s index.html || -n $(find . ! -type f ! -type d -print -quit) ]]; then
    echo "Supply a directory containing index.html and regular files only." >&2
    exit 2
fi

# The remote staging directory is on the same filesystem as the published directory.
# mkdir serialises concurrent uploads for a name. A version can only be published once.
COPYFILE_DISABLE=1 tar -cf - . | ssh "$destination" "set -eu
    cd /mnt/mostlylucid/uploads
    mkdir -p explainers
    cd explainers
    mkdir .$name-upload
    trap 'rm -rf -- .$name-upload' EXIT
    test ! -e $name
    tar -xf - -C .$name-upload
    mv .$name-upload $name"
echo "/uploads/explainers/$name/index.html"
