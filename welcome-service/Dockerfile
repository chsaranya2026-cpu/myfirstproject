FROM eclipse-temurin:17-jdk
WORKDIR /app
COPY Welcome.java index.html ./
RUN javac Welcome.java
EXPOSE 8080
CMD ["java", "Welcome"]
