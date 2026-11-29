# Noppapeli

## Projektin kuvaus

Noppapeli on C#-kielella toteutettu konsolisovellus,
jossa pelaaja pelaa tietokonetta vastaan.

Molemmat heittävät noppaa, jonka silmäluku on 1-6.
Suuremman silmäluvun saanut voittaa kierroksen.

Peli laskee pisteet ja näyttää lopullisen voittajan.

## Teknologiat

- C#
- .NET
- PowerShell
- Git
- GitHub

## Pelin käynnistäminen

Projektin käynnistämiseen tarvitaan .NET SDK.

Käynnistä peli komennolla:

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

Kehitin projektia vaiheittain selkeilla commit-viesteilla.

### Feature-haarat

Projektissa käytettiin seuraavia haaroja:

- feature/nopanheitto
- feature/tietokonevastustaja
- feature/tervehdys
- feature/erotin
- feature/pistelaskuri

### Merge-konflikti

Merge-konflikti luotiin muuttamalla samaa tervehdystekstiä
kahdessa eri haarassa.

Konflikti ratkaistiin PowerShellissa yhdistämällä
molempien haarojen tervehdystekstit.

### Git stash

Keskeneräinen lopputervehdys tallennettiin väliaikaisesti
git stash -komennolla ja palautettiin git stash pop -komennolla.

### Git revert

Nopan silmäluku muutettiin tarkoituksella virheelliseksi.
Virheellinen commit peruttiin git revert -komennolla.

### Git cherry-pick

Visuaalisen erottimen commit kopioitiin feature-haarasta
main-haaraan git cherry-pick -komennolla.

### Gitignore

Bin- ja obj-kansiot seka salainen.txt-tiedosto
ohitettiin .gitignore-tiedoston avulla.

Toimivuus testattiin git check-ignore -komennolla.

### Git rebase

Pistelaskurihaara päivitettiin ennen yhdistamista
git rebase main -komennolla.

### Pull Request

Pistelaskurihaara yhdistettiin main-haaraan
GitHub Pull Requestin kautta.

## Versio

v1.0.0 - Noppapelin valmis versio.
