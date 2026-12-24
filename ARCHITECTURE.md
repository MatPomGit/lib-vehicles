# Architektura

Pakiet Packages/com.matpom.vehicles zawiera Runtime (RouteSampler, VehicleChoreography) i Editor (generator neutralnego prefabu, inspektor). Runtime przelicza jawny parametr progress na pozycję wzdłuż zadanego wielokąta, orientację i obrót wizualnych kół. Nie korzysta z kroku symulacji, fizyki, czujników ani nawigacji. Zapisany klip steruje parametrem. Testy EditMode w pakiecie.

lib-assets przygotowuje modele, lib-landscape tereny i drogi, lib-cinematic kamery i nagrania, lib-vfx niezależne efekty inscenizowane, lib-materials materiały. Nie ma zależności Git między bibliotekami ani kopii implementacji. Unity Studio przypina pakiet po odbiorze. Brak integracji umożliwiającej rzeczywiste funkcje uzbrojenia.

[API](docs/contracts.md) · [Dane](docs/architecture/data-flow.md) · [Testy](docs/testing.md).
