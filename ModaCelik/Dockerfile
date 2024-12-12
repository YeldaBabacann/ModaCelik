# 1. .NET Core SDK image to build the application
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build

# 2. Set the working directory inside the container
WORKDIR /app

# 3. Copy csproj and restore dependencies
COPY *.csproj ./
RUN dotnet restore

# 4. Copy the rest of the project files
COPY . ./

# 5. Build the application
RUN dotnet publish -c Release -o /publish

# 6. Use a lightweight runtime image to run the application
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS runtime

# 7. Set the working directory for the runtime image
WORKDIR /app

# 8. Copy the built application from the previous stage
COPY --from=build /publish .

# 9. Expose port 80 for the application
EXPOSE 80

# 10. Run the application
ENTRYPOINT ["dotnet", "ModaCelik.dll"]
