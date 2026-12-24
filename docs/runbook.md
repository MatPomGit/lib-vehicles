# Obsługa

1. Tools > Vehicles > Create Demo Prefab tworzy DeliveryVan.prefab, Drive.anim i materiały w Assets/GeneratedVehicles/GUID. Place Demo In Scene dodatkowo wstawia nową instancję w bieżącej scenie. Nie nadpisuje poprzednich assetów.
2. Przeciągnij prefab do sceny, wybierz VehicleChoreography i zdefiniuj Points zgodnie z fikcyjną drogą. Współrzędne są lokalne względem obiektu trasy. Jednolita skala 1 jest zalecana. Zaznacz obiekt, aby widzieć łamaną. Własny model umieść pod Visual Root; pivots kół muszą być jego potomkami.
3. Ustaw radius i oś wizualnego obrotu kół. Ustaw Progress na 0, przywróć wyjściowe orientacje kół, użyj Capture wheel rest rotations. Apply authored pose odświeża wygląd. Nie dodawaj WheelCollider ani Rigidbody do demonstracji. Dla dekoracyjnego pojazdu bez kół pozostaw Wheels puste; klipy dalszych elementów wizualnych przygotuj ręcznie.
4. Timeline: dodaj Animation Track powiązany z Animatorem korzenia i wstaw Drive.anim. Jest to liniowy postęp 0–1 w 8 s, nie profil fizycznej prędkości. Zmień krzywą według ujęcia. Ścieżka jest łamana; gęściej ustawiaj punkty na łukach. Turn Blend wygładza jedynie kierunek. Po wyjściu z podglądu sprawdź Progress i kliknij Apply authored pose.
5. Dodaj kamerę Cinemachine Follow/Tracking i wskaż CameraAnchor, ustaw kadr i osobny klip kamerowy w Timeline. Nagrywaj przez lib-cinematic. Materiały, oświetlenie i pasywne efekty artystyczne pozostają w innych bibliotekach. Nie jest to symulator ruchu ani systemów operacyjnych.

Windows: `& $UnityExe -batchmode -quit -projectPath $ProjectPath -executeMethod MatPom.Vehicles.Editor.VehicleDemoBuilder.GenerateDemo -logFile $LogPath`. Do generated folderu nie kopiuj surowych danych ani assetów bez potwierdzonych praw.
