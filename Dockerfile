FROM mcr.microsoft.com/dotnet/sdk:8.0 AS dev
WORKDIR /src

COPY . .

ENV API_CSPROJ=src/NtierDemo.Api/NtierDemo.Api.csproj

RUN dotnet restore $API_CSPROJ

EXPOSE 5106
ENV ASPNETCORE_URLS=http://+:5106
CMD ["sh", "-c", "dotnet watch --project $API_CSPROJ run --urls http://+:5106"]


FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .

ENV API_CSPROJ=src/NtierDemo.Api/NtierDemo.Api.csproj
RUN dotnet restore $API_CSPROJ
RUN dotnet publish $API_CSPROJ -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 5106
ENV ASPNETCORE_URLS=http://+:5106
ENTRYPOINT ["dotnet", "NtierDemo.Api.dll"]
