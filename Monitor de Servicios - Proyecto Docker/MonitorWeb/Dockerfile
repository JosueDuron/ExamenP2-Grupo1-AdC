#  Dockerfile - Dashboard Web 

FROM nginx:alpine

# Configuracion personalizada de Nginx (proxy inverso hacia la API)
COPY nginx.conf /etc/nginx/conf.d/default.conf

# Archivos estaticos del Dashboard
COPY index.html /usr/share/nginx/html/
COPY app.js /usr/share/nginx/html/

EXPOSE 80
