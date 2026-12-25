FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY FourthTaskItransition/FourthTaskItransition.csproj FourthTaskItransition/
RUN dotnet restore FourthTaskItransition/FourthTaskItransition.csproj

COPY . .
WORKDIR /src/FourthTaskItransition

RUN dotnet publish FourthTaskItransition.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "FourthTaskItransition.dll"]
