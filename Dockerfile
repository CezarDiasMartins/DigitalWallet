# syntax=docker/dockerfile:1

# Compilação do Backend
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS backend-build

ARG PROJECT_PATH

WORKDIR /src

COPY Backend/ ./Backend/

RUN find Backend -type d \( -name bin -o -name obj \) \
    -prune -exec rm -rf {} +

RUN dotnet publish "$PROJECT_PATH" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false


# Execução do Backend
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS backend

ARG DLL_NAME

ENV APP_DLL=${DLL_NAME}
ENV ASPNETCORE_URLS=http://+:8080

WORKDIR /app

COPY --from=backend-build /app/publish .

EXPOSE 8080

ENTRYPOINT ["sh", "-c", "exec dotnet \"$APP_DLL\""]


# Compilação do Frontend
FROM node:24-bookworm-slim AS frontend-build

WORKDIR /src/Frontend

COPY Frontend/ .

RUN npm ci

RUN npm run build -- --configuration production --output-path=dist/docker


# Execução do Frontend
FROM nginx:stable-alpine AS frontend

COPY --from=frontend-build /src/Frontend/dist/docker/browser/ /usr/share/nginx/html/

COPY <<'NGINX' /etc/nginx/conf.d/default.conf
server {
    listen 80;

    root /usr/share/nginx/html;
    index index.html;

    location / {
        try_files $uri $uri/ /index.html;
    }

    location /api/ {
        proxy_pass http://gateway-api:8080;
        proxy_read_timeout 120s;
    }
}
NGINX

EXPOSE 80