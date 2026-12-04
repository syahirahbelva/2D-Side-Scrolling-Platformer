# Sistem Scoring Leaderboard

## Cara Kerja

### 1. **Bermain Game**
- Pemain bermain di MainGameForm
- Score akan bertambah saat:
  - Mengumpulkan Coin: +10 poin
  - Membunuh Enemy (Stomp): +200 poin

### 2. **Game Over**
Ketika pemain kalah (nyawa habis), layar akan menampilkan:
```
GAME OVER
Tekan [R] untuk Restart  |  [ESC] ke Menu
```

### 3. **Menyimpan Score**
- Tekan **[ESC]** saat Game Over
- Muncul dialog untuk input nama pemain
- Masukkan nama dan klik **SUBMIT**
- Score akan tersimpan ke file `highscores.json`

### 4. **Melihat Leaderboard**
- Di menu utama, klik tombol **LEADERBOARD**
- Akan menampilkan halaman "HALL OF FAME"
- Menampilkan top 5 pemain dengan score tertinggi

## File yang Terlibat

### Services
- **ScoreManager.cs** - Mengelola penyimpanan dan pembacaan score
  - `SaveScore(playerName, score)` - Simpan score baru
  - `LoadScores()` - Load semua score dari file

### UI
- **HighScoreForm.cs** - Form untuk menampilkan leaderboard
- **PlayerNameInputForm.cs** - Form untuk input nama pemain
- **MainGameForm.cs** - Form game utama (diupdate untuk save score)
- **MenuFormSyahira.cs** - Menu utama (tombol Leaderboard)

## Data Storage
Score disimpan dalam format JSON di:
```
Asset/highscores.json
```

Format:
```json
[
  {
	"PlayerName": "NINJA_MASTER",
	"Score": 95500,
	"Date": "27/11/2026"
  },
  ...
]
```

## Features
✅ Save score otomatis dengan nama pemain custom
✅ Top 5 leaderboard dengan sorting otomatis
✅ Tanggal bermain tersimpan
✅ Medal display (🥇🥈🥉) untuk top 3
✅ Styling sesuai tema game
✅ Default scores jika file kosong
