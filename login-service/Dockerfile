FROM eclipse-temurin:17-jdk
WORKDIR /app
COPY Login.java index.html ./
RUN javac Login.java
EXPOSE 8080
CMD ["java", "Login"]
