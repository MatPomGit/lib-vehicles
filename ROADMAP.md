# ROADMAP

Plan MVP i stabilnego wydania, 2026-12-24. UPM 0.1.0; cel: ręcznie reżyserowane pojazdy sceniczne i kamera podążająca za nimi, bez symulacji operacyjnej. [Wspólny plan Studio](https://github.com/MatPomGit/unity-studio/blob/main/ROADMAP.md).

Kryteria realizuj po kolei i oznacz po dowodzie z PR, commita lub CI. Postęp z `python scripts/roadmap_progress.py`.

## M0 Koncepcja

- [ ] M0.1 Odbierz podział odpowiedzialności: assety, teren, choreografia, kamera i pasywne VFX.
- [ ] M0.2 Zamknij kontrakt MVP: ruch z Timeline, koła, kamera, neutralny prefab.

## M1 Architektura

- [ ] M1.1 Przejdź scaffold, budżety, metadane UPM i testy Pythona exact SHA.
- [ ] M1.2 Odbierz niezależnie brak zależności Git, rozdział Runtime/Editor i jawne powiązania.

## M2 MVP

- [ ] M2.1 Czysty import w Unity Studio, testy EditMode i demonstracyjny prefab.
- [ ] M2.2 Przypnij zweryfikowany commit w manifeście i lockfile wygenerowanym przez Unity.
- [ ] M2.3 Dodaj neutralną scenę z ruchem i CameraAnchor; odbierz klip 8 s z Timeline.

## M3 Implementacja

- [ ] M3.1 Własny legalny model przygotowany w lib-assets; jawne powiązania kół.
- [ ] M3.2 Rozbudowa narzędzia edycji wizualnej trasy oraz opcjonalnych pętli animacji dekoracyjnych, bez fizyki.
- [ ] M3.3 Integracja kamery Follow/Tracking i storyboardu; bez konkurencji dla lib-cinematic.

## M4 Walidacja

- [ ] M4.1 Rzeczywiste nagranie 1080p i 4K, ocena skali, kontaktu wizualnego z drogą i płynności.
- [ ] M4.2 Dwa przebiegi i przewijanie w obu kierunkach, brak driftu, brak nadpisania własnych assetów.
- [ ] M4.3 Audyt praw do modeli, materiałów, animacji i zależności przechodnich.

## M5 Użyteczność

- [ ] M5.1 Użytkownik umieszcza prefab, edytuje trasę i nagrywa bez pisania kodu.
- [ ] M5.2 Sprawdź drugi dekoracyjny model i wariant bez kół, kamera działa z oboma.

## M6 Stabilizacja

- [ ] M6.1 Pełne testy konsumenckie na dokładnym pinie, niezależna recenzja API/kontraktu.
- [ ] M6.2 Domknij regresje i udokumentuj migrację oraz dokładny hash artefaktu.

## M7 Wydanie

- [ ] M7.1 Po odrębnej zgodzie właściciela udostępnij identyfikowalny artefakt z sumą SHA256.
- [ ] M7.2 Odbierz czystą instalację w Studio i fizyczne nagranie.
