# Panduan Langkah demi Langkah: The Midnight Apothecary

Panduan ini dipakai bersama starter kit di repo ini. Ikuti urutannya. Tanda [A], [B], [C] menunjukkan anggota yang disarankan mengerjakan.

Pembagian peran yang disarankan:
- A: Modeling Blender, UV, texturing, material PBR, penataan objek.
- B: Lighting, post-processing, optimasi, benchmark, bagian performa di README.
- C: Player, interaksi, Shader Graph, VFX, build.

Setiap anggota tetap harus bisa menjelaskan bagian anggota lain secara garis besar saat presentasi.

---

## Tahap 0. Persiapan (semua)

1. Install Unity 6 LTS (6000.0.x) dengan modul Windows Build Support. Unity 2022.3 LTS juga bisa. Semua anggota wajib memakai versi yang sama persis. Catat versinya untuk README.
2. Install Blender 4.x. Siapkan Krita atau GIMP untuk texture buatan sendiri.
3. Buat repo GitHub (private dulu), tambahkan semua anggota sebagai collaborator.
4. Salin isi starter kit ini ke root repo. Pastikan ada `.gitignore` dan `.gitattributes`.
5. Install Git LFS: `git lfs install`. Catatan: kuota gratis LFS GitHub sekitar 1 GB. Jangan commit file .blend besar dan texture mentah 4K yang tidak dipakai. Simpan master .blend di Google Drive kelompok bila perlu.
6. Satu orang membuat project Unity: template `Universal 3D` (URP), simpan di root repo yang sama, lalu commit. Anggota lain clone setelah itu.
7. Salin folder `Assets/Scripts` dan `Assets/Editor` dari starter ke project. Tunggu kompilasi selesai. Bila ada error merah, baca pesan dan cek versi Unity. Script memakai namespace `Apothecary`.
8. Jalankan menu **Apothecary > 1. Create Folder Structure**.
9. Aturan kerja Git: satu branch per anggota, jangan dua orang mengedit scene yang sama bersamaan. Pecah menjadi beberapa scene kerja (`Env_A`, `Lighting_B`) lalu gabungkan sebagai prefab ke scene utama `Apothecary_Main`. Aturan emas: sebelum mengedit `Apothecary_Main.unity`, kabari grup.
10. Buka `Edit > Project Settings > Editor`: Asset Serialization = Force Text, Version Control = Visible Meta Files (biasanya sudah default).

Checklist tahap 0: repo siap, semua bisa membuka project, menu Apothecary muncul, tidak ada error kompilasi.

---

## Tahap 1. Konsep dan Blockout [A + B]

1. Tentukan ruangan utama sekitar 8 x 6 m, tinggi 3 m, dengan satu jendela besar menghadap tempat matahari masuk.
2. Zona yang disarankan:
   - Zona 1: pintu masuk dan meja kasir.
   - Zona 2: rak ramuan di dinding kiri.
   - Zona 3: area meracik di tengah belakang (meja + kuali).
   - Zona 4: sudut artefak kristal + ruang penyimpanan kecil.
3. Buat blockout dengan ProBuilder (Package Manager) atau cube biasa. Skala 1 unit = 1 meter. Pintu 2.1 m, meja 0.9 m, langit-langit 3 m.
4. Pastikan jalur jelas: masuk, kasir, rak, kuali, artefak. Beri jarak minimal 1.2 m antar perabot agar player (diameter 0.6 m) tidak tersangkut.
5. Tambahkan lantai kecil di luar jendela atau skybox supaya pemandangan luar tidak kosong.
6. Simpan sebagai `Assets/Scenes/Apothecary_Main.unity`.

---

## Tahap 2. Modeling di Blender [A]

Daftar model buatan sendiri (minimal, tunjukkan di README):

| Model | Jumlah varian | Perkiraan tris |
|---|---|---|
| Botol ramuan | 3 (bulat, panjang, flask) | 300 sampai 800 |
| Kuali | 1 | 1500 |
| Meja meracik + kasir | 2 | 800 |
| Rak ramuan | 1 sampai 2 | 1000 |
| Kristal | 2 bentuk | 200 sampai 600 |
| Buku mantra | 2 | 200 |
| Lilin + tatakan | 1 | 150 |
| Kotak/peti, gantungan herbal | 2 | 300 |

Aturan Blender:
1. Satu file .blend per kelompok objek. Nama objek diawali `SM_` (contoh `SM_Cauldron`).
2. Low-poly stylized. Pakai Bevel kecil agar highlight bagus.
3. `Ctrl+A > All Transforms` sebelum export. Pivot di dasar objek (kecuali pintu: di engsel).
4. UV Unwrap rapi, tanpa overlap, margin cukup. Target texel density seragam (misal 512 px per meter).
5. Siapkan LOD sederhana untuk objek yang lebih berat: duplikat dengan Decimate, beri nama `SM_Cauldron_LOD0` dan `SM_Cauldron_LOD1` dalam satu FBX agar Unity otomatis membuat LOD Group.
6. Siapkan sub-mesh/material slot terpisah untuk bagian yang butuh shader khusus (misal `Liquid` pada botol, `Crystal`).
7. Cairan: buat mesh cairan terpisah. Untuk permukaan cairan kuali pakai disc/plane dengan subdivisi (misal 32 x 32) agar vertex wave terlihat.
8. Export FBX: Forward `-Z Forward`, Up `Y Up`, Apply Scalings `FBX Units Scale`, centang `Apply Transform`. Simpan ke `Assets/Art/Models`.
9. Di Unity, pada Import Settings model: Scale Factor 1, centang `Generate Lightmap UVs` untuk objek statis yang akan ikut bake.

Aset eksternal yang disarankan (cantumkan lisensi di `CREDITS.md`): lantai, dinding, pintu, jendela, properti kecil. Sumber CC0 yang umum dipakai: Poly Haven, ambientCG, Kenney. Jangan membuat tampilan akhir hanya dari satu paket environment.

---

## Tahap 3. Texturing dan Material URP [A]

Texture buatan sendiri (wajib):
1. Label ramuan (3 sampai 5 desain), simbol rune/lingkaran sihir, sampul buku, poster kecil. Buat di Krita/GIMP atau Blender Texture Paint.
2. Gabungkan label ke satu texture atlas 1024 x 1024 agar banyak botol berbagi satu material.
3. Texture rune untuk shader dissolve: PNG hitam putih dengan alpha, 512 x 512.

PBR eksternal (wajib): download kayu, batu, logam, kain dari ambientCG atau Poly Haven (resolusi 1K atau 2K). Ambil Base Color, Normal (OpenGL), Roughness, Metallic bila ada, AO bila ada.

Pengaturan di Unity:
1. Normal map: Texture Type = Normal Map.
2. URP/Lit memakai Smoothness, bukan Roughness. Ada dua cara: invert Roughness lalu simpan di alpha channel Metallic map (paling akurat), atau pakai Shader Graph khusus. Cara cepat: pakai Metallic Map, centang `Source = Metallic Alpha`, dan atur slider Smoothness.
3. Tiling: kayu lantai misal 3 x 3, dinding batu 2 x 2. Cek konsistensi dengan memasang cube 1 x 1 x 1 m berisi checker texture sebagai pembanding skala.
4. Material per jenis permukaan:
   - Kayu: Metallic 0, Smoothness 0.3 sampai 0.5.
   - Batu: Metallic 0, Smoothness 0.2 sampai 0.4.
   - Logam kuali: Metallic 0.9 sampai 1, Smoothness 0.5 sampai 0.7.
   - Kaca botol: Surface Type Transparent, Smoothness 0.95, alpha 0.25 sampai 0.4, `Receive Shadows` boleh dimatikan.
5. Aktifkan GPU Instancing pada material yang dipakai banyak objek identik (botol).
6. Simpan semua material di `Assets/Art/Materials`. Reuse material sebanyak mungkin.

---

## Tahap 4. Merakit Scene [A + B]

1. Ganti blockout dengan model final. Gunakan prefab untuk objek berulang.
2. Hierarchy yang rapi:
   - `Environment` (Architecture, Props, Decor)
   - `Interactables`
   - `Lighting`
   - `PostProcessing`
   - `VFX`
   - `_Managers`
   - `Player`
3. Tandai semua objek diam sebagai **Static** (centang Contribute GI, Batching Static, Occluder/Occludee Static, Reflection Probe Static).
4. Collider: lantai, dinding, meja, rak, kuali (Box atau Mesh Collider convex). Jangan beri collider ke dekorasi kecil agar player tidak tersangkut. Objek interaksi wajib punya collider.
5. Tambahkan Light Probe Group di area yang dilalui player agar objek dinamis (botol yang bisa berubah) tetap terkena cahaya.
6. Tambahkan 1 Reflection Probe di tengah ruangan (Box Projection, resolusi 128 atau 256).

---

## Tahap 5. Player [C]

1. Jalankan **Apothecary > 2. Create Player Rig + Managers**.
2. Hapus `Main Camera` bawaan scene (kamera baru ada di dalam `Player/CameraPivot`).
3. Pindahkan `Player` ke dekat pintu, naikkan posisi Y sedikit di atas lantai.
4. Tekan Play: WASD, mouse, Shift. Esc melepas kursor, klik untuk mengunci lagi.
5. Bila kamera terlalu tinggi atau rendah, ubah `CameraPivot` Y (1.6 default).
6. Buat 1 sampai 3 objek kosong sebagai titik kamera sinematik, beri nama `Cam_01`, `Cam_02`, `Cam_03`. Letakkan di sudut yang bagus, putar sampai view sesuai. Seret ke array `Presets` pada komponen `CameraShowcase` di `_Managers`. `Cam_01` juga menjadi titik tetap benchmark.

---

## Tahap 6. Lighting [B]

Strategi (jelaskan di README dan presentasi):
- Cahaya utama siang (Sun) dan malam (Moon), lilin, kristal, dan cahaya kuali dibuat **real-time** karena harus berubah saat runtime.
- **Baked** hanya untuk ambient/indirect netral yang redup pada objek statis (memberi kontak dan kedalaman, misal bayangan sudut ruangan). Bake tidak berubah saat mode berganti, jadi dibuat redup dan netral agar tidak "bocor" siang di mode malam.
- Light Probe dipakai untuk objek dinamis.

Langkah:
1. Jalankan **Apothecary > 3. Create Lighting Rig (Sun + Moon)**. Hapus `Directional Light` bawaan.
2. Atur arah Sun agar cahaya masuk lewat jendela dan jatuh ke lantai. Atur Moon agar memberi cahaya biru lewat jendela.
3. Hierarki cahaya:
   - Main: Sun (siang) dan Moon (malam).
   - Support: 2 sampai 3 Point Light hangat di dalam toko (sebagai `dayLights`, intensitas rendah di siang).
   - Accent: Spot Light ke meja meracik, Point Light kecil di setiap kristal dan di atas kuali (masuk ke `nightLights`), Point Light di setiap lilin (dengan `CandleFlicker`).
4. **Window > Rendering > Lighting**:
   - Environment: Source = Color, set warna netral redup (misal 0.25, 0.25, 0.3). Skybox tetap boleh dipakai sebagai background lewat `daySkybox` dan `nightSkybox` di manager.
   - Lightmapping Settings: Lightmapper Progressive GPU (atau CPU), Direct Samples 32, Indirect 256, Max Lightmap Size 1024, Lightmap Resolution 20 sampai 30 texel per unit.
   - Pada light yang ikut di-bake (opsional: 1 Area Light redup di jendela, Mode = Baked, intensitas rendah): isi sebagai fill. Light real-time dibiarkan Realtime.
   - Klik Generate Lighting. Simpan hasil di `Assets/Lighting`.
5. Pengaturan URP Asset (`Assets/Settings/...URP...Asset`):
   - Lighting: Additional Lights = Per Pixel, Per Object Limit 4, Cast Shadows hanya untuk 1 atau 2 light penting.
   - Shadows: Max Distance 12 sampai 15, Cascade Count 2, Soft Shadows aktif, resolusi main light 2048.
   - Quality: HDR aktif, Anti-aliasing 4x MSAA atau SMAA, Depth Texture aktif.
6. Isi komponen `LightingModeManager` di `_Managers`:
   - Sun Light, Moon Light (otomatis bila memakai menu 3), intensitas 2.2 dan 0.6.
   - Day Lights: point light hangat. Night Lights: light kristal, kuali.
   - Day Objects: objek hanya siang (misal papan "BUKA"). Night Objects: partikel magis ambient, rune bercahaya, lampion sihir.
   - Day Skybox dan Night Skybox: dua material skybox (procedural cukup, atur Sun Size dan Atmosphere berbeda; atau pakai HDRI CC0).
   - Night Volume: terisi otomatis bila memakai menu 4.
7. Tes: tekan L saat Play. Siang harus hangat dan natural, malam gelap kebiruan dengan titik cahaya warna-warni, tetapi detail tetap terbaca. Jangan terlalu gelap: naikkan `nightAmbient` atau intensitas Moon bila perlu.
8. Opsional lanjutan (Unity 6): Adaptive Probe Volumes + Lighting Scenarios untuk mengganti baked probe antar dua kondisi.

---

## Tahap 7. Interaksi [C]

Semua objek interaksi butuh Collider. Player menatap objek dari jarak maksimal 2.6 m lalu menekan E. Petunjuk muncul otomatis.

1. **Tuas siang/malam** (`LightingSwitchLever`): taruh pada lonceng atau tuas di dekat kasir. Isi `Lever` dengan bagian yang berputar (boleh kosong).
2. **Lilin** (`CandleToggle`): tambahkan pada tiap lilin. Isi `Flame Light` (Point Light anak lilin, tambahkan `CandleFlicker`) dan `Flame` (Particle System api).
3. **Bahan ramuan** (`IngredientPickup`): taruh pada 3 sampai 4 objek di rak. Isi nama dan warna tiap bahan (contoh Akar Mandrake hijau, Bunga Bulan biru, Debu Bintang kuning, Mata Naga merah).
4. **Kuali** (`CauldronBrew`): taruh pada kuali. Isi `Liquid` (komponen `PotionMaterialController` pada mesh cairan), `Success Burst` (partikel burst), `Steam` (asap ambient), dan `Liquid Light` (point light di atas cairan). `Ingredients Needed` = 2.
5. **Artefak kristal** (`ArtifactActivator`): taruh pada objek artefak (induk dengan collider). Isi `Crystal Renderers` dengan mesh kristal (material Shader Graph kristal), `Rune Renderers` dengan quad/dekal rune (material shader dissolve), `Glow Light`, `Burst`, dan `Ambient Sparkles`.
6. **Buku mantra** (`SpellBook`): taruh pada buku, isi `Title` dan `Body` (isi dengan lore dan petunjuk resep).

Dengan ini ada 5 jenis interaksi (syarat minimal 3): ganti suasana, nyalakan lilin, meracik ramuan, aktifkan artefak, tampilkan informasi.

Petunjuk kontrol: panel kontrol muncul saat game mulai dan hilang sendiri; tekan H untuk menampilkan lagi. Teks ada di komponen `InteractionUI` (bisa diedit).

---

## Tahap 8. Shader Graph [C]

Ikuti `docs/02_SHADER_GRAPH_RESEP.md`. Ringkasan:
1. `SG_PotionLiquid` untuk cairan kuali dan botol (vertex wave, fresnel, emission).
2. `SG_GlowCrystal` untuk kristal (emission pulse).
3. `SG_RuneDissolve` untuk rune yang muncul saat artefak aktif.

Pastikan nama **Reference** parameter persis seperti di resep karena dipakai oleh script (`_LiquidColor`, `_Glow`, `_FillAmount`, `_Active`, `_Dissolve`). Buat Material Instance berbeda dari shader yang sama untuk variasi (misal cairan merah, biru, hijau) dan tunjukkan di README.

---

## Tahap 9. VFX Particle System [C]

Buat sebagai prefab di `Assets/VFX/Particles`. Gunakan material URP/Particles/Unlit (Surface Transparent, Blending Additive untuk cahaya, Alpha untuk asap). Texture partikel bisa dari Kenney (CC0) atau buat sendiri.

1. **Asap kuali (ambient/continuous)**: Looping, Start Lifetime 3 sampai 4, Start Speed 0.3 sampai 0.6, Start Size 0.4 sampai 0.9, Start Color abu keunguan alpha 0.35, Gravity Modifier -0.05, Emission 8/detik, Shape Cone (angle 10, radius 0.25), Color over Lifetime (alpha 0 > 1 > 0), Size over Lifetime membesar, Rotation over Lifetime acak. Letakkan di atas cairan, tarik ke `Steam` pada `CauldronBrew`.
2. **Debu sihir melayang (ambient)**: Looping, Max Particles 60, Shape Box seukuran ruangan atau zona meracik, Start Speed 0.02 sampai 0.08, Start Size 0.02 sampai 0.05, Noise module (strength 0.3), Color keemasan Additive. Masukkan ke `Night Objects` agar hanya aktif saat malam.
3. **Api lilin (ambient)**: Start Lifetime 0.4 sampai 0.6, Size 0.08 sampai 0.15 mengecil (Size over Lifetime), Shape Cone kecil, warna oranye ke transparan, Additive, Emission 25/detik. Tarik ke `Flame` pada `CandleToggle`.
4. **Burst ramuan jadi (event)**: Looping off, Play On Awake off, Emission Bursts 1 kali (count 60 sampai 80) pada t = 0, Start Speed 2 sampai 4, Shape Sphere, Size 0.05 sampai 0.15, Lifetime 0.8 sampai 1.4, Gravity -0.2, Color over Lifetime memudar. Warna start diubah lewat script mengikuti campuran bahan. Tarik ke `Success Burst`.
5. **Burst artefak (event)**: sama seperti burst ramuan tetapi warna ungu/cyan dan ukuran lebih besar. Tarik ke `Burst` pada `ArtifactActivator`.
6. Jaga overdraw: jumlah partikel secukupnya, ukuran tidak terlalu besar, hindari ratusan partikel transparan memenuhi layar.

Hubungan VFX dan shader dengan interaksi (syarat soal): kuali (warna shader + burst), artefak (shader kristal + dissolve rune + burst).

---

## Tahap 10. Post-processing dan Kamera [B]

1. Jalankan **Apothecary > 4. Create Post-Processing Volumes (Day + Night)**. Dua Global Volume dibuat: Day (priority 0, weight 1) dan Night (priority 1, weight dianimasikan manager).
2. Isi bawaan: Tonemapping ACES, Bloom, Color Adjustments, Vignette. Sesuaikan lewat Inspector. Panduan:
   - Day: Bloom intensity 0.2 sampai 0.35, threshold 1.1, warm color filter ringan, Vignette 0.2.
   - Night: Bloom intensity 0.7 sampai 1.0 (agar kristal dan lilin bercahaya), cool color filter, Vignette 0.35, post exposure sedikit negatif.
3. Ambient Occlusion: buka Renderer Data (`...Renderer.asset`) > Add Renderer Feature > Screen Space Ambient Occlusion. Intensity 0.6 sampai 1, Radius 0.3, Samples Medium. Bila berat, turunkan ke Low.
4. Depth of Field (opsional): tambahkan override Depth of Field (Gaussian) di Volume Night atau buat Volume ketiga khusus saat sudut kamera sinematik. Gunakan hemat dan jangan membuat objek penting blur.
5. Pada Camera: centang Post Processing, Anti-aliasing SMAA atau FXAA.
6. Cek keterbacaan: tidak ada area hitam pekat, tidak ada highlight putih berlebihan (lihat dengan Scene View > Debug Draw Mode > bila perlu, atau cukup visual). Turunkan Bloom bila halo terlalu besar.
7. Atur sudut kamera sinematik `Cam_01` sampai `Cam_03` yang menampilkan komposisi terbaik. Ambil screenshot dari sana.

---

## Tahap 11. Optimasi dan Evaluasi [B + semua]

1. Tetapkan target di README, contoh: laptop kelompok (sebutkan CPU/GPU/RAM), 1920 x 1080, target 60 FPS stabil.
2. **Baseline (sebelum optimasi)**. Ukur dalam **build**, bukan Editor:
   - Set `PerfOverlay > Run Label` = `SEBELUM`.
   - Build, jalankan, tekan `B`. Kamera pindah ke `Cam_01` dan merekam 30 detik. Hasil ditulis di `%userprofile%/AppData/LocalLow/<Company>/<Product>/benchmark_results.txt` (jalur juga tampil di layar dan di log).
   - Di Editor, buka Game View > Stats di posisi kamera yang sama, catat Batches, SetPass calls, Tris, Verts, Shadow casters. Screenshot.
   - Window > Analysis > Profiler: catat CPU main thread ms dan GPU ms, screenshot. Gunakan Frame Debugger bila ingin menjelaskan batching.
3. Lakukan minimal 4 tindakan optimasi (pilih yang relevan, dokumentasikan satu per satu):
   - Gabungkan label botol ke texture atlas dan pakai ulang material (turunkan SetPass).
   - Static Batching dan GPU Instancing untuk botol dan properti berulang.
   - LOD Group untuk kuali, kristal, dan model berpoly tinggi.
   - Texture compression (Crunch/ASTC/BC7), aktifkan mipmaps, kecilkan resolusi texture yang tidak perlu.
   - Kurangi shadow distance, matikan shadow pada light kecil, kurangi jumlah light real-time, matikan shadow lilin.
   - Turunkan kualitas SSAO, atau matikan DoF, atau turunkan Bloom downscale.
   - Occlusion Culling untuk ruang penyimpanan.
   - Kurangi overdraw partikel (jumlah dan ukuran).
4. **Setelah optimasi**: ubah `Run Label` menjadi `SESUDAH` (atau `SESUDAH_Opt1`, dst.), build ulang, ukur lagi dengan kondisi sama: perangkat, resolusi, Quality level, posisi kamera `Cam_01`, mode siang atau malam yang sama. Ukur siang dan malam bila ingin lengkap.
5. Isi `docs/03_PERFORMANCE_LOG.md` (tabel sebelum dan sesudah) dan salin ringkasannya ke README. Sertakan screenshot Stats dan Profiler sebelum dan sesudah. Jelaskan dampak visual tiap optimasi (misal "shadow distance dikurangi dari 30 ke 14, bayangan jauh hilang tetapi tidak terlihat di dalam toko").

---

## Tahap 12. Build, README, Video, Pengumpulan [C + semua]

Lihat `docs/04_VIDEO_DAN_PENGUMPULAN.md` untuk skrip video dan checklist akhir. Ringkasan:
1. File > Build Profiles / Build Settings: platform Windows, scene `Apothecary_Main` masuk daftar, Run in Background aktif, Fullscreen Window default. Build ke folder `Build/`. Zip, upload ke Google Drive atau GitHub Releases, letakkan link di README.
2. Isi README (template sudah ada).
3. Screenshot: scene terbaik (siang dan malam), Shader Graph (ketiganya), bukti profiling.
4. Video demo 3 sampai 5 menit, upload ke YouTube Unlisted atau Drive "Anyone with the link", **tes di incognito**.
5. Cek repo: ada Assets, Packages, ProjectSettings, file .meta. Tidak ada Library, Temp, Logs, Build.
6. Kumpulkan ke Moodle: identitas kelompok, nama dan NRP semua anggota, link GitHub, link build, link video.
7. Latihan presentasi: tiap anggota menjelaskan bagian sendiri dan siap menunjukkan di Unity.

---

## Saran Urutan Jadwal

| Fase | Fokus | Hasil |
|---|---|---|
| 1 | Setup, blockout, menu Apothecary 1 sampai 3, player berjalan | Bisa jalan-jalan di ruang blockout |
| 2 | Modeling inti, material PBR, shader, interaksi dasar | Objek utama dan 3 interaksi berfungsi |
| 3 | Penyusunan scene final, lighting day/night, VFX | Scene hampir utuh dan cantik |
| 4 | Post-processing, polish, baseline benchmark | Tampilan akhir, data SEBELUM |
| 5 | Optimasi, benchmark SESUDAH | Tabel before/after |
| 6 | Build, video, README, screenshot, latihan presentasi | Siap kumpul |

Jangan menunda benchmark dan video ke hari terakhir.

---

## Troubleshooting

- **Layar pink**: material tidak kompatibel URP. Gunakan shader URP/Lit atau Shader Graph dengan target Universal. Gunakan Edit > Rendering > Materials > Convert Selected Built-in Materials to URP.
- **Player tembus lantai**: lantai tidak punya Collider, atau Player Y terlalu rendah saat mulai.
- **Tidak bisa berinteraksi**: objek tidak punya Collider, atau jarak lebih dari 2.6 m, atau script tidak ada di objek yang di-hit (script boleh di induk, collider boleh di anak).
- **Tombol tidak bereaksi**: cek Project Settings > Player > Active Input Handling (Input System Package atau Both). Script sudah mendukung keduanya.
- **Bloom tidak terlihat**: warna emission pada shader harus HDR (nilai di atas 1) dan threshold Bloom di bawah nilai itu. Kamera harus mencentang Post Processing dan HDR aktif di URP Asset.
- **Perubahan mode malam tidak mengubah lightmap**: memang begitu. Itu sebabnya cahaya utama dibuat real-time dan bake hanya untuk fill netral.
- **Merge conflict di scene**: jangan edit scene yang sama bersamaan. Pakai prefab dan scene terpisah.
- **File terlalu besar untuk GitHub**: pakai Git LFS dan jangan commit Library atau Build.
