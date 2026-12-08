FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY QuitoVibesMvc/QuitoVibesMvc.csproj QuitoVibesMvc/
RUN dotnet restore QuitoVibesMvc/QuitoVibesMvc.csproj

COPY QuitoVibesMvc/ QuitoVibesMvc/
RUN dotnet publish QuitoVibesMvc/QuitoVibesMvc.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV PORT=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "QuitoVibesMvc.dll"]
