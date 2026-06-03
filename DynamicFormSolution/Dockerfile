FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY DynamicForm.sln ./
COPY DynamicForm.Core/ DynamicForm.Core/
COPY DynamicForm.Infrastructure/ DynamicForm.Infrastructure/
COPY DynamicForm.Api/ DynamicForm.Api/
RUN dotnet restore DynamicForm.Api/DynamicForm.Api.csproj
RUN dotnet publish DynamicForm.Api/DynamicForm.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "DynamicForm.Api.dll"]
