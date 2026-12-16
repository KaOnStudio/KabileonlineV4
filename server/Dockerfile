# Yalnızca yerel geliştirme ve test içindir. Bağlam: server/ klasörü (docker-compose.yml bunu kullanır).
# Parola ve anahtar imaja girmez; hepsi ortam değişkeniyle gelir.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS derle
WORKDIR /kaynak

# Önce yalnızca proje dosyaları: paket indirme katmanı kaynak değişince yeniden kurulmaz.
COPY Directory.Build.props ./
COPY src/Kabile.Kural/Kabile.Kural.csproj src/Kabile.Kural/
COPY src/Kabile.Sunucu/Kabile.Sunucu.csproj src/Kabile.Sunucu/
COPY icerik/ icerik/
RUN dotnet restore src/Kabile.Sunucu/Kabile.Sunucu.csproj

COPY src/Kabile.Kural/ src/Kabile.Kural/
COPY src/Kabile.Sunucu/ src/Kabile.Sunucu/
RUN dotnet publish src/Kabile.Sunucu/Kabile.Sunucu.csproj -c Release --no-restore -o /uygulama

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS calis
WORKDIR /uygulama
COPY --from=derle /uygulama ./
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "Kabile.Sunucu.dll"]
