# Gestion des Consommations Électriques
## Application C# WPF + MySQL — .NET Framework 4.8.1 pour le cours de GEDB par Randy
## Dépôt github : https://github.com/Randi-Dcht/conso_CSharp_sql
## Dev on Ubuntu avec docker

---

## Prérequis pour lancer cette app

- Windows 10 / 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (x64)

### 1. Installer .NET 8 SDK

1. Télécharger le SDK sur https://dotnet.microsoft.com/download/dotnet/8.0 et sélectionner la bonne architecture

---

## Installation de l'app

### 1. Initialiser la db 
```
1. prendre le fichier tables.sql pour générer la table et utilisateur pour l'app
```

### 2. Utiliser le logiciel
```
1. Ouvrir un terminal dans le dossier windows 
2. une fois dans le répertoire consommation, alors taper la commande `dotnet build`
3. une fois la compilation réussie alors taper cette commande pour éxécuter le programme : dotnet run --project Consommation/Consommation.csproj
4. savoir s'amuser à cliquer par tout 
```


## Créer un éxécutable windows 

```
dotnet publish Consommation\Consommation.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o dist
```
