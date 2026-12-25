# Life Size / Driveway: настройка в Unity 2022.3 LTS

Скрипты этой сцены лежат в папке `LifeSize`, скопируйте её в `Assets/Scripts/`.
Скрипты первой сцены не менялись. Из них здесь используются: `PanelToggle`, `SceneLoader`,
`AnimationToggle`, `EmissionToggle`, `ObjectsToggle`, `RandomColor`.

## 1. Что делает каждый скрипт

| Скрипт | Где висит | Зачем |
|---|---|---|
| `SingleModelPlacer` | сцена (`Controllers`) | ставит одну модель, Clear() убирает её и сбрасывает состояние |
| `PlaneSwitch` | сцена | включает и выключает AR-плоскости (поиск и показ) |
| `ModelCommands` | сцена | мост от кнопок к модели, появившейся во время игры |
| `AppQuit` | сцена | кнопка Exit |
| `LifeSizeModel` | корень префаба | два события: действие и следующая раскраска |
| `AnnotationPoint` | пустой объект на модели | показывает подпись по взгляду и расстоянию |
| `LookAtCamera` | на подписи | подпись всегда лицом к игроку |
| `PaletteSwitcher` | префаб (бонус) | переключает готовые раскраски |

## 2. Сцена

- Как и в первой сцене: на XR Origin или камере `AR Gesture Interactor`, на сцене `EventSystem`,
  на `AR Placement Interactable` включён **Exclude UI Touches**, поле **Placement Prefab** пустое.
- **Physics Raycaster на камеру не добавляйте.** В этой сцене он не нужен, а в первой он мешал постановке.
- Объект `Controllers` с компонентами `SingleModelPlacer`, `PlaneSwitch`, `ModelCommands`,
  `PanelToggle`, `SceneLoader`, `AppQuit`. Заполните поля (ссылки на `AR Placement Interactable`,
  `AR Plane Manager`, `SingleModelPlacer`, панель со списком).
- Стартовое состояние: панель списка **выключена**, плоскости включены.

## 3. Префаб модели

```
Monika (root, scale 1,1,1 = натуральный размер)
├── Visual                    <- меш
├── Annotation_Head           <- пустой объект + AnnotationPoint
│   └── Label                 <- World Space Canvas с текстом + LookAtCamera
└── Annotation_Engine ...
```

Компоненты корня:
1. Один `BoxCollider` по размеру модели (на корне или на меше).
2. `AR Selection Interactable` (Exclude UI Touches включить).
3. `AR Rotation Interactable` (Exclude UI Touches включить).
4. `LifeSizeModel`.
5. Скрипт действия (по модели) и, если нужны раскраски, `PaletteSwitcher`.

**Не добавляйте** `AR Translation Interactable` и `AR Scale Interactable`: без них модель нельзя
двигать и масштабировать после постановки. Поворот работает после тапа по модели: коснитесь её,
затем проведите пальцем по горизонтали или поверните двумя пальцами.

### События префаба

| Источник | Событие | Что вызвать |
|---|---|---|
| AR Selection Interactable | Select Entered | `LifeSizeModel.PerformAction` (реакция на касание) |
| LifeSizeModel | On Action | см. таблицу ниже |
| LifeSizeModel | On Next Variant | `PaletteSwitcher.Next` |

| Модель | On Action |
|---|---|
| Monika | `AnimationToggle.Toggle` |
| Chandelier | `EmissionToggle.Toggle` |
| Spaceship | `ObjectsToggle.Toggle` |
| Decal | `RandomColor.Apply` |

Цель каждого вызова должна быть компонентом **этого же префаба**, а не другого.

### Аннотации

1. Пустой объект в нужной точке модели, на нём `AnnotationPoint`.
2. Внутри него дочерний объект `Label`: World Space Canvas с текстом (TextMeshPro) и `LookAtCamera`.
   Размер Canvas подбирайте под метры: например, scale `0.002` и ширина 400.
3. В `AnnotationPoint` перетащите `Label` в поле **Content**. Сам скрипт **не вешайте** на `Label`.
4. **Max Distance** в метрах, **View Angle** это половина конуса взгляда в градусах.
   В Scene View при выборе объекта видна сфера дистанции.

### Палитры (бонус)

В `PaletteSwitcher` заполните **Slots** (Renderer и номер материала) и **Palettes**:
для каждой палитры название и материалы по порядку слотов. Палитра 0 применится при появлении модели,
поэтому сделайте её исходным видом.

## 4. UI

| Кнопка | On Click |
|---|---|
| AddItemButton | `PanelToggle.Toggle` |
| Кнопка модели (4 шт.) | `SingleModelPlacer.Choose` (аргумент: префаб из Project), затем `PanelToggle.Hide` |
| Action | `ModelCommands.PerformAction` |
| Palette | `ModelCommands.NextVariant` |
| Reset | `SingleModelPlacer.Clear` |
| Switch | `SceneLoader.Load` (имя сцены, она должна быть в Build Settings) |
| Exit | `AppQuit.Quit` |

## 5. События между объектами

| Источник | Событие | Что вызвать |
|---|---|---|
| ARPlacementInteractable | Object Placed | `SingleModelPlacer.HandleObjectPlaced` (раздел **Dynamic**) |
| SingleModelPlacer | On Model Placed | `PlaneSwitch.Disable`, AddItemButton `SetActive(false)`, `PanelToggle.Hide` |
| SingleModelPlacer | On Model Removed | `PlaneSwitch.Enable`, AddItemButton `SetActive(true)` |

On Placing Started можно не заполнять: плоскости и так включены.

## 6. Почему сделано так

- **Placement включается только после выбора модели** и выключается после тапа. Иначе каждый тап ставил бы объект.
- **Одна модель:** `Choose` игнорируется, пока модель стоит, а AddItemButton скрыт.
- **Фиксация:** у префаба нет Translation и Scale. Модель можно только повернуть.
- **Reset** работает и тогда, когда модель выбрали, но ещё не поставили: он отменяет постановку.
- **Подпись по взгляду:** угол между направлением камеры и направлением на точку плюс расстояние.
  У `AnnotationPoint` есть запас (гистерезис), чтобы подпись не мигала на границе.

## 7. Проверка на устройстве

1. Выбрать модель в списке, тапнуть по плоскости: модель встала, список и кнопка + скрылись, плоскости пропали.
2. Тап по модели и поворот: поворачивается, не двигается и не масштабируется.
3. Подойти к аннотированной точке ближе Max Distance и посмотреть на неё: подпись появилась.
   Отвернуться или отойти: пропала.
4. Reset: модель исчезла, плоскости снова видны, кнопка + вернулась, можно выбрать любую модель.
5. Switch переключает сцену, Exit закрывает приложение.

## 8. Если что-то не так

- **Модель пропала после того, как плоскости выключились.** `PlaneSwitch` отключает `ARPlaneManager`.
  Модель лежит под якорем, а не под плоскостью, и пропадать не должна. Если всё-таки пропадает,
  замените в событии `PlaneSwitch.Disable` на `PlaneVisibility.Hide` из первой сцены: она прячет
  только вид плоскостей и не трогает трекинг.
- **Подпись не появляется.** Проверьте, что камера игрока помечена тегом `MainCamera` (или назначьте
  её в поле View Camera), что в Content назначен дочерний объект и Max Distance не слишком мал.
- **Ничего не ставится.** Те же причины, что в первой сцене: пустой аргумент у `Choose`,
  не подключён `Object Placed`, нет `AR Gesture Interactor`, плоскости ещё не найдены.
