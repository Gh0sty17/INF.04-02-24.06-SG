from pathlib import Path


class Album:
    def __init__(
        self,
        wykonawca: str,
        tytul: str,
        liczba_utworow: int,
        rok_wydania: int,
        liczba_pobran: int,
    ) -> None:
        self.wykonawca: str = wykonawca
        self.tytul: str = tytul
        self.liczba_utworow: int = liczba_utworow
        self.rok_wydania: int = rok_wydania
        self.liczba_pobran: int = liczba_pobran


def wczytaj_albumy(nazwa_pliku: str = "Dane.txt") -> list[Album]:
    sciezka = Path(nazwa_pliku)
    if not sciezka.exists() and Path("Data.txt").exists():
        sciezka = Path("Data.txt")

    linie = [
        linia.strip()
        for linia in sciezka.read_text(encoding="utf-8").splitlines()
        if linia.strip() != ""
    ]

    albumy: list[Album] = []
    rozmiar_rekordu = 5

    for i in range(0, len(linie) - (len(linie) % rozmiar_rekordu), rozmiar_rekordu):
        wykonawca = linie[i]
        tytul = linie[i + 1]
        liczba_utworow = int(linie[i + 2])
        rok_wydania = int(linie[i + 3])
        liczba_pobran = int(linie[i + 4])

        albumy.append(
            Album(wykonawca, tytul, liczba_utworow, rok_wydania, liczba_pobran)
        )

    return albumy

"""
/********************************************************************
nazwa funkcji: wyswietl_albumy

opis funkcji: Wyswietla w konsoli w osobnych liniach dane wszystkich wczytanych albumow

parametry: albumy - lista obiektow klasy Album do wyswietlenia

zwracany typ i opis: brak - funkcja wypisuje dane na standardowe wyjscie

autor: Julia
********************************************************************/
"""
def wyswietl_albumy(albumy: list[Album]) -> None:
    for album in albumy:
        print(album.wykonawca)
        print(album.tytul)
        print(album.liczba_utworow)
        print(album.rok_wydania)
        print(album.liczba_pobran)
        print()


def main() -> None:
    albumy = wczytaj_albumy()
    wyswietl_albumy(albumy)


if __name__ == "__main__":
    main()
