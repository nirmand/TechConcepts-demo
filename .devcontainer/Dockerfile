# Start with a .NET SDK base image
FROM mcr.microsoft.com/dotnet/sdk:9.0

# Install Node.js 24 LTS on top of the .NET SDK image
# This ensures that both tools are in the same environment.
RUN apt-get update && apt-get install -y apt-transport-https ca-certificates curl gnupg
RUN curl -fsSL https://deb.nodesource.com/gpgkey/nodesource-repo.gpg.key | gpg --dearmor -o /etc/apt/keyrings/nodesource.gpg
RUN echo "deb [signed-by=/etc/apt/keyrings/nodesource.gpg] https://deb.nodesource.com/node_24.x nodistro main" | tee /etc/apt/sources.list.d/nodesource.list
RUN apt-get update && apt-get install -y nodejs

# Install certificate for HTTPS
RUN dotnet dev-certs https --trust
# Set the working directory for your project
WORKDIR /app

# The devcontainer will mount your source code here