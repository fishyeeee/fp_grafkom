# Video Demo dan Checklist Pengumpulan

## Skrip video 3 sampai 5 menit (target sekitar 4 menit)

Rekam dari build, bukan Editor. Resolusi 1080p, rekam layar dengan OBS atau Xbox Game Bar (Win+G). Narasi singkat langsung atau voice over.

| Waktu | Isi | Yang diperlihatkan |
|---|---|---|
| 0:00 sampai 0:20 | Pembukaan | Judul, nama kelompok, anggota, konsep singkat satu kalimat |
| 0:20 sampai 1:00 | Eksplorasi | Berjalan dari pintu masuk ke seluruh zona. Tunjukkan panel kontrol, collider (tidak tembus dinding), komposisi |
| 1:00 sampai 2:15 | Interaksi | Nyalakan lilin, ambil bahan dan racik ramuan (warna cairan berubah + burst), aktifkan artefak, buka buku mantra, tuas siang/malam |
| 2:15 sampai 3:00 | Dua kondisi lighting | Transisi siang ke malam di titik yang sama, tunjukkan perbedaan suasana, bayangan, lilin, kristal |
| 3:00 sampai 3:30 | Shader dan VFX | Tampilkan Shader Graph (3 graph), ubah parameter di material live, tunjukkan partikel ambient dan burst |
| 3:30 sampai 4:15 | Material, post-processing, kamera | Close-up kayu, logam, kaca, tekan 1 2 3 untuk sudut kamera sinematik, jelaskan Bloom dan Color Adjustments |
| 4:15 sampai 4:50 | Optimasi | Tampilkan tabel sebelum/sesudah, Stats dan Profiler, sebutkan 4 tindakan |
| 4:50 sampai 5:00 | Penutup | Kontribusi tiap anggota, link repo |

Tips: jangan melebihi 5:00. Siapkan urutan di atas dengan berlatih sekali sebelum merekam. Pastikan audio jelas.

## Cara mengunggah video

1. YouTube: pilih **Unlisted** (bukan Private). Atau Google Drive: Share > General access > **Anyone with the link** > Viewer.
2. Buka link di jendela **incognito** dan pastikan bisa diputar tanpa login, tanpa password, tanpa meminta izin akses.

## Checklist repo GitHub

- [ ] Repo berisi `Assets`, `Packages`, `ProjectSettings`, dan semua file `.meta`
- [ ] Tidak ada `Library`, `Temp`, `Logs`, `Obj`, `Build`
- [ ] README lengkap (identitas, kontribusi, konsep, kontrol, versi Unity, penjelasan teknis, performa, sumber dan lisensi aset)
- [ ] Link build ada di README
- [ ] `CREDITS.md` memuat semua aset eksternal dengan sumber dan lisensi
- [ ] Screenshot ada di `docs/screenshots`
- [ ] Repo bisa di-clone dan dibuka di Unity versi yang tertulis tanpa error (uji di komputer anggota lain)
- [ ] Repo public atau dosen/asisten sudah diberi akses

## Checklist build

- [ ] Build Windows berjalan di komputer lain (bukan hanya komputer pembuat)
- [ ] Zip diunggah, link bisa diunduh tanpa login (uji incognito)
- [ ] Ukuran file wajar, petunjuk menjalankan ada di README

## Checklist isi tugas (sesuai ketentuan)

- [ ] Kelompok maksimal 3 orang, kontribusi jelas
- [ ] Unity URP
- [ ] Model Blender buatan sendiri + aset eksternal berlisensi
- [ ] Texture buatan sendiri + PBR eksternal (Base Color, Normal, Metallic, Smoothness)
- [ ] UV, tiling, skala texture konsisten
- [ ] Directional + Point/Spot, hierarki main, support, accent
- [ ] Baked atau mixed lighting dijelaskan, dua kondisi lighting bisa diganti saat runtime
- [ ] Player first-person dengan collider
- [ ] Minimal 3 interaksi, petunjuk kontrol dan indikator interaksi
- [ ] Minimal 2 custom shader Shader Graph dengan parameter exposed
- [ ] Minimal 2 particle (1 ambient, 1 burst), minimal 1 terhubung interaksi
- [ ] Global Volume: Tonemapping, Color Adjustments, Bloom (+ AO, DoF bila mendukung)
- [ ] Sudut kamera menarik, hasil akhir terbaca
- [ ] Target perangkat dan FPS ditentukan
- [ ] Stats dan Profiler dipakai, minimal 4 optimasi, perbandingan sebelum/sesudah
- [ ] Video 3 sampai 5 menit, link bisa dibuka tanpa login
- [ ] Screenshot: scene terbaik, Shader Graph, bukti profiling
- [ ] Semua anggota siap presentasi dan demo langsung

## Isi pengumpulan Moodle

```
Kelompok      : [nomor/nama kelompok]
Anggota       : 1. [Nama] ([NRP])
                2. [Nama] ([NRP])
                3. [Nama] ([NRP])
GitHub        : [link]
Build         : [link]
Video demo    : [link]
```
