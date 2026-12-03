#!/usr/bin/env bash
set -euo pipefail

install_autosdk_cli() {
  dotnet tool update --global autosdk.cli --prerelease >/dev/null 2>&1 || \
    dotnet tool install --global autosdk.cli --prerelease
}

fetch_spec() {
  curl "$@" \
    --fail --silent --show-error --location \
    --retry 5 --retry-delay 10 --retry-all-errors \
    --connect-timeout 30 --max-time 300
}

# OpenAPI spec: https://api.fal.ai/v1/openapi.json
install_autosdk_cli
rm -rf Generated
fetch_spec --fail --silent --show-error --location https://api.fal.ai/v1/openapi.json -o openapi.json

# The local-file upload declares its `file_upload` part with no type at all, only "Binary file content",
# so it generated as `object` and was sent with ToString(): the type name went up instead of the file.
# Declare it as a binary file part.
upload='.paths["/serverless/files/file/local/{target_path}"].post.requestBody.content["multipart/form-data"].schema.properties.file_upload'
jq -c "($upload) |= (. + {\"type\": \"string\", \"format\": \"binary\"})" openapi.json > openapi.fixed.json
mv openapi.fixed.json openapi.json
if [ "$(jq -r "$upload.format // empty" openapi.json)" != "binary" ]; then
  echo "error: could not declare file_upload as binary on the local-file upload" >&2
  exit 1
fi

# Auth: --security-scheme overrides the spec's apiKey/adminApiKey auth with HTTP bearer.
# Fal uses 'Authorization: Key <api_key>' — FalClient.Authorization.cs rewrites Bearer → Key.
autosdk generate openapi.json \
  --namespace Fal \
  --clientClassName FalClient \
  --targetFramework net10.0 \
  --output Generated \
  --exclude-deprecated-operations \
  --security-scheme Http:Header:Bearer
