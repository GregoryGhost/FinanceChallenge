#!/bin/sh
set -e

: "${SERVICE_ADDRESS:?Need to set SERVICE_ADDRESS}"

PROTO_DIR="/Protos"
PLUGIN_DIR="/Protos/google/api"
OUTPUT_SWAGGER_JSON_FILEPATH="/gen/openapiv2/swagger.config.json"

process_proto2swagger() {
  for proto_file in "$PROTO_DIR"/*.proto; do
    if [ -f "$proto_file" ]; then
      echo "Processing proto_file: $proto_file"
      protoc -I="$PROTO_DIR" -I="$PLUGIN_DIR" --openapiv2_out="$(dirname "$OUTPUT_SWAGGER_JSON_FILEPATH")" "$proto_file"
    fi
  done
}

merge_swagger_files2one() {
  find "$(dirname "$OUTPUT_SWAGGER_JSON_FILEPATH")" -maxdepth 1 -name "*.json" -print0 | \
  xargs -0 jq -s 'add' > "$OUTPUT_SWAGGER_JSON_FILEPATH"
}

update_swagger_config_with_service_address() {
  jq -r ". + {
    \"host\": \"$SERVICE_ADDRESS\",
    \"basePath\": \"\",
    \"schemes\": [\"http\"]
  }" "$OUTPUT_SWAGGER_JSON_FILEPATH" > "$OUTPUT_SWAGGER_JSON_FILEPATH.tmp" && \
  mv "$OUTPUT_SWAGGER_JSON_FILEPATH.tmp" "$OUTPUT_SWAGGER_JSON_FILEPATH" && \
  echo "Swagger JSON generated: $OUTPUT_SWAGGER_JSON_FILEPATH"
}

process_proto2swagger && \
merge_swagger_files2one && \
update_swagger_config_with_service_address
