
FROM node:22.22.3-bookworm-slim AS build
RUN npm install -g npm@11.19.0

WORKDIR /app

COPY package.json package-lock.json ./
RUN npm ci

COPY . ./
RUN npm run build

FROM nginx:alpine AS runtime
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist/tajaride-web/browser /usr/share/nginx/html

EXPOSE 80
