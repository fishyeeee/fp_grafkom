# Resep Shader Graph

Buat lewat Project window: klik kanan di `Assets/Shaders` > Create > Shader Graph > URP > **Lit Shader Graph**.

Aturan penting untuk semua parameter:
1. Di Blackboard, tambah Property, centang **Exposed**.
2. Pada Node Settings property, isi kolom **Reference** persis seperti yang tertulis di bawah (termasuk garis bawah di depan). Script C# mencari parameter berdasarkan nama Reference ini.
3. Untuk warna yang harus bercahaya (Bloom), set Mode = **HDR**.
4. Klik **Save Asset** setelah selesai, lalu buat Material dari shader: klik kanan shader > Create > Material.

---

## Shader 1: SG_PotionLiquid (cairan ramuan)

Dipakai: permukaan cairan kuali dan cairan dalam botol. Dikendalikan oleh `PotionMaterialController`.

Pengaturan Graph Settings: Active Targets = Universal, Material = Lit, Surface = Opaque (untuk cairan botol yang bening, pakai Transparent dengan Alpha 0.85).

Properties:

| Nama | Reference | Tipe | Default |
|---|---|---|---|
| Liquid Color | `_LiquidColor` | Color (HDR) | ungu (0.4, 0.1, 0.8) |
| Glow | `_Glow` | Float, Slider 0 sampai 5 | 0.6 |
| Wave Speed | `_WaveSpeed` | Float, Slider 0 sampai 5 | 1 |
| Wave Height | `_WaveHeight` | Float, Slider 0 sampai 0.1 | 0.02 |
| Noise Scale | `_NoiseScale` | Float | 6 |
| Rim Power | `_RimPower` | Float, Slider 0.5 sampai 8 | 3 |
| Fill Amount | `_FillAmount` | Float, Slider 0 sampai 1 | 1 |
| Fill Min | `_FillMin` | Float | -0.5 |
| Fill Max | `_FillMax` | Float | 0.5 |

Vertex stage (gelombang):
1. Node `Time` (output Time) > Multiply dengan `_WaveSpeed` (A).
2. Node `Position` (Space = Object) > Split. Ambil R (x) dan B (z). Add keduanya lalu Multiply dengan 8 (frekuensi gelombang). Hasilnya ditambah dengan (A) lalu masuk ke node `Sine`.
3. Sine > Multiply `_WaveHeight` = tinggi gelombang.
4. Node `Combine`: R = 0, G = (hasil tinggi gelombang), B = 0 > output RGB.
5. Add dengan Position (Object) > sambungkan ke **Vertex > Position**.
6. Untuk cairan botol (bukan permukaan), kurangi `_WaveHeight` mendekati 0 pada material botol.

Fragment stage:
1. Node `UV` > `Tiling And Offset`: Offset = (`Time` x 0.1 x `_WaveSpeed`) pada kedua sumbu (Combine dua nilai sama menjadi Vector2).
2. Hasil > `Simple Noise` (Scale = `_NoiseScale`) = noise N.
3. `Lerp` : A = `_LiquidColor` x 0.4, B = `_LiquidColor`, T = N > **Base Color**.
4. `Fresnel Effect` (Power = `_RimPower`) = F.
5. Emission = (`_LiquidColor` x F x `_Glow`) + (`_LiquidColor` x N x N x N x `_Glow` x 0.5) > **Emission**. Hubungkan dengan Add.
6. Smoothness = 0.85, Metallic = 0.
7. (Opsional, level cairan botol) Alpha Clipping dicentang di Graph Settings. Hitung batas: `Lerp(_FillMin, _FillMax, _FillAmount)` = batas Y. Position (Object) Y > `Step`: Edge = batas Y, In = Position Y... gunakan `Step(PositionY, batas)` sehingga bernilai 1 di bawah batas > sambungkan ke **Alpha** (Alpha Clip Threshold 0.5). Dengan ini `PotionMaterialController.SetFill` dapat mengisi dan mengosongkan botol.

Material variasi (tunjukkan di README): `M_Potion_Purple`, `M_Potion_Green`, `M_Potion_Red` dengan nilai `_LiquidColor` dan `_Glow` berbeda dari shader yang sama.

Alasan teknis untuk presentasi: vertex displacement memberi gerakan cairan nyata, noise yang di-scroll memberi riak warna, Fresnel memberi tepi bercahaya, emission HDR memicu Bloom.

---

## Shader 2: SG_GlowCrystal (kristal bercahaya)

Dipakai: semua mesh kristal. Dikendalikan oleh `ArtifactActivator` lewat `_Active`.

Graph Settings: Universal, Lit, Surface = Opaque.

Properties:

| Nama | Reference | Tipe | Default |
|---|---|---|---|
| Crystal Color | `_CrystalColor` | Color (HDR) | cyan (0.2, 0.8, 1) |
| Pulse Speed | `_PulseSpeed` | Float, Slider 0 sampai 6 | 1.5 |
| Intensity | `_Intensity` | Float, Slider 0 sampai 10 | 3 |
| Fresnel Power | `_FresnelPower` | Float, Slider 0.5 sampai 8 | 3 |
| Active | `_Active` | Float, Slider 0 sampai 1 | 0 |

Node:
1. `Time` > Multiply `_PulseSpeed` > `Sine` > `Remap` (In -1 sampai 1, Out 0.6 sampai 1) = Pulse.
2. `Fresnel Effect` (Power = `_FresnelPower`) = F.
3. `Lerp` (A = 0.15, B = 1, T = `_Active`) = ActiveMix. Nilai 0.15 membuat kristal tetap redup saat belum aktif.
4. Emission = `_CrystalColor` x `_Intensity` x Pulse x ActiveMix x (0.4 + F) > **Emission**.
5. Base Color = `_CrystalColor` x 0.3. Smoothness = 0.95. Metallic = 0.
6. (Opsional) Normal dari `Voronoi` atau `Gradient Noise` + `Normal From Height` untuk kesan facet.

Alasan teknis: pulse sinus memberi detak hidup, Fresnel memberi tepi terang seperti kristal, `_Active` dihubungkan ke interaksi.

---

## Shader 3: SG_RuneDissolve (rune muncul)

Dipakai: dekal/quad rune di lantai atau dinding di sekitar artefak. Dikendalikan oleh `ArtifactActivator` lewat `_Dissolve` (0 = tampak penuh, 1 = hilang).

Graph Settings: Universal, **Unlit** atau Lit, Surface = Transparent, Blend = Alpha, centang **Alpha Clipping** bila memakai pendekatan clip. Pendekatan di bawah memakai Alpha biasa.

Properties:

| Nama | Reference | Tipe | Default |
|---|---|---|---|
| Rune Texture | `_RuneTex` | Texture2D | texture rune (alpha) |
| Rune Color | `_RuneColor` | Color (HDR) | ungu terang |
| Edge Color | `_EdgeColor` | Color (HDR) | oranye keemasan |
| Dissolve | `_Dissolve` | Float, Slider 0 sampai 1 | 1 |
| Edge Width | `_EdgeWidth` | Float, Slider 0 sampai 0.3 | 0.08 |
| Noise Scale | `_NoiseScale` | Float | 30 |

Node:
1. `Sample Texture 2D` (`_RuneTex`, UV) = Rune (pakai Alpha = RA).
2. `Simple Noise` (Scale = `_NoiseScale`) = N.
3. Visible = `Step(_Dissolve, N)` (bernilai 1 bila noise lebih besar dari ambang).
4. EdgeBand = `Step(_Dissolve, N)` dikurangi `Step(_Dissolve + _EdgeWidth, N)`.
5. Alpha = RA x Visible > **Alpha**.
6. Color = `_RuneColor` x RA, Emission = (`_RuneColor` x RA x 1.5) + (`_EdgeColor` x EdgeBand x RA x 3) > **Emission** (atau Base Color pada Unlit).
7. Karena `_Dissolve` = 1 saat artefak mati, rune benar-benar hilang. Saat artefak menyala, script menurunkan `_Dissolve` ke 0 dan rune muncul dengan tepi berpijar.

---

## Hubungan shader dengan script

| Shader | Parameter | Script | Pemicu |
|---|---|---|---|
| SG_PotionLiquid | `_LiquidColor`, `_Glow`, `_FillAmount` | `PotionMaterialController`, `CauldronBrew` | Memasukkan bahan ke kuali |
| SG_GlowCrystal | `_Active` | `ArtifactActivator` | Mengaktifkan artefak |
| SG_RuneDissolve | `_Dissolve` | `ArtifactActivator` | Mengaktifkan artefak |

Jika parameter tidak berubah saat dites, penyebab paling sering: Reference salah ketik atau parameter tidak Exposed. Script sudah memakai `HasProperty` sehingga tidak error, tetapi tidak ada efek.

## Screenshot yang perlu diambil

Untuk laporan: tampilan graph tiap shader (zoom sampai node terbaca), Inspector material variasi, dan hasil di scene. Letakkan di folder `docs/screenshots`.
