# Build desde la raíz del repo: podman build -f frontend/event-ui/Dockerfile .
FROM node:20-alpine AS build
WORKDIR /app

COPY frontend/event-ui/package*.json ./
RUN npm ci

COPY frontend/event-ui/ ./
# Variables de build (se pueden pasar en docker build --build-arg)
ARG VITE_API_URL=http://localhost:8080
ARG VITE_DEMO_ADMIN_TOKEN=
ENV VITE_API_URL=$VITE_API_URL VITE_DEMO_ADMIN_TOKEN=$VITE_DEMO_ADMIN_TOKEN
RUN npm run build

FROM nginx:alpine
COPY --from=build /app/dist /usr/share/nginx/html
RUN echo 'server { root /usr/share/nginx/html; index index.html; location / { try_files $uri $uri/ /index.html; } }' > /etc/nginx/conf.d/default.conf
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
