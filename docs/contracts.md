# Kontrakty

- RouteSampler.TrySample(points, progress, turnBlend, out sample): punkty świata, postęp 0–1 ograniczany do zakresu, promień wygładzenia kierunku w metrach; zwraca pozycję, kierunek, długość i przebytą odległość. Odrzuca NaN, infinity, mniej niż dwa punkty, powtórzone punkty i ujemny turnBlend. Długość jest sumą odcinków, nie czasem. Pozycja pozostaje na łamanej; wygładzanie dotyczy tylko kierunku.
- VehicleChoreography: points w lokalnej ramie trasy, visualRoot jako osobny potomek, progress i turnBlend. WheelVisual ma pivot (unikalny potomek visualRoot), radius w jednostkach świata, localAxis i restLocalEuler. TryApplyPose waliduje wszystkie powiązania przed modyfikacją. Absolutny kąt obrotu z odległości, bez integracji po czasie. Przy nieprawidłowym wiązaniu zwraca false.
- VehicleDemoBuilder.CreateDemoAsset zapisuje własny prefab, materiały i Drive.anim w nowym folderze Assets/GeneratedVehicles/GUID. Brak nadpisywania. GenerateDemo i PlaceDemo są wejściami menu. Podczas Play Mode generator odmawia pracy.

CameraAnchor jest dzieckiem modelu, przeznaczonym do wskazania kamerze; biblioteka nie steruje kamerą, drogą ani obiektami zewnętrznymi. Nie jest modelem kinematycznym rzeczywistego pojazdu ani sterownikiem. Brak wniosków o dynamice, kolizjach lub systemach uzbrojenia.
