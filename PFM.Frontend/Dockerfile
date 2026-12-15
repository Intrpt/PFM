# Build context: the PFM.Frontend folder (see compose.yaml at the repository root).

# ---- build ----
FROM node:24-alpine AS build
WORKDIR /src

COPY package.json package-lock.json ./
RUN npm ci

COPY . .
# Production build; uses src/environments/environment.ts (apiUrl '/api', proxied by nginx).
RUN npx ng build --configuration production

# ---- runtime ----
FROM nginx:alpine AS final
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /src/dist/PFM.Frontend/browser /usr/share/nginx/html
EXPOSE 80
