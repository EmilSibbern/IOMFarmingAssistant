FROM mcr.microsoft.com/dotnet/sdk:10.0.400 AS build
WORKDIR /app
COPY src/ src/
RUN dotnet publish src/Iom.Web/Iom.Web.csproj -c Release -o /publish

FROM nginxinc/nginx-unprivileged:1.28.2-alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /publish/wwwroot/ /usr/share/nginx/html/
USER 101
EXPOSE 8080
HEALTHCHECK --interval=15s --timeout=3s --start-period=5s --retries=3 \
    CMD wget -q -O /dev/null http://127.0.0.1:8080/index.html || exit 1
