# PALATA 13 — мобильные скрипты

Скрипты рассчитаны на Unity 2022.3 LTS и стандартный Unity UI.

## Подключение в сцене
1. На Player добавьте CharacterController и FirstPersonController.
2. Создайте UI Canvas в режиме Screen Space - Overlay.
3. Для левого джойстика создайте фон и ручку, добавьте MobileJoystick и назначьте ссылки.
4. На правую прозрачную область Canvas добавьте MobileLookArea; назначьте её в FirstPersonController.
5. На кнопку «БЕГ» назначьте Pointer Down/Up через отдельный UI EventTrigger либо вызовы SetRunning(true/false). Аналогично для приседания.
6. На фонарик добавьте Light и FlashlightBattery; кнопке назначьте Toggle.
7. Добавьте MobileInputFrameReset на объект UI; кнопки вызывают PressInteract и PressFlashlight.
8. Для взаимодействия добавьте PlayerInteractor на Player и назначьте камеру.
9. Для двери добавьте SimpleDoor на объект двери с Collider; для записки — ReadableNote и UI-панель чтения.
10. Добавьте AdaptiveMobileQuality на объект сцены.

## Важно
Это базовые игровые компоненты, а не готовая сцена с настроенным HUD. Кнопки удержания бега/приседания требуют связки Pointer Down/Up. Параметры качества нужно проверить на реальных устройствах.