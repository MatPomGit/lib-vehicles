# MatPom Vehicles

Pakiet UPM 0.1.0 do choreografii pojazdów w animacjach filmowych Unity 6.7. Autor: Mateusz Pomianek. Ręcznie wskazana ścieżka, kluczowana pozycja w czasie, wizualny obrót kół i punkt odniesienia kamery. Bez fizyki jazdy, nawigacji, zachowań autonomicznych i operacyjnego modelowania systemów uzbrojenia.

**Szybki start:** Tools > Vehicles > Create Demo Prefab tworzy lokalny DeliveryVan.prefab i Drive.anim. Tools > Vehicles > Place Demo In Scene umieszcza go w bieżącej scenie. Wstaw Drive.anim jako Animation Track w Timeline (Animator w korzeniu). CameraAnchor wskazuje punkt dla kamery Cinemachine. Po zmianie Progress kliknij Apply authored pose. Prefaby źródłowe można przygotowywać osobno w lib-assets.

[Instalacja](docs/installation.md) · [Obsługa](docs/runbook.md) · [API](docs/contracts.md) · [Roadmapa](ROADMAP.md).

Walidacja strukturalna: `python scripts/validate_repository.py --phase scaffold`, `python -m unittest discover -s tests -v`. Czysty import Unity, odbiór Windows/GPU i integracja z Unity Studio: NOT_RUN. Brak wydania.
