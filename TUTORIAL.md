# Garuda Launcher v0.2.1 — Complete Tutorial / Panduan Lengkap

<p align="center">
  <a href="#english-tutorial"><b>English Tutorial</b></a> ·
  <a href="#tutorial-bahasa-indonesia"><b>Tutorial Bahasa Indonesia</b></a>
</p>

---

<a id="english-tutorial"></a>
# English Tutorial

## 1. Clean Installation (Step-by-Step)

1. Go to the **[Releases](https://github.com/herlamdev/garuda-launcher/releases/latest)** page and download:
   - **`Garuda-Launcher-0.2.1-win64.zip`** (full clean package: Launcher + Engine + Indonesian Language Pack — **0 mods**).
   - *(Optional)* Download **`SHA256SUMS.txt`** to verify archive integrity:
     ```powershell
     Get-FileHash .\Garuda-Launcher-0.2.1-win64.zip -Algorithm SHA256
     ```
2. Extract the archive onto a fast **NVMe/SATA SSD** outside protected Windows directories, for example:
   - Good: `D:\Garuda-Launcher\` or `F:\Garuda-Launcher\`
   - Avoid: `C:\Program Files\` or `OneDrive\Desktop\`
3. Verify your extracted folder contains `Garuda-Launcher.exe` and `garuda_engine\bin\garuda.exe`.
4. Launch **`Garuda-Launcher.exe`**.
   - **Data isolation:** The clean release stores its own config, runtimes, and saves under `%LOCALAPPDATA%\GarudaLauncher\`, keeping any other custom profiles untouched.

## 2. Pointing to Your Game Folder

1. Open **Settings → Game & Location** (`Pengaturan → Game & Lokasi`).
2. Browse to the folder containing your legally owned `game_scarlett_master.exe` (e.g. `C:\Games\project`).
3. Confirm the **Shader Cache** path points to an SSD with at least **30–50 GB free space**.

## 3. Running Auto Setting (Anti-Stutter & CPU Build Selection)

1. Open the **Auto Setting** tab.
2. Review the hardware inspection report (CPU AVX2 / AVX-VNNI detection, RAM/commit limit, GPU VRAM, Windows HAGS, NVIDIA shader cache limit, DirectX cache cleanup task).
3. Click **Fix All** (`Perbaiki Semua`):
   - Sets NVIDIA driver shader cache size to **Unlimited** (prevents driver eviction stutter).
   - Disables Windows automatic DirectX Shader Cache deletion.
   - Removes legacy Windows compatibility shims (e.g., `WIN8RTM`) if present.
   - Automatically selects **`cpu\garuda-adl.exe`** on Intel 12th Gen+ CPUs with AVX-VNNI, or keeps **`cpu\garuda-generic.exe`** (`x86-64-v3`) on older Intel & all AMD Zen+ CPUs.
4. Click **Apply Recommendations** (`Terapkan Rekomendasi`) to apply optimal settings for your GPU tier.

## 4. Installing Official Vendor Runtimes (DLSS / FSR / XeSS)

Vendor libraries are **not bundled** in the release archive. Install them in one click:

1. Open the **Runtimes** tab in Garuda Launcher.
2. Download only what matches your GPU:
   - **NVIDIA RTX 20/30 (8 GB):** NVIDIA Streamline + DLSS (`nvngx_dlss.dll`) + **Intel XeSS FG** (lighter VRAM footprint than DLSS-G INT8).
   - **NVIDIA RTX 40/50:** NVIDIA Streamline + DLSS + DLSS Frame Generation (`nvngx_dlssg.dll`).
   - **AMD Radeon:** AMD FidelityFX (FSR 3.1 + FSR Frame Generation).
   - **Intel Arc:** Intel XeSS + XeSS Frame Generation.
3. Every download is fetched from official vendor URLs and verified by SHA-256 automatically.

## 5. First-Run Shader Precompilation (One-Time)

1. Click **Prepare Shaders** (`Siapkan Shader`) before your first play session.
2. Wait **15–25 minutes** while ~95,000 pipelines compile into `garuda_engine\cache\`.
3. Once completed:
   - Subsequent launches skip already-compiled pipelines automatically (`0` recompilation when upgrading between `v0.0.10` → `v0.2.1`).
   - **Never delete** `garuda_engine\cache\` unless you intentionally want to rebuild the cache.

## 6. Recommended Settings by GPU Class

| GPU Class | Console Profile | Resolution / Upscaler | Frame Generation | Extra Recommended Env |
| :--- | :--- | :--- | :--- | :--- |
| **6–8 GB (RTX 3060 / 4060 / RX 6600)** | **Series S** | `1920×1080`, DLSS Balanced (`0.58`) or Quality (`0.67`), Full Textures | XeSS FG 2× (RTX 20/30) or DLSS-G 2× (RTX 40) | `LARP_STREAM_OUTPUT_DETAIL=1` (opt-in sharper textures, +~84 MB VRAM, auto-backoff enabled) |
| **12 GB (RTX 3060 12G / 4070 / RX 6700 XT)** | **Series S or Series X** | `1920×1080` or `2560×1440`, DLSS Quality / FSR Quality | DLSS-G 2× / XeSS FG 2× / FSR FG 2× | `LARP_STREAM_OUTPUT_DETAIL` auto-ON (`>= 11 GiB`) |
| **16 GB+ (RTX 4080 / 4090 / 5080 / 5090)** | **Series X** | `2560×1440` or `3840×2160`, DLAA / DLSS Quality | DLSS-G 2× | `LARP_STREAM_OUTPUT_DETAIL` auto-ON |

## 7. Engine Runtime Flags Reference (v0.2.1)

All v0.2.1 runtime guards are **ON by default** and do **not** invalidate your shader cache (`RUNTIME_ONLY`). Any individual guard can be toggled via the Launcher's *Extra Environment* field:

| Flag | Default | Purpose |
| :--- | :--- | :--- |
| `LARP_EVENT_POOL_GUARD=0` | ON (`1`) | Disable 64-bit event/lock pool allocator fix |
| `LARP_VEHICLE_LOD_GUARD=0` | ON (`1`) | Disable vehicle LOD list thinning guard after long pauses |
| `LARP_MODEL_NONE_GUARD=0` | ON (`1`) | Disable invalid `0x0FFFFFFF` model-handle OOB guard |
| `LARP_INTERIOR_BOUNDS_GUARD=0` | ON (`1`) | Disable null interior AABB guard |
| `LARP_PAGE_TRANSITION_GUARD=0` | ON (`1`) | Disable menu page-transition animation UAF guard |
| `LARP_ENTITY_PART_GUARD=0` | ON (`1`) | Disable entity part null-check guards |
| `LARP_SCRIPT_RATE=0` | ON (`1`) | Disable 60 Hz script frame-rate cap normalization |
| `LARP_WATER_GLASS=0` | ON (`1`) | Disable underwater glass black-background fix |
| `LARP_CULL_AREA=0` | ON (`1`) | Disable `f64` double-precision near-detail cull corners |
| `LARP_STREAM_OUTPUT_DETAIL=1/0` | Auto (`>= 11 GiB`) | Force ON (`1`) or OFF (`0`) output-resolution streamed texture detail |
| `LARP_SCOPED_BUFFER_BARRIERS=0` | ON (`1`) | Disable scoped D3D12 buffer barriers |

## 8. Useful Launcher CLI Commands

```powershell
.\Garuda-Launcher.exe --check               # Verify installation & engine binaries
.\Garuda-Launcher.exe --print-command       # Print resolved engine command & environment
.\Garuda-Launcher.exe --autotune            # Print hardware & anti-stutter report (read-only)
.\Garuda-Launcher.exe --autotune-apply      # Apply recommended settings
.\Garuda-Launcher.exe --update-check        # Check GitHub Releases for newer signed version
.\Garuda-Launcher.exe --update-apply        # Download, verify RSA-3072 signature & install update
.\Garuda-Launcher.exe --update-rollback     # Roll back to previous launcher/engine version
```

## 9. Troubleshooting (English)

| Issue | Fix |
| :--- | :--- |
| Engine closes immediately on non-Intel 12th Gen CPU | Run **Auto Setting → Fix All**, or copy `garuda_engine\cpu\garuda-generic.exe` over `garuda_engine\bin\garuda.exe`. |
| Stuttering when entering new areas | Ensure NVIDIA Shader Cache is **Unlimited** (via Auto Setting) and `garuda_engine\cache` is on an SSD. |
| DLSS Frame Generation unavailable | Enable **Hardware-Accelerated GPU Scheduling (HAGS)** in Windows Graphics Settings and reboot. On RTX 20/30, use **XeSS FG 2×**. |
| High VRAM usage on 8 GB GPU | Use the **Series S** profile, keep **Ray Reconstruction OFF**, and ensure `LARP_VRAM_RESERVE` is at default (`auto`). |
| Crash with third-party overlays | Close external overlays (RTSS / Afterburner OSD / Discord Overlay) when using Frame Generation. |

---

<a id="tutorial-bahasa-indonesia"></a>
# Tutorial Bahasa Indonesia

## 1. Instalasi Bersih (Langkah demi Langkah)

1. Buka halaman **[Releases](https://github.com/herlamdev/garuda-launcher/releases/latest)** dan unduh:
   - **`Garuda-Launcher-0.2.1-win64.zip`** (paket penuh edisi bersih: Launcher + Engine + Paket Bahasa Indonesia — **0 mod**).
   - *(Opsional)* Unduh **`SHA256SUMS.txt`** untuk memverifikasi integritas file:
     ```powershell
     Get-FileHash .\Garuda-Launcher-0.2.1-win64.zip -Algorithm SHA256
     ```
2. Ekstrak ke **SSD NVMe/SATA** di luar folder sistem terproteksi, misalnya:
   - Disarankan: `D:\Garuda-Launcher\` atau `F:\Garuda-Launcher\`
   - Hindari: `C:\Program Files\` atau folder sinkronisasi OneDrive.
3. Pastikan di dalam folder hasil ekstrak terdapat `Garuda-Launcher.exe` dan `garuda_engine\bin\garuda.exe`.
4. Jalankan **`Garuda-Launcher.exe`**.
   - **Isolasi data:** Build rilis bersih ini menyimpan konfigurasi, runtime, dan save sendiri di `%LOCALAPPDATA%\GarudaLauncher\`, sehingga tidak mengganggu profil/shortcut/mod lain yang sudah ada di PC Anda.

## 2. Mengarahkan Lokasi Folder Game

1. Buka menu **Pengaturan → Game & Lokasi**.
2. Pilih folder game asli milik Anda yang berisi `game_scarlett_master.exe` (contoh `C:\Games\project`).
3. Pastikan lokasi **Cache Shader** berada di SSD dengan ruang kosong minimal **30–50 GB**.

## 3. Menjalankan Auto Setting (Anti-Stutter & Pemilihan Build CPU)

1. Buka tab **Auto Setting**.
2. Periksa hasil deteksi hardware (CPU AVX2 / AVX-VNNI, RAM/commit, VRAM GPU, status HAGS Windows, batas cache shader NVIDIA, serta pembersih otomatis cache DirectX).
3. Tekan tombol **Perbaiki Semua**:
   - Mengatur batas Shader Cache driver NVIDIA ke **Unlimited** (mencegah stutter akibat shader terhapus driver).
   - Menonaktifkan penghapusan otomatis DirectX Shader Cache oleh Windows.
   - Menghapus flag compatibility Windows lama (seperti `WIN8RTM`) jika ada.
   - Memilih otomatis **`cpu\garuda-adl.exe`** untuk CPU Intel Generasi 12+ (AVX-VNNI), atau memakai **`cpu\garuda-generic.exe`** (`x86-64-v3`) untuk Intel lama dan seluruh AMD Ryzen/Zen+.
4. Tekan **Terapkan Rekomendasi** untuk memakai pengaturan optimal sesuai GPU Anda.

## 4. Memasang Runtime Resmi Vendor (DLSS / FSR / XeSS)

Library runtime vendor **tidak dibundel** di dalam file zip rilis. Cara pasangnya:

1. Buka tab **Runtimes** di dalam Garuda Launcher.
2. Unduh sesuai kartu grafis Anda:
   - **NVIDIA RTX 20/30 (8 GB):** NVIDIA Streamline + DLSS (`nvngx_dlss.dll`) + **Intel XeSS FG** (konsumsi VRAM jauh lebih ringan dibanding DLSS-G INT8).
   - **NVIDIA RTX 40/50:** NVIDIA Streamline + DLSS + DLSS Frame Generation (`nvngx_dlssg.dll`).
   - **AMD Radeon:** AMD FidelityFX (FSR 3.1 + FSR Frame Generation).
   - **Intel Arc:** Intel XeSS + XeSS Frame Generation.
3. Semua file diunduh langsung dari sumber resmi vendor dan otomatis diperiksa SHA-256-nya.

## 5. Kompilasi Shader Pertama Kali (Cukup Sekali)

1. Sebelum mulai bermain pertama kali, tekan **Siapkan Shader**.
2. Tunggu sekitar **15–25 menit** hingga ±95.000 pipeline tersimpan di `garuda_engine\cache\`.
3. Setelah selesai:
   - Pembukaan berikutnya melewati pipeline yang sudah ada secara otomatis (**0 recompile** saat upgrade dari `v0.0.10` → `v0.2.1`).
   - **Jangan hapus** folder `garuda_engine\cache\` kecuali Anda memang ingin membangun ulang cache dari nol.

## 6. Rekomendasi Pengaturan per Kelas GPU

| Kelas GPU | Profil Konsol | Resolusi / Upscaler | Frame Generation | Flag Tambahan Disarankan |
| :--- | :--- | :--- | :--- | :--- |
| **6–8 GB (RTX 3060 / 4060 / RX 6600)** | **Series S** | `1920×1080`, DLSS Balanced (`0.58`) atau Quality (`0.67`), Tekstur Full | XeSS FG 2× (RTX 20/30) / DLSS-G 2× (RTX 40) | `LARP_STREAM_OUTPUT_DETAIL=1` (opsional, tekstur lebih tajam +~84 MB VRAM, auto-backoff aktif) |
| **12 GB (RTX 3060 12G / 4070 / RX 6700 XT)** | **Series S / Series X** | `1920×1080` atau `2560×1440`, DLSS Quality / FSR Quality | DLSS-G 2× / XeSS FG 2× / FSR FG 2× | `LARP_STREAM_OUTPUT_DETAIL` aktif otomatis (`>= 11 GiB`) |
| **16 GB+ (RTX 4080 / 4090 / 5080 / 5090)** | **Series X** | `2560×1440` atau `3840×2160`, DLAA / DLSS Quality | DLSS-G 2× | `LARP_STREAM_OUTPUT_DETAIL` aktif otomatis |

## 7. Daftar Flag Runtime Engine (v0.2.1)

Seluruh pelindung stabilitas v0.2.1 **aktif otomatis** dan bersifat `RUNTIME_ONLY` (tidak mengubah hash cache shader). Anda bisa menonaktifkan atau menyetel masing-masing lewat kolom *Extra Environment* di Launcher:

| Flag | Bawaan | Fungsi |
| :--- | :--- | :--- |
| `LARP_EVENT_POOL_GUARD=0` | Aktif (`1`) | Mematikan perbaikan allocator 64-bit Event & Lock Pool |
| `LARP_VEHICLE_LOD_GUARD=0` | Aktif (`1`) | Mematikan pelindung stack-overflow daftar posisi kendaraan pasca-pause |
| `LARP_MODEL_NONE_GUARD=0` | Aktif (`1`) | Mematikan pelindung OOB handle model kosong (`0x0FFFFFFF`) |
| `LARP_INTERIOR_BOUNDS_GUARD=0` | Aktif (`1`) | Mematikan pelindung interior tanpa bounds AABB |
| `LARP_PAGE_TRANSITION_GUARD=0` | Aktif (`1`) | Mematikan pelindung animasi transisi halaman menu |
| `LARP_ENTITY_PART_GUARD=0` | Aktif (`1`) | Mematikan pelindung null-check komponen entitas |
| `LARP_SCRIPT_RATE=0` | Aktif (`1`) | Mematikan normalisasi 60 Hz untuk script game |
| `LARP_WATER_GLASS=0` | Aktif (`1`) | Mematikan perbaikan kaca hitam dari bawah air |
| `LARP_CULL_AREA=0` | Aktif (`1`) | Mematikan presisi ganda `f64` untuk area cull objek dekat |
| `LARP_STREAM_OUTPUT_DETAIL=1/0` | Otomatis (`>= 11 GiB`) | Paksa aktif (`1`) atau mati (`0`) ketajaman tekstur sesuai resolusi output |
| `LARP_SCOPED_BUFFER_BARRIERS=0` | Aktif (`1`) | Mematikan scoped D3D12 buffer barriers |

## 8. Perintah CLI Launcher

```powershell
.\Garuda-Launcher.exe --check               # Cek integritas instalasi & binary engine
.\Garuda-Launcher.exe --print-command       # Tampilkan argumen & environment engine final
.\Garuda-Launcher.exe --autotune            # Tampilkan laporan hardware & anti-stutter (hanya baca)
.\Garuda-Launcher.exe --autotune-apply      # Terapkan rekomendasi setting
.\Garuda-Launcher.exe --update-check        # Cek rilis terbaru bertanda tangan di GitHub
.\Garuda-Launcher.exe --update-apply        # Unduh, verifikasi tanda tangan RSA-3072 & pasang update
.\Garuda-Launcher.exe --update-rollback     # Kembali ke versi launcher/engine sebelumnya
```

## 9. Pemecahan Masalah (Bahasa Indonesia)

| Gejala | Solusi |
| :--- | :--- |
| Engine langsung menutup di CPU bukan Intel Gen-12+ | Jalankan **Auto Setting → Perbaiki Semua**, atau salin `garuda_engine\cpu\garuda-generic.exe` menimpa `garuda_engine\bin\garuda.exe`. |
| Patah-patah tiap pindah area baru | Pastikan NVIDIA Shader Cache **Unlimited** (lewat Auto Setting) dan folder `garuda_engine\cache` berada di SSD. |
| DLSS Frame Generation tidak muncul | Aktifkan **Hardware-Accelerated GPU Scheduling (HAGS)** di Pengaturan Grafis Windows lalu restart PC. Untuk RTX 20/30, gunakan **XeSS FG 2×**. |
| VRAM penuh di GPU 8 GB | Gunakan profil **Series S**, matikan **Ray Reconstruction**, dan biarkan `LARP_VRAM_RESERVE` di bawaan (`auto`). |
| Crash saat memakai overlay pihak ketiga | Tutup overlay eksternal (RTSS / MSI Afterburner OSD / Discord Overlay) saat Frame Generation aktif. |
