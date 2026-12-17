Game ini dibuat untuk ucp 3 dari mata kuliah serious game 

game yang akan dibuat mengambil konsep seperti game subwaysurf/temple run yang disebut endless run

Game yang dibuat harus menerapkan semua konsep yang sudah dipelajari selama kuliah, yaitu:
a. Player input
b. Trigger/collider
c. Manipulasi object – instantiate dan destroy
d. Manipulasi object – perpindahan dan perubahan
e. Physics
f. Audio
g. Coroutine
h. User Interface
i. Scene flow
j. Data Persistence
Khusus poin d (Perpindahan dan Perubahan object) dan e (Physics), kelompok bisa
memilih salah satu

A. Gameplay utama
| Elemen | Mekanisme |
| -------- | -------- |
| Player | Berlari secara otomatis |
| Lane	3 jalur | kiri, tengah, kanan |
| Movement | Berpindah lane menggunakan input |
| Kamera | Mengikuti player dari belakang |
| Score | Bertambah seiring jarak/waktu |
| Coin | Menambah score ketika dikumpulkan |
| Obstacle | Menyebabkan game over jika tertabrak |
|Game Over| Menampilkan score akhir dan pilihan restart/menu |

B. Chase Mechanic

game dibuat dengan sistem bernama Guard Pursuit System.

NORMAL
   |
   | Menabrak pembatas
   v
GUARD VISIBLE
   |
   |-- Menabrak pembatas lagi sebelum 3 detik
   |       |
   |       v
   |    CAUGHT
   |
   |-- Tidak menabrak pembatas selama 3 detik
           |
           v
        RESET

Angka 3 detik ini hanya nilai awal untuk prototipe. Nanti bisa disesuaikan setelah gameplay diuji.

C. Arsitektur scene Unity

01 — MainMenu
- Input nama pemain.
- Tombol Play.
- Leaderboard di kanan atas.
- Validasi nama pemain.

02 — Gameplay
- Player dan kamera.
- Track Generator.
- Coin dan obstacle.
- Guard Pursuit System.
- Score dan Pause.
- Game Over.

03 — Score
- Nama pemain.
- Final score.
- Leaderboard.
- Tombol Play Again.
- Tombol Main Menu.

Alur scene:
```text
  MAIN MENU
                 |
           Input Player Name
                 |
                PLAY
                 |
                 v
              GAMEPLAY
                 |
        Collision / Guard Caught
                 |
              GAME OVER
                 |
                 v
           SCORE SCENE
              /     \
             /       \
        PLAY AGAIN   MAIN MENU
            |           |
            v           v
         GAMEPLAY    MAIN MENU
```
Aturan data antarscene

| Data | Ketika Play Again |
| -------- | -------- |
| Nama | pemain	Tetap |
| Current Score | Reset ke 0 |
| Coin terkumpul | Reset |
| Guard State | Reset ke Normal |
| Posisi player | Reset |
| Leaderboard | Tetap tersimpan |
| High Score | Tetap tersimpan |

Arsitektur folder
```text
Assets/
│
├── Art/
│   ├── Characters/
│   ├── Environment/
│   ├── Obstacles/
│   ├── Coins/
│   └── UI/
│
├── Audio/
│   ├── Music/
│   └── SFX/
│
├── Materials/
│
├── Prefabs/
│   ├── Player/
│   ├── Guard/
│   ├── TrackSegments/
│   ├── Obstacles/
│   ├── Coins/
│   └── UI/
│
├── Scenes/
│   ├── MainMenu.unity
│   ├── Gameplay.unity
│   └── Score.unity
│
├── Scripts/
│   ├── Core/
│   │   ├── GameSessionManager.cs
│   │   └── SceneController.cs
│   │
│   ├── Player/
│   │   ├── PlayerController.cs
│   │   └── PlayerCollision.cs
│   │
│   ├── Environment/
│   │   ├── TrackGenerator.cs
│   │   └── TrackSegment.cs
│   │
│   ├── Gameplay/
│   │   ├── GameManager.cs
│   │   ├── ScoreManager.cs
│   │   ├── CoinController.cs
│   │   └── GuardController.cs
│   │
│   ├── UI/
│   │   ├── MainMenuUI.cs
│   │   ├── GameplayUI.cs
│   │   └── ScoreUI.cs
│   │
│   └── Data/
│       └── LeaderboardManager.cs
│
└── Settings/
```
