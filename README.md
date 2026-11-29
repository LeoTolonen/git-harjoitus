# Noppapeli

## Projektin kuvaus

Noppapeli on C#-kielella toteutettu konsolisovellus,
jossa pelaaja pelaa tietokonetta vastaan.

Molemmat heittavat noppaa, jonka silmaluku on 1-6.
Suuremman silmaluvun saanut voittaa kierroksen.

Peli laskee pisteet ja nayttaa lopullisen voittajan.

## Teknologiat

- C#
- .NET
- PowerShell
- Git
- GitHub

## Pelin kaynnistaminen

Projektin kaynnistamiseen tarvitaan .NET SDK.

Kaynnista peli komennolla:

    dotnet run

## Pelin ominaisuudet

- Pelaajan nopanheitto
- Tietokonevastustaja
- Kierroksen voittajan tarkistus
- Tasapelin tunnistaminen
- Pisteiden laskeminen
- Useita pelikierroksia
- Lopullisen voittajan ilmoittaminen

## Git-harjoitukset

### SSH

Repositorio kloonattiin GitHubista SSH-yhteydella.

### Commitit

Projektia kehitettiin vaiheittain selkeilla commit-viesteilla.

### Feature-haarat

Projektissa kaytettiin seuraavia haaroja:

- feature/nopanheitto
- feature/tietokonevastustaja
- feature/tervehdys
- feature/erotin
- feature/pistelaskuri

### Merge-konflikti

Merge-konflikti luotiin muuttamalla samaa tervehdystekstia
kahdessa eri haarassa.

Konflikti ratkaistiin PowerShellissa yhdistamalla
molempien haarojen tervehdystekstit.

### Git stash

Keskenerainen lopputervehdys tallennettiin valiaikaisesti
git stash -komennolla ja palautettiin git stash pop -komennolla.

### Git revert

Nopan silmaluku muutettiin tarkoituksella virheelliseksi.
Virheellinen commit peruttiin git revert -komennolla.

### Git cherry-pick

Visuaalisen erottimen commit kopioitiin feature-haarasta
main-haaraan git cherry-pick -komennolla.

### Gitignore

Bin- ja obj-kansiot seka salainen.txt-tiedosto
ohitettiin .gitignore-tiedoston avulla.

Toimivuus testattiin git check-ignore -komennolla.

### Git rebase

Pistelaskurihaara paivitettiin ennen yhdistamista
git rebase main -komennolla.

### Pull Request

Pistelaskurihaara yhdistettiin main-haaraan
GitHub Pull Requestin kautta.

## Versio

v1.0.0 - Noppapelin ensimmainen valmis versio.
