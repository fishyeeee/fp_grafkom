# The Midnight Apothecary

Scene 3D interaktif Unity (URP): toko ramuan yang tampak biasa di siang hari, lalu berubah menjadi toko sihir saat malam tiba. Player menjelajah secara first-person, meracik ramuan, dan mengaktifkan artefak.

Final Project Kelompok, [NAMA MATA KULIAH], [KELAS], [SEMESTER/TAHUN].

## Identitas Kelompok

Kelompok: [NOMOR/NAMA]

| Nama | NRP | Kontribusi |
|---|---|---|
| [Nama 1] | [NRP] | [misal: modeling Blender, texturing, material PBR, penataan scene] |
| [Nama 2] | [NRP] | [misal: lighting, post-processing, optimasi dan evaluasi performa] |
| [Nama 3] | [NRP] | [misal: player, interaksi, Shader Graph, VFX, build] |

## Tautan

- Build (Windows): [LINK UNDUH]
- Video demo: [LINK VIDEO]
- Repository: [LINK GITHUB]

## Konsep dan Tema

[Jelaskan 1 sampai 2 paragraf: toko ramuan di siang hari terasa hangat dan natural; saat malam, toko berubah magis dengan kristal, rune, dan ramuan bercahaya. Gaya visual: stylized semi-realistic.]

## Kontrol

| Tombol | Fungsi |
|---|---|
| W A S D | Berjalan |
| Mouse | Melihat sekitar |
| Shift | Berlari |
| E | Interaksi dengan objek yang ditatap |
| L | Ganti siang/malam (cepat) |
| 1, 2, 3 | Sudut kamera sinematik |
| 0 | Kembali ke kamera player |
| H | Tampil/sembunyi bantuan |
| P | Tampil/sembunyi info FPS |
| B | Benchmark 30 detik |
| Esc | Lepas kursor |

## Versi Unity dan Cara Menjalankan Proyek

- Unity: [VERSI PERSIS, misal 6000.0.xx]
- Render pipeline: Universal Render Pipeline (URP)
- Blender: [VERSI]

Menjalankan proyek:
1. Clone repo (pastikan Git LFS terpasang: `git lfs install`).
2. Buka folder dengan Unity Hub memakai versi di atas.
3. Buka scene `Assets/Scenes/Apothecary_Main.unity` lalu tekan Play.

Menjalankan build: unduh dari tautan, ekstrak, jalankan `[NAMA].exe`.

## Penjelasan Teknis

### Scene dan Pemodelan
[Zona: area masuk dan kasir, rak ramuan, area meracik, sudut artefak. Sebutkan model buatan sendiri di Blender: botol, kuali, meja, rak, kristal, buku, lilin. Sebutkan aset eksternal dan perannya.]

### Material dan Texturing
[Texture buatan sendiri: label ramuan, rune, sampul buku. PBR eksternal: kayu, batu, logam. Map yang dipakai dan pengaturan Smoothness/Metallic/Normal. Tiling dan skala.]

### Lighting
- Suasana: [Day: hangat natural. Night: misterius magis.]
- Hierarki: main (Sun/Moon), support (point light interior), accent (spot ke meja meracik, light kristal dan kuali, lilin).
- Baked vs real-time: ambient/indirect netral redup di-bake untuk objek statis (kontak dan kedalaman); cahaya utama dan efek sihir real-time karena harus berubah saat runtime. Lightmap tidak berubah saat mode ganti, sehingga bake sengaja dibuat netral dan redup.
- Dua kondisi: `LightingModeManager` menukar intensitas Sun/Moon, lampu pendukung, ambient, fog, skybox, bobot Volume, dan objek khusus siang/malam.

### Shader Graph
| Shader | Fungsi | Parameter exposed |
|---|---|---|
| SG_PotionLiquid | Cairan bergelombang dengan fresnel dan emission | LiquidColor, Glow, WaveSpeed, WaveHeight, NoiseScale, RimPower, FillAmount |
| SG_GlowCrystal | Emission pulse kristal | CrystalColor, PulseSpeed, Intensity, FresnelPower, Active |
| SG_RuneDissolve | Rune muncul dengan dissolve | RuneColor, EdgeColor, Dissolve, EdgeWidth, NoiseScale |

### VFX
| Efek | Jenis | Terhubung ke |
|---|---|---|
| Asap kuali | Ambient | Kuali |
| Debu sihir | Ambient (malam) | Mode malam |
| Api lilin | Ambient | Interaksi lilin |
| Burst ramuan jadi | Event | Interaksi meracik |
| Burst artefak | Event | Interaksi artefak |

### Interaksi
| Interaksi | Script | Efek |
|---|---|---|
| Tuas siang/malam | LightingSwitchLever | Ganti kondisi lighting |
| Lilin | CandleToggle | Nyalakan/matikan lampu dan api |
| Meracik ramuan | IngredientPickup, CauldronBrew | Warna shader berubah + burst |
| Artefak kristal | ArtifactActivator | Shader kristal dan rune + burst |
| Buku mantra | SpellBook | Tampil informasi |

### Post-processing dan Kamera
[Global Volume Day dan Night: Tonemapping ACES, Color Adjustments, Bloom, Vignette, SSAO (Renderer Feature), DoF bila dipakai. Sudut kamera sinematik 1 sampai 3.]

## Optimasi dan Evaluasi Performa

Target: [perangkat] pada [resolusi], [FPS target].

| Metrik | Sebelum | Sesudah |
|---|---|---|
| Avg FPS | | |
| Avg frame time (ms) | | |
| 1% low FPS | | |
| Batches | | |
| SetPass calls | | |
| Triangles | | |

Tindakan optimasi: [daftar minimal 4, lihat `docs/03_PERFORMANCE_LOG.md`].

## Screenshot

![Siang](docs/screenshots/day.png)
![Malam](docs/screenshots/night.png)
![Shader Graph](docs/screenshots/shadergraph.png)
![Profiler](docs/screenshots/profiler_after.png)

## Sumber dan Lisensi Aset

Lihat [CREDITS.md](CREDITS.md).
