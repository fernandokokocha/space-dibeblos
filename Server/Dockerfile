FROM ruby:3.3-alpine

WORKDIR /app
COPY app.rb /app/app.rb

ENV PORT=80 DATA_DIR=/data
EXPOSE 80
VOLUME ["/data"]

CMD ["ruby", "/app/app.rb"]
