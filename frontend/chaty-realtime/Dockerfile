# Build stage
FROM node:26-alpine AS build

WORKDIR /app

COPY frontend/chaty-realtime/package*.json ./

RUN npm ci

COPY frontend/chaty-realtime/ ./

RUN npm run build

# Runtime stage
FROM nginx:alpine AS final

COPY frontend/chaty-realtime/nginx.conf /etc/nginx/conf.d/default.conf

COPY --from=build /app/dist/chaty-realtime/browser/ /usr/share/nginx/html/

EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]