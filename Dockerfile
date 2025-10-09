FROM mcr.microsoft.com/dotnet/sdk:8.0
WORKDIR /app

COPY *.csproj ./
RUN dotnet restore

COPY . ./
RUN dotnet publish -c Release -o out

# Copy entrypoint
COPY entrypoint.sh .
RUN chmod +x entrypoint.sh

# Add dotnet tools to PATH
ENV PATH="$PATH:/root/.dotnet/tools"

EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000

ENTRYPOINT ["./entrypoint.sh"]
