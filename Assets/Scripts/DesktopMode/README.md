# Desktop Mode: настройка в Unity 2022.3 LTS

Расчёт на **XR Interaction Toolkit 2.5.x/2.6.x** и **AR Foundation 5.x**.
В XRI 3.x `ARPlacementInteractable` помечен устаревшим, там эта схема не подойдёт без переделки.

Скопируйте папку `DesktopMode` в `Assets/Scripts/`.

## 1. Сцена

- **AR Gesture Interactor** на XR Origin. Без него не работают ни постановка, ни жесты.
- **Main Camera**: добавить **Physics Raycaster**.
- В сцене есть **EventSystem**. Если на телефоне тап по модели в осмотре срабатывает через раз,
  увеличьте **Drag Threshold** до 20-30: иначе дрожание пальца считается свайпом.
- **ExamineTarget** отодвиньте от камеры так, чтобы самая крупная модель помещалась в кадр.
- На `AR Placement Interactable` включить **Exclude UI Touches**.
- Создать пустой объект `Controllers` и повесить на него `ModelRegistry`, `ModelPlacer`,
  `ModelSelection`, `ModelExaminer`, `PlaneVisibility`, `PanelToggle`, `SceneLoader`.
  Заполнить их ссылки (поля Inspector).
- `Placement Prefab` оставить пустым: его задаёт `ModelPlacer`.

## 2. Префаб каждой модели

```
Monika (root, scale 1,1,1)   <- все скрипты и BoxCollider здесь
└── Visual                   <- меш; базовый размер задаётся здесь
```

Корень со scale 1 означает "базовый размер". Поэтому пределы 0.5-2.0 задаются прямо в Inspector.

Компоненты корня, в этом порядке:

1. `BoxCollider` по размеру модели (один, только на корне).
2. `Model Select Interactable` (наш наследник `AR Selection Interactable`).
3. `AR Translation Interactable`.
4. `AR Scale Interactable`: Min Scale **0.5**, Max Scale **2**, Elastic Ratio Limit **0**.
5. `AR Rotation Interactable` (по желанию).
6. `PlacedModel`, `ModelGestures`, `ExamineManipulator`.
7. Скрипт действия.

У всех AR-компонентов включить **Exclude UI Touches**.
В `ModelGestures` перетащить компоненты 2-5, Selection первым.

События префаба:

| Событие | Что вызвать |
|---|---|
| ModelSelectInteractable → Select Entered | `PlacedModel.NotifySelected` |
| ModelSelectInteractable → Select Exited | `PlacedModel.NotifyDeselected` |

| Префаб | Id | PlacedModel → On Action | Заметка |
|---|---|---|---|
| Monika | Monika | `AnimationToggle.Toggle` | у Animator выключить Apply Root Motion |
| Chandelier | Chandelier | `EmissionToggle.Toggle` | указать только лампочки |
| Spaceship | Spaceship | `ObjectsToggle.Toggle` | указать VFX-объекты |
| Decal | Decal | `RandomColor.Apply` | указать Renderer |

Если Decal у вас сделан через URP **Decal Projector**, у него нет `Renderer`:
цвет нужно менять в копии `projector.material`, и `RandomColor` надо доработать.

## 3. UI

Стартовое состояние: панель списка, кнопка Examine и объект ExamineButtons **выключены**.

| Кнопка | On Click |
|---|---|
| AddItemButton | `PanelToggle.Toggle` |
| MonikaButton и остальные три | `ModelPlacer.Choose` (аргумент: свой префаб), затем `PanelToggle.Hide` |
| Examine | `ModelExaminer.Enter` |
| Action | `ModelExaminer.PerformAction` |
| Delete | `ModelExaminer.Delete` |
| Driveway | `SceneLoader.Load` (строка `Driveway`) |

На каждую из четырёх кнопок моделей добавить `ModelButton` (свой Id и ссылка на `ModelRegistry`).

## 4. События между объектами

| Источник | Событие | Что вызвать |
|---|---|---|
| ARPlacementInteractable | Object Placed | `ModelPlacer.HandleObjectPlaced` (раздел **Dynamic**) |
| ModelPlacer | On Placing Started | `PlaneVisibility.Show` |
| ModelPlacer | On Placing Ended | `PlaneVisibility.Hide` |
| ModelSelection | On Selected | Examine `SetActive(true)`, `PlaneVisibility.Show` |
| ModelSelection | On Deselected | Examine `SetActive(false)`, `PlaneVisibility.Hide` |
| ModelExaminer | On Entered | ExamineButtons `SetActive(true)`, AddItemButton `SetActive(false)`, `PanelToggle.Hide`, `ModelPlacer.Cancel`, `PlaneVisibility.Hide` |
| ModelExaminer | On Exited | ExamineButtons `SetActive(false)`, AddItemButton `SetActive(true)` |
| ModelRegistry | On Became Empty | `PlaneVisibility.Show` |

## 5. Почему сделано так

- **Registry отдельно.** Запрет дубликатов, кнопки и режим осмотра смотрят в один список,
  и их не нужно синхронизировать между собой.
- **Placement выключен по умолчанию.** Иначе каждый тап по плоскости ставил бы новый объект.
- **В осмотре AR-жесты выключены.** Иначе Translation пытался бы тащить модель, висящую перед камерой.
  Свайп и тап обрабатывает `ExamineManipulator` через обычный EventSystem.
- **События вместо прямых ссылок.** `ModelSelection` не знает о кнопках, а `PlaneVisibility`
  не знает о моделях. UI можно менять, не трогая код.
- **Часть связей в коде** (`registry.Added += ...`): модели появляются во время игры,
  и в Inspector их заранее не подключить.

## 6. Проверка на устройстве

1. Поставить модель: кнопка Examine не видна, её кнопка в списке неактивна.
2. Тап по модели: появилась Examine. Тап мимо: исчезла.
3. Выбранную (после тапа) модель можно двигать и масштабировать, масштаб упирается в 0.5x и 2x.
4. Examine: модель по центру кадра, свайп крутит, Action работает.
5. Тап по модели: вернулась на место с прежними размером и поворотом.
6. Delete: модель исчезла, её кнопка снова активна.
7. Тап по кнопке UI не ставит модель под ней.

Если Unity предупреждает, что коллайдер уже зарегистрирован другим Interactable,
проверьте, что `Model Select Interactable` стоит выше остальных AR-компонентов.

Если тап по плоскости не ставит модель, проверьте префаб плоскости: его `MeshCollider` может
восприниматься как "тап по объекту". Попробуйте убрать коллайдер: постановка идёт через AR Raycast.
