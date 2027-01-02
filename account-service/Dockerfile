FROM mcr.microsoft.com/dotnet/sdk:10.0
WORKDIR /app
COPY AccountService.csproj .
RUN dotnet restore
COPY Program.cs index.html ./
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
CMD ["dotnet", "run", "--no-restore", "--configuration", "Release"]
