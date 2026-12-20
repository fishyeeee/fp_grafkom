# Log Performa Sebelum dan Sesudah Optimasi

## Kondisi pengukuran (harus sama untuk semua pengukuran)

| Item | Nilai |
|---|---|
| Perangkat (CPU / GPU / RAM) | [ISI] |
| Sistem operasi | [ISI] |
| Versi Unity | [ISI] |
| Jenis pengukuran | Build Windows (bukan Editor) |
| Resolusi | 1920 x 1080 |
| Quality Level | [ISI] |
| VSync | Off saat benchmark (otomatis oleh PerfOverlay) |
| Posisi kamera | Cam_01 (tombol B memindahkan otomatis) |
| Mode pencahayaan | [Siang / Malam] |
| Durasi benchmark | 30 detik |
| Target | [misal 60 FPS stabil di 1080p] |

Cara mengukur: set `PerfOverlay > Run Label`, build, jalankan, tekan B. Salin baris hasil dari `benchmark_results.txt`.

## Ringkasan hasil

| Metrik | Sebelum | Sesudah | Perubahan |
|---|---|---|---|
| Avg FPS | | | |
| Avg frame time (ms) | | | |
| 1% low FPS | | | |
| Worst frame (ms) | | | |
| Batches | | | |
| SetPass calls | | | |
| Triangles (Stats) | | | |
| Vertices (Stats) | | | |
| Shadow casters | | | |
| CPU main thread (ms, Profiler) | | | |
| GPU (ms, Profiler) | | | |

## Daftar tindakan optimasi

| No | Tindakan | Alasan | Dampak performa | Dampak visual |
|---|---|---|---|---|
| 1 | Texture atlas label + reuse material | Mengurangi SetPass | [ISI] | Tidak ada |
| 2 | Static Batching + GPU Instancing botol | Mengurangi draw call | [ISI] | Tidak ada |
| 3 | LOD Group pada kuali dan kristal | Mengurangi tris saat jauh | [ISI] | Nyaris tidak terlihat |
| 4 | Kurangi shadow distance dan matikan shadow lilin | Mengurangi shadow casters | [ISI] | Bayangan jauh hilang |
| 5 | [ISI tambahan] | | | |

Catatan: ukur setelah setiap tindakan bila ingin menunjukkan kontribusi masing-masing. Jika hanya sebelum dan sesudah keseluruhan, tetap jelaskan tindakan satu per satu.

## Bukti (screenshot)

- Stats sebelum: `docs/screenshots/stats_before.png`
- Stats sesudah: `docs/screenshots/stats_after.png`
- Profiler sebelum: `docs/screenshots/profiler_before.png`
- Profiler sesudah: `docs/screenshots/profiler_after.png`
- Perbandingan visual sebelum dan sesudah (posisi kamera sama): `docs/screenshots/visual_before.png`, `docs/screenshots/visual_after.png`

## Baris mentah dari benchmark_results.txt

```
[tempel di sini]
```
