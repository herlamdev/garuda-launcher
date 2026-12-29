# Changelog / Riwayat Perubahan

All notable changes to **Garuda Launcher** and **`garuda.exe`** are documented in both **English** and **Bahasa Indonesia**.

---

## [0.2.1] - 2026-12-29

### English

**Clean Mod-Free Release · New Repository (`herlamdev/garuda-launcher`) · Zero Shader Recompile**

- **Clean Edition Packaging (Zero Bundled Mods):**
  - Ships a 100% clean Launcher + dual-CPU PGO Engine (`garuda-generic.exe` for all `x86-64-v3` AVX2 Intel/AMD CPUs and `garuda-adl.exe` for Intel 12th Gen+ AVX-VNNI) + clean `shader-replace/` + updated Indonesian language pack, with **zero** bundled mods, hooks, saves, or third-party plugins.
  - Updated Launcher Auto-Updater (`Updater.cs`) to version **`0.2.1`** pointing to **`herlamdev/garuda-launcher`** with RSA-3072 signature verification and rollback support.
- **9 Engine Runtime Crash, Visual & Gameplay Precision Guards (All Toggleable via `LARP_*=0`, `RUNTIME_ONLY` — `0` Shader Recompile):**
  - `LARP_EVENT_POOL_GUARD`: Replaces the title's 32-bit sign-extended bitmask allocators for the 40-slot event pool and 16-slot lock pool with a 64-bit atomic allocator + wait backoff, eliminating lost slots (32–39) and null-pointer crashes under heavy job load.
  - `LARP_VEHICLE_LOD_GUARD`: Thins overflowing per-vehicle extra-position lists before stack-buffer writes (max 35 entries), preventing stack-overflow crashes when resuming from long pause sessions.
  - `LARP_MODEL_NONE_GUARD`: Intercepts invalid empty model handles (`0x0FFFFFFF`) and returns "not loaded", preventing 16 GB out-of-bounds reads at `title+0x4e68581`.
  - `LARP_INTERIOR_BOUNDS_GUARD`: Returns an empty AABB for uninitialized interior pool slots instead of dereferencing `+0x70`.
  - `LARP_PAGE_TRANSITION_GUARD`: Clears stale screen animation references when a menu page moves to a new screen, preventing use-after-free reads.
  - `LARP_ENTITY_PART_GUARD`: Guards null entity-component lookups in inactive-part and writhing-ped checks.
  - `LARP_SCRIPT_RATE`: Reports `60 Hz` to game scripts whenever the configured FPS cap exceeds 60 (e.g., `240` or uncapped `1000`), keeping script/mission wait timers accurate while leaving render/display frame rate untouched.
  - `LARP_WATER_GLASS`: Fixes glass/windscreens rendering black when viewed from underwater by preserving the scene-behind copy on the post-water glass pass.
  - `LARP_CULL_AREA`: Recomputes near-detail cull-area far corners in double precision (`f64`), removing 200–850 unit `f32` inverse jitter and eliminating single-frame pop-out on nearby props and foliage.
- **Output-Resolution Streamed Texture Detail (`LARP_STREAM_OUTPUT_DETAIL`):**
  - Scales streamed texture band squared distances by `render_scale²` when behind an upscaler so texture detail matches output resolution instead of dropping early at internal render scale.
  - Defaults to auto-ON on `>= 11 GiB` GPUs and opt-in (`LARP_STREAM_OUTPUT_DETAIL=1`) on 8 GB GPUs, backed by a multi-step VRAM/RAM pressure backoff (`GiveWay`).
- **Indonesian Subtitle Pack Update (`666,433+` Active Entries, `0` Watermarks):**
  - Updated `garuda_engine/bin/lang/id-ID/zz_garuda_tambahan.json` (`+114` entries → **`3,561`** Natural/Santai entries) fixing remaining untranslated live-captured English gameplay lines, foreign `~tone~` tags, and identical `k == v` exclamations.
- **Live Verification Summary (RTX 3060 8 GB + i7-12700F, 1920×1080, `0` Crashes, `0` TDR 4101, `0` Missing Shaders):**
  - Dense city warm (`LARP_STREAM_OUTPUT_DETAIL=1` vs `0`): **`28.27` vs `28.20` base FPS** (`56.62` vs `56.33` displayed FPS with XeSS FG 2×), `0` frames `> 250 ms`, DXGI VRAM peak `5,818` vs `5,734 MB` (`1,209 MB` headroom, `0` VRAM warnings, `max_pressure_level = 0`).
  - Heavy driving (`XeSS FG 2×`): **`28.66` base FPS / `57.42` displayed FPS** (`P50 34.4 ms`, `P95 39.3 ms`, `P99 44.3 ms`, `0` frames `> 100 ms`).

### Bahasa Indonesia

**Rilis Edisi Bersih Tanpa Mod · Repo Baru (`herlamdev/garuda-launcher`) · 0 Recompile Shader**

- **Paket Edisi Bersih (Tanpa Mod Bawaan):**
  - Menyertakan 100% Launcher bersih + dual build Engine PGO (`garuda-generic.exe` untuk semua CPU AVX2 Intel/AMD `x86-64-v3` dan `garuda-adl.exe` untuk Intel Gen-12+ AVX-VNNI) + `shader-replace/` bersih + paket bahasa Indonesia terbaru, dengan **nol** mod, plugin, save, atau hook pihak ketiga.
  - Memperbarui Auto-Updater Launcher (`Updater.cs`) ke versi **`0.2.1`** mengarah ke **`herlamdev/garuda-launcher`** dengan verifikasi tanda tangan RSA-3072 dan fitur rollback.
- **9 Pelindung Crash, Visual & Presisi Gameplay (Bisa Dimatikan per Flag `LARP_*=0`, `RUNTIME_ONLY` — `0` Recompile Shader):**
  - `LARP_EVENT_POOL_GUARD`: Mengganti allocator bitmask 32-bit sign-extended pada pool 40 event & 16 lock menjadi allocator atomik 64-bit dengan wait backoff, mencegah slot 32–39 hilang dan crash null-pointer saat job padat.
  - `LARP_VEHICLE_LOD_GUARD`: Memangkas daftar posisi ekstra kendaraan (maks. 35 entri) sebelum melampaui buffer stack, mencegah crash setelah keluar dari pause yang lama.
  - `LARP_MODEL_NONE_GUARD`: Menangani handle model kosong (`0x0FFFFFFF`) agar menjawab "belum dimuat", mencegah OOB read 16 GB di `title+0x4e68581`.
  - `LARP_INTERIOR_BOUNDS_GUARD`: Mengembalikan AABB kosong pada slot interior yang belum terisi agar tidak membaca alamat `+0x70`.
  - `LARP_PAGE_TRANSITION_GUARD`: Menghapus referensi animasi layar lama saat halaman menu berpindah screen (mencegah use-after-free).
  - `LARP_ENTITY_PART_GUARD`: Melindungi 2 pengecekan komponen entitas (`inactive` & `writhing`) dari null dereference.
  - `LARP_SCRIPT_RATE`: Melaporkan `60 Hz` ke script game bila batas FPS di atas 60 (`240` / `1000`) sehingga timer misi akurat tanpa membatasi FPS render/display.
  - `LARP_WATER_GLASS`: Memperbaiki kaca/jendela yang tampak hitam jika dilihat dari bawah air.
  - `LARP_CULL_AREA`: Menghitung ulang sudut jauh area cull objek dekat dalam presisi ganda (`f64`), menghilangkan jitter 200–850 unit dan kedip 1-frame pada bunga/prop sekitar karakter.
- **Ketajaman Tekstur Streaming Setara Resolusi Output (`LARP_STREAM_OUTPUT_DETAIL`):**
  - Menyesuaikan jarak kuadrat band tekstur dengan `render_scale²` di balik upscaler agar tekstur tidak turun detail lebih cepat dari resolusi output 1080p/1440p.
  - Aktif otomatis pada GPU `>= 11 GiB` dan opt-in (`LARP_STREAM_OUTPUT_DETAIL=1`) pada GPU 8 GB, dilengkapi auto-backoff bertahap (`GiveWay`) saat VRAM/RAM menipis.
- **Pembaruan Subtitle Bahasa Indonesia (`666.433+` Entri Aktif, `0` Watermark):**
  - Memperbarui `garuda_engine/bin/lang/id-ID/zz_garuda_tambahan.json` (`+114` entri → **`3.561`** entri bergaya Natural/Santai) untuk menutup seluruh sisa dialog bahasa Inggris tangkapan live, tag `~tone~` asing, dan seruan `k == v`.
- **Ringkasan Uji Live (RTX 3060 8 GB + i7-12700F, 1920×1080, `0` Crash, `0` TDR 4101, `0` Missing Shader):**
  - Kota padat warm (`LARP_STREAM_OUTPUT_DETAIL=1` vs `0`): **`28,27` vs `28,20` base FPS** (`56,62` vs `56,33` displayed FPS dengan XeSS FG 2×), `0` frame `> 250 ms`, puncak VRAM DXGI `5.818` vs `5.734 MB` (`1.209 MB` headroom, `0` peringatan VRAM penuh).
  - Berkendara padat (`XeSS FG 2×`): **`28,66` base FPS / `57,42` displayed FPS** (`P50 34,4 ms`, `P95 39,3 ms`, `P99 44,3 ms`, `0` frame `> 100 ms`).

---

## [0.1.3] - 2026-12-28

- **English:** Added vehicle free-list & lock guards (`vehfree`/`vehlock`), 4× parallel-for job pool expansion (`jobpool`), pool-full trap recovery (`poolfull`), buffer deadline handling (`buffer_deadline`), phone auto-exposure reset prevention (`phone_exposure`), 8-slot `audio_cmd_ring`, 3 ms mip streaming budget, 45 s calm mip TTL, 60 FPS loading-screen power cap, Reflex `bUseMinQueueTime`, and `D16_S8` depth-bias precision fix. Zero shader recompile.
- **Bahasa Indonesia:** Menambahkan pelindung free-list & lock kendaraan (`vehfree`/`vehlock`), perluasan 4× job pool paralel (`jobpool`), pemulihan trap pool penuh (`poolfull`), manajemen buffer deadline (`buffer_deadline`), perbaikan lonjakan exposure ponsel (`phone_exposure`), ring perintah audio 8-slot (`audio_cmd_ring`), budget streaming mip 3 ms, TTL mip 45 detik, batas 60 FPS saat layar loading, Reflex `bUseMinQueueTime`, serta perbaikan presisi depth-bias `D16_S8`. Tanpa recompile shader.

## [0.1.2] - 2026-12-27

- **English:** Engine runtime optimizations including `TitleHeap` HIGH VRAM residency pinning, 4-E-core DirectStorage worker scheduling on hybrid Intel CPUs, zero-allocation `descriptor::copy`, viewport sprite compute cap, and hot-path D3D12 recording optimizations. Zero shader recompile.
- **Bahasa Indonesia:** Optimasi runtime engine mencakup pinning residensi VRAM `TitleHeap` prioritas HIGH, penjadwalan worker DirectStorage ke E-core pada CPU Intel hybrid, `descriptor::copy` nol-alokasi, pembatasan sprite compute viewport, dan optimasi hot-path perekaman D3D12. Tanpa recompile shader.

## [0.1.1] - 2026-12-26

- **English:** Introduced Scoped D3D12 Buffer Barriers (`LARP_SCOPED_BUFFER_BARRIERS`, default ON), raised tight-budget D3D12 scratch spare pool to 96 MiB (`LARP_SCRATCH_SPARE_MB`), and enabled live-gameplay LLVM PGO + AVX2 native allocator builds (`+1.09` base FPS / `+1.71` displayed FPS on RTX 3060 8 GB, `0` visual loss, `0` shader recompile).
- **Bahasa Indonesia:** Menghadirkan Scoped D3D12 Buffer Barriers (`LARP_SCOPED_BUFFER_BARRIERS`, bawaan aktif), menaikkan pool scratch D3D12 ke 96 MiB pada GPU 8 GB (`LARP_SCRATCH_SPARE_MB`), serta mengaktifkan build LLVM PGO gameplay nyata + allocator AVX2 (`+1,09` base FPS / `+1,71` displayed FPS di RTX 3060 8 GB, nol penurunan visual, nol recompile shader).

## [0.1.0] - 2026-12-25

- **English:** Added animation defrag/freelist crash guard (`0x4f87510`/`0x4dd64b0`) and expanded dynamic descriptor singles to 196,608.
- **Bahasa Indonesia:** Menambahkan pelindung crash defrag/freelist animasi (`0x4f87510`/`0x4dd64b0`) dan memperluas kapasitas dynamic descriptor singles menjadi 196.608.

## [0.0.12] - 2026-12-24

- **English:** Added WDDM local VRAM reservation (`LARP_VRAM_RESERVE=auto`), 4 KiB texture array packing, D3D12MA `MIN_HOLE` guard, and Frame Generation / swapchain pacing fixes.
- **Bahasa Indonesia:** Menambahkan reservasi VRAM lokal WDDM (`LARP_VRAM_RESERVE=auto`), packing array tekstur 4 KiB, pelindung `MIN_HOLE` D3D12MA, dan perbaikan pacing Frame Generation / swapchain.

## [0.0.11] - 2026-12-24

- **English:** 8 GB VRAM headroom & 1% low stability tuning plus major Indonesian subtitle expansion (`3,447` supplemental entries, `0` tag/format errors).
- **Bahasa Indonesia:** Optimasi headroom VRAM 8 GB & stabilitas 1% low serta perluasan besar subtitle Indonesia (`3.447` entri tambahan, `0` error tag/format).

## [0.0.10] - 2026-12-24

- **English:** Fixed long-session texture streaming crashes (`xmem_stream_pool_release` underflow, metadata pool expansion 40k → 60k, first-mip range underflow). Zero shader recompile.
- **Bahasa Indonesia:** Memperbaiki crash streaming tekstur sesi panjang (underflow `xmem_stream_pool_release`, perluasan pool metadata 40rb → 60rb, underflow first-mip). Tanpa recompile shader.

## [0.0.1 – 0.0.9] - 2026-12-19 to 2026-12-23

- **English:** Initial Garuda Launcher series introducing Auto Setting, hardware anti-stutter fixes, signed RSA-3072 auto-updater with rollback, Console Profiles (Series S / Series X / PS5 Pro), Runtimes downloader (DLSS / FSR / XeSS), Indonesian subtitle loader, camera-cut FG/upscaler reset, Bluetooth low-latency polling, and PGO runtime pipeline overhaul.
- **Bahasa Indonesia:** Seri awal Garuda Launcher yang menghadirkan tab Auto Setting, perbaikan anti-stutter otomatis, auto-updater bertanda tangan RSA-3072 dengan rollback, profil konsol (Series S / Series X / PS5 Pro), pengunduh Runtimes resmi (DLSS / FSR / XeSS), pemuat subtitle Indonesia, reset upscaler/FG saat camera-cut, optimasi latensi Bluetooth, dan perombakan pipeline runtime PGO.
