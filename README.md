<p align="center">
  <img src="source/launcher/assets/garuda-launcher-logo.png" alt="Garuda Launcher" width="400">
</p>

<h1 align="center">Garuda Launcher v0.2.2</h1>

<p align="center">
  <b>Clean Edition (No Mods Included) · Edisi Bersih (Tanpa Mod)</b><br>
  Bilingual Windows WPF Launcher &amp; PGO-Optimized <code>garuda.exe</code> Compatibility Engine
</p>

<p align="center">
  <a href="#english-documentation"><b>English</b></a> ·
  <a href="#dokumentasi-bahasa-indonesia"><b>Bahasa Indonesia</b></a> ·
  <a href="./TUTORIAL.md"><b>Tutorial (EN / ID)</b></a> ·
  <a href="./CHANGELOG.md"><b>Changelog (EN / ID)</b></a> ·
  <a href="https://github.com/herlamdev/garuda-launcher/releases/latest"><b>Download Latest Release</b></a>
</p>

---

> **Important / Penting:** This repository and its release packages contain **NO copyrighted game files, NO user saves, NO mods/plugins, NO proprietary vendor SDK binaries, and NO DRM/entitlement bypass tools**. You must legally own your copy of the software you launch.
>
> **Penting:** Repositori dan paket rilis ini **tidak berisi file game berhak cipta, tidak berisi save, tidak berisi mod/plugin apa pun (edisi bersih), tidak membundel DLL SDK proprietary, dan tidak berisi alat bypass lisensi**. Anda wajib memiliki salinan game secara sah di PC Anda.

---

<a id="english-documentation"></a>
# English Documentation

## Overview

**Garuda Launcher v0.2.2 (Clean Edition)** is a lightweight Windows WPF (C#) launcher paired with the **PGO-optimized `garuda.exe`** compatibility engine (GNU GPL v3.0), shipped completely **mod-free** for maximum stability, zero shader recompilation on upgrades, and full compatibility across Intel and AMD AVX2 processors.

### Key Highlights in v0.2.2

- **Long-Session Pool-Full & Physics Crash Guards (`0` Shader Recompile):** Adds lock-free 16-bit pool-full recovery at `title+0x3e425da` and `title+0x3e42a8d` (preventing `0x80000003` long-session crashes and cascading Breakpad OOM crashes), plus `LARP_CCD_PAIR_GUARD` for concurrent physics CCD pair-list lookups.
- **8 GB WDDM Non-Local VRAM Reclaim & Residency Priority (`LARP_CARD_RECLAIM`):** Monitors WDDM shared-memory demotions via PDH and promotes demoted render-target/RT heaps back into local VRAM, backed by `HIGH` residency priority on AliasPool/RT heaps — preventing prolonged FPS drops and `present_ms` hitch spikes on 8 GB GPUs.
- **Launcher XeSS FG Frame-Pacing Auto-Guard:** Clamps `LARP_PRESENT_MAX_INFLIGHT > 2` to `2` under XeSS Frame Generation (`LARP_FORCE_PRESENT_INFLIGHT=1` opt-out) so present queues cannot build GPU backlog or VRAM bloat.
- **Visual Polish (`0` Shader Recompile):** 10 m tree imposter crossfade (`LARP_TREE_FADE`), sharp distant imposter mip-bias sync (`LARP_IMPOSTER_BIAS`), typed null UAV handling, and StickyKeys suppression.
- **100% Clean & Mod-Free Release:** Ships only the Launcher, dual-CPU PGO Engine (`x86-64-v3` generic + `alderlake` AVX-VNNI), runtime libraries (`SDL3`, `D3D12Core.dll`, MSVC Runtime), visual shader replacements, and the Indonesian/English language pack — zero bundled mods or hooks.
- **9 Runtime Crash, Visual & Gameplay Precision Guards:**
  - 64-bit event & lock pool allocator (`LARP_EVENT_POOL_GUARD`) — fixes 32-bit bitmask sign-extension & exhaustion crashes.
  - Vehicle LOD position-list stack-overflow guard (`LARP_VEHICLE_LOD_GUARD`) — prevents crashes when resuming from long pauses.
  - Invalid model-handle guard (`LARP_MODEL_NONE_GUARD`) — prevents 16 GB OOB reads on empty model handles.
  - Interior null-AABB guard (`LARP_INTERIOR_BOUNDS_GUARD`) & entity component null guards (`LARP_ENTITY_PART_GUARD`).
  - Menu page-transition animation UAF guard (`LARP_PAGE_TRANSITION_GUARD`).
  - Script frame-rate normalization (`LARP_SCRIPT_RATE`) — reports `60 Hz` to game scripts when running uncapped or above 60 FPS so mission timers remain accurate without capping render FPS.
  - Underwater glass rendering fix (`LARP_WATER_GLASS`) — removes black backdrops behind glass viewed from underwater.
  - Double-precision (`f64`) near-detail cull-area far-corner calculation (`LARP_CULL_AREA`) — eliminates frame-to-frame detail flicker on nearby props/foliage.
- **Output-Resolution Texture Streaming (`LARP_STREAM_OUTPUT_DETAIL`):** Keeps streamed texture mip detail aligned with the output resolution behind upscalers (auto-enabled on 12 GB+ GPUs, opt-in `=1` on 8 GB GPUs) with automatic multi-step VRAM/RAM pressure backoff.
- **Scoped D3D12 Buffer Barriers, 96 MiB Scratch Pool, WDDM VRAM Reservation & Dual PGO Builds:** Built with live-gameplay LLVM Profile-Guided Optimization for both generic `x86-64-v3` (Intel Haswell+ / AMD Zen+) and `alderlake` (Intel 12th Gen+ AVX-VNNI).
- **Updated Indonesian Subtitle Pack (`666,433+` entries):** Includes `id-ID.lpack` plus `zz_garuda_dialog.json` and `zz_garuda_tambahan.json` (`3,561` Natural/Santai supplemental entries, `0` watermarks).
- **Auto Setting & Signed Auto-Updater:** Hardware auto-detection, one-click anti-stutter fixes (NVIDIA Unlimited Shader Cache, DirectX cache protection, GPU preference, automatic CPU binary selection), and RSA-3072 cryptographically verified updates with rollback.

## Clean Package Contents (`Garuda-Launcher-0.2.2-win64.zip`)

```text
Garuda-Launcher/
├── Garuda-Launcher.exe                  # Release WPF Launcher (data stored in %LOCALAPPDATA%\GarudaLauncher)
├── README.md / TUTORIAL.md / CHANGELOG.md
├── assets/                              # Launcher icon, banner, logo, controller prompts
└── garuda_engine/
    ├── LICENSE.txt / CREDITS.md / controls.example.ini
    ├── bin/
    │   ├── garuda.exe                   # Default generic x86-64-v3 PGO engine (runs on all AVX2 CPUs)
    │   ├── SDL3.dll, msvcp140.dll, vcruntime140.dll, vcruntime140_1.dll
    │   ├── D3D12/D3D12Core.dll          # DirectX 12 Agility SDK
    │   ├── shader-replace/              # Clean visual-fix shader replacements (181 files)
    │   └── lang/
    │       ├── id-ID.lpack              # Base Indonesian pack (650,331 entries)
    │       └── id-ID/
    │           ├── zz_garuda_dialog.json
    │           └── zz_garuda_tambahan.json (3,561 Natural/Santai entries, 0 watermarks)
    ├── cpu/
    │   ├── garuda-generic.exe           # x86-64-v3 PGO build (Intel & AMD AVX2)
    │   └── garuda-adl.exe               # Alder Lake+ PGO build (AVX-VNNI, auto-selected on Intel 12th Gen+)
    └── licenses/                        # Third-party license notices
```

## System Requirements

| Component | Minimum | Recommended |
| :--- | :--- | :--- |
| **OS** | Windows 10 22H2 (64-bit) | Windows 11 23H2+ (64-bit) |
| **CPU** | x86-64-v3 (AVX2 / FMA / BMI2: Intel 4th Gen+ / AMD Zen+) | Intel 12th Gen+ (auto-uses Alder Lake PGO) / AMD Ryzen 5000+ |
| **RAM** | 16 GB | 32 GB (required for full "All / Anti-Stutter" pipeline preload) |
| **GPU** | DirectX 12 Ultimate (SM 6.6, Mesh Shaders, RT): RTX 20 / RX 6000 / Arc A | RTX 30 / 40 / 50 series (8 GB+ VRAM) |
| **VRAM** | 6 GB | 8 GB (Series S profile), 12 GB+ (Series X profile) |
| **Storage** | 30 GB free on SSD for shader cache | 50 GB+ free on NVMe SSD |
| **Windows Setting** | HAGS enabled for DLSS Frame Generation | Latest NVIDIA / AMD / Intel GPU driver |

## Quick Start (English)

For the full illustrated walkthrough, GPU-tier tuning, CLI options, and troubleshooting, read **[TUTORIAL.md](./TUTORIAL.md)**.

1. Download **`Garuda-Launcher-0.2.2-win64.zip`** from [Releases](https://github.com/herlamdev/garuda-launcher/releases/latest) and extract it to a writable SSD folder (e.g. `D:\Garuda-Launcher` — avoid `C:\Program Files`).
2. Run **`Garuda-Launcher.exe`** and point **Settings → Game & Location** to your legally owned title directory containing `game_scarlett_master.exe`.
3. Open **Auto Setting** and click **Fix All** (sets NVIDIA shader cache to Unlimited, protects DirectX cache, selects the optimal `garuda-adl.exe` or `garuda-generic.exe` build for your CPU).
4. Open **Runtimes** and download the official vendor upscaler/FrameGen runtimes you need (DLSS / FSR / XeSS — downloaded directly from NVIDIA / AMD / Intel and SHA-256 verified).
5. Click **Prepare Shaders** once on first install (one-time ~15–25 min compilation saved to `garuda_engine\cache`), then click **PLAY NOW**.

## Building From Source

### Launcher (C# / WPF — built-in Windows .NET Framework 4.x `csc.exe`, no Visual Studio needed)

```powershell
cd source\launcher
powershell -ExecutionPolicy Bypass -File .\build-launcher.ps1 -Out ..\..\release\Garuda-Launcher\Garuda-Launcher.exe -Define GARUDA_RELEASE
```

### Packaging a Signed Release (Maintainer)

```powershell
powershell -ExecutionPolicy Bypass -File .\tools\make-release.ps1 -Version 0.2.2
```

> Release signing uses a local maintainer RSA-3072 private key (`%USERPROFILE%\.garuda-release\signing-key.xml`) that is never committed to Git.

---

<a id="dokumentasi-bahasa-indonesia"></a>
# Dokumentasi Bahasa Indonesia

## Ringkasan

**Garuda Launcher v0.2.2 (Edisi Bersih / Tanpa Mod)** adalah launcher Windows WPF (C#) berbahasa Indonesia & Inggris yang dipasangkan dengan engine kompatibilitas **`garuda.exe` hasil kompilasi PGO (Profile-Guided Optimization)** berlisensi GNU GPL v3.0. Edisi ini **100% bersih tanpa mod bawaan** untuk stabilitas maksimal, bebas konflik mod, dan kompatibel penuh di CPU Intel maupun AMD AVX2.

### Pembaruan Utama di v0.2.2

- **Pelindung Crash Pool Penuh Sesi Panjang & Fisika (`0` Recompile Shader):** Menambahkan pemulihan pool lock-free 16-bit di `title+0x3e425da` dan `title+0x3e42a8d` (mencegah crash `0x80000003` pada sesi panjang beserta crash sekunder OOM Breakpad), ditambah `LARP_CCD_PAIR_GUARD` untuk pencarian physics CCD pair-list.
- **Pemulihan VRAM WDDM 8 GB & Prioritas Residensi (`LARP_CARD_RECLAIM`):** Memantau demosi memori GPU WDDM via PDH lalu mempromosikan kembali heap render-target/RT ke VRAM lokal secara otomatis dengan prioritas residensi `HIGH` — mencegah FPS drop berkepanjangan dan hitch `present_ms` di GPU 8 GB.
- **Auto-Guard Frame Pacing XeSS FG di Launcher:** Membatasi otomatis `LARP_PRESENT_MAX_INFLIGHT > 2` menjadi `2` saat XeSS Frame Generation aktif (opt-out: `LARP_FORCE_PRESENT_INFLIGHT=1`) agar antrean present GPU tidak menumpuk.
- **Peningkatan Visual (`0` Recompile Shader):** Crossfade pohon imposter 10 m (`LARP_TREE_FADE`), sinkronisasi mip-bias imposter jarak jauh (`LARP_IMPOSTER_BIAS`), typed null UAV, dan penonaktifan pop-up StickyKeys Windows.
- **Edisi 100% Bersih (Tanpa Mod):** Hanya menyertakan Launcher, dual build Engine PGO (`x86-64-v3` generik + `alderlake` AVX-VNNI), library runtime resmi (`SDL3`, `D3D12Core.dll`, MSVC Runtime), `shader-replace` perbaikan visual, dan paket bahasa Indonesia — **nol** mod/plugin pihak ketiga.
- **9 Pelindung Crash, Visual & Presisi Gameplay:**
  - Perbaikan allocator 64-bit Event & Lock Pool (`LARP_EVENT_POOL_GUARD`) — mencegah crash akibat bitmask 32-bit atau pool penuh saat beban job berat.
  - Pelindung stack-overflow daftar posisi kendaraan (`LARP_VEHICLE_LOD_GUARD`) — mencegah crash setelah keluar dari pause menu yang lama.
  - Pelindung handle model kosong (`LARP_MODEL_NONE_GUARD`) — mencegah OOB read 16 GB di `title+0x4e68581`.
  - Pelindung interior tanpa bounds (`LARP_INTERIOR_BOUNDS_GUARD`) & pelindung null komponen entitas (`LARP_ENTITY_PART_GUARD`).
  - Pelindung animasi transisi halaman menu (`LARP_PAGE_TRANSITION_GUARD`).
  - Normalisasi FPS untuk script game (`LARP_SCRIPT_RATE`) — melaporkan `60 Hz` ke script game saat batas FPS di atas 60 (`240`/`1000`) agar timer misi tetap akurat tanpa membatasi FPS render/display.
  - Perbaikan kaca bawah air (`LARP_WATER_GLASS`) — kaca/jendela yang dilihat dari bawah air tidak lagi hitam.
  - Perhitungan sudut jauh area cull berpresisi ganda `f64` (`LARP_CULL_AREA`) — menghilangkan kedip/flicker objek & bunga dekat kamera.
- **Detail Tekstur Setara Resolusi Output (`LARP_STREAM_OUTPUT_DETAIL`):** Menjaga ketajaman streaming tekstur di balik upscaler (otomatis aktif di GPU 12 GB+, opsional `=1` di GPU 8 GB) dengan mekanisme backoff VRAM/RAM bertahap secara otomatis.
- **Scoped D3D12 Buffer Barriers, Scratch Pool 96 MiB, Reservasi VRAM WDDM & Dual PGO Build:** Dikompilasi dengan LLVM PGO dari gameplay nyata untuk CPU generik `x86-64-v3` maupun Intel 12th Gen+ `alderlake`, serta **0 recompile ulang shader** bagi pengguna versi sebelumnya.
- **Paket Subtitle Bahasa Indonesia Terbaru (`666.433+` entri):** Mencakup `id-ID.lpack` + `zz_garuda_dialog.json` + `zz_garuda_tambahan.json` (`3.561` entri tambahan bergaya Natural/Santai, `0` watermark).
- **Auto Setting & Update Otomatis Bertanda Tangan:** Deteksi hardware otomatis, perbaikan anti-stutter satu klik, dan sistem auto-update terverifikasi tanda tangan RSA-3072 lengkap dengan tombol rollback.

## Kebutuhan Sistem

| Komponen | Minimum | Disarankan |
| :--- | :--- | :--- |
| **OS** | Windows 10 22H2 (64-bit) | Windows 11 23H2+ (64-bit) |
| **CPU** | x86-64-v3 (AVX2 / FMA / BMI2: Intel Gen-4+ / AMD Zen+) | Intel Gen-12+ (otomatis memakai build Alder Lake PGO) / AMD Ryzen 5000+ |
| **RAM** | 16 GB | 32 GB (disarankan untuk mode preload pipeline "Semua / Anti-Stutter") |
| **GPU** | DirectX 12 Ultimate (SM 6.6, Mesh Shader, RT): RTX 20 / RX 6000 / Arc A | RTX 30 / 40 / 50 (VRAM 8 GB+) |
| **VRAM** | 6 GB | 8 GB (profil Series S), 12 GB+ (profil Series X) |
| **Penyimpanan** | 30 GB kosong di SSD untuk cache shader | 50 GB+ kosong di SSD NVMe |
| **Pengaturan Windows** | HAGS aktif (wajib untuk DLSS Frame Generation) | Driver GPU NVIDIA / AMD / Intel terbaru |

## Pemasangan Cepat (Bahasa Indonesia)

Untuk panduan langkah demi langkah lengkap, setting rekomendasi per kelas GPU, opsi CLI, dan pemecahan masalah, baca **[TUTORIAL.md](./TUTORIAL.md)**.

1. Unduh **`Garuda-Launcher-0.2.2-win64.zip`** dari halaman [Releases](https://github.com/herlamdev/garuda-launcher/releases/latest) lalu ekstrak ke folder SSD yang bisa ditulisi (contoh `D:\Garuda-Launcher` — hindari `C:\Program Files`).
2. Jalankan **`Garuda-Launcher.exe`**, lalu arahkan **Pengaturan → Game & Lokasi** ke folder game asli milik Anda yang berisi `game_scarlett_master.exe`.
3. Buka tab **Auto Setting** lalu tekan **Perbaiki Semua** (mengatur cache shader NVIDIA ke Unlimited, melindungi cache DirectX, dan memilih otomatis `garuda-adl.exe` / `garuda-generic.exe` sesuai CPU Anda).
4. Buka halaman **Runtimes** dan unduh runtime resmi vendor yang dibutuhkan (DLSS / FSR / XeSS — diunduh langsung dari server resmi NVIDIA / AMD / Intel dengan cek SHA-256).
5. Pada pemakaian pertama, tekan **Siapkan Shader** sekali (±15–25 menit, tersimpan di `garuda_engine\cache`), lalu tekan **MAIN SEKARANG**.

## Lokasi Data (Build Rilis Bersih)

| Data | Lokasi |
| :--- | :--- |
| Setting launcher, runtime, log | `%LOCALAPPDATA%\GarudaLauncher\` |
| Save game & backup otomatis | `%LOCALAPPDATA%\GarudaLauncher\data\` & `save-backups\` |
| Cache shader | `Garuda-Launcher\garuda_engine\cache\` |

Build rilis menggunakan direktori data sendiri (`%LOCALAPPDATA%\GarudaLauncher`), sehingga **terisolasi penuh** dan tidak mencampuri profil/shortcut/mod lain yang sudah ada di PC Anda.

---

## License & Credits / Lisensi & Kredit

Licensed under **GNU GPL v3.0** — see [LICENSE](./LICENSE) and [CREDITS.md](./CREDITS.md).
