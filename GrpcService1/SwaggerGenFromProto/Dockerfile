FROM rvolosatovs/protoc AS base

WORKDIR /app

RUN apk add --no-cache jq

FROM base AS build

WORKDIR /src

COPY ["SwaggerGenFromProto/generate_swagger_from_proto.sh", "/usr/local/bin/generate_swagger_from_proto.sh"]

RUN chmod +x /usr/local/bin/generate_swagger_from_proto.sh

ENTRYPOINT ["/usr/local/bin/generate_swagger_from_proto.sh"]
