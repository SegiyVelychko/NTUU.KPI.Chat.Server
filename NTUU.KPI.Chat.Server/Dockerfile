FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 5000
EXPOSE 11111
EXPOSE 30000

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["NTUU.KPI.Chat.Server/NTUU.KPI.Chat.Server.Host.csproj", "NTUU.KPI.Chat.Server/"]
COPY ["NTUU.KPI.Chat.Server.Application/NTUU.KPI.Chat.Server.Application.csproj", "NTUU.KPI.Chat.Server.Application/"]
COPY ["NTUU.KPI.Chat.Server.Orleans/NTUU.KPI.Chat.Server.Orleans.csproj", "NTUU.KPI.Chat.Server.Orleans/"]
COPY ["NTUU.KPI.Chat.Contracts/NTUU.KPI.Chat.Contracts.csproj", "NTUU.KPI.Chat.Contracts/"]

RUN dotnet restore "NTUU.KPI.Chat.Server/NTUU.KPI.Chat.Server.Host.csproj"

COPY . .

RUN dotnet build "NTUU.KPI.Chat.Server/NTUU.KPI.Chat.Server.Host.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "NTUU.KPI.Chat.Server/NTUU.KPI.Chat.Server.Host.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NTUU.KPI.Chat.Server.Host.dll"]
