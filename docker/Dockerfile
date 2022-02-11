FROM node:12.18.4-alpine3.10

RUN apk add --update git bash curl nodejs npm openjdk11 gnupg \
    && npm install -g sonarqube-scanner \
    && export sonarCliVer=$(sonar-scanner -v | awk '/Downloading from/ {print $4}' | awk -F'[/:]+' '{print $5}' | awk -F'-' '{print $4}') \
    && echo "Using sonar-scanner-cli version: $sonarCliVer" \
    && sed -i 's/use_embedded_jre=true/use_embedded_jre=false/g' /root/.sonar/native-sonar-scanner/sonar-scanner-$sonarCliVer-linux/bin/sonar-scanner \
    && npm config set unsafe-perm true

ENV AWS_CLI_VERSION 1.15.47

RUN apk --no-cache update && \
    apk --no-cache add python py-pip py-setuptools ca-certificates groff less g++ build-base cairo-dev \
    jpeg-dev pango-dev musl-dev giflib-dev pixman-dev pangomm-dev libjpeg-turbo-dev freetype-dev && \    
    pip --no-cache-dir install awscli==${AWS_CLI_VERSION} && \
    rm -rf /var/cache/apk/*
