# Việt Hóa Pillars of Eternity v3.10.0 (Hợp Nhất Bản 100% • Bản 50% • English)

> **Dịch bởi AI — Hiệu chỉnh bởi VNT93.**  
> **Bản dịch này là miễn phí, nếu bạn trả tiền cho bản dịch này, bạn đã bị lừa.**

---

## 1. Giới thiệu tổng quan

Đây là bộ Việt hóa hợp nhất hoàn chỉnh (**`56.476 / 56.476`** chuỗi — đạt **100%** toàn bộ trò chơi) cho ***Pillars of Eternity*** phiên bản **`v3.10.0`** (`Unity 2019.4.41f1 x64 Mono`), bao phủ trọn vẹn:
- **Cốt truyện chính (*Base Game*)**, toàn bộ hội thoại đồng hành, nhiệm vụ, sách vở, bách khoa Eora và giao diện.
- **Hai bản mở rộng lớn:** *The White March — Part I* & *Part II* (*Vùng Biên Trắng — Phần I & II*).
- **Gói nội dung *Deadfire Pack*** và toàn bộ giao diện **Chế độ Đánh Theo Lượt (*Turn-Based Mode*)** mới nhất của bản `v3.10.0`.
- **Trọn vẹn `630 / 630` bia mộ tri ân (*BackerMemorials*)** và **`374 / 374` tiêu đề danh sách đóng góp (*Credits*)** — được dịch trực tiếp trong RAM.

### Chỉ số chất lượng đã kiểm định (`v1.0.0`)
| Hạng mục | Số liệu đã xác thực |
| :--- | :--- |
| **Tổng độ phủ bản dịch** | **`56.476 / 56.476` chuỗi (`100%`)** — gồm `55.472` chuỗi `.stringtable` (`1.565` bảng không rỗng / `1.570` tệp gốc, phủ trọn `2.478` điểm chồng lấp bản mở rộng) + `630` bia mộ + `374` mục Credits |
| **Phân tách giới tính Watcher Nam / Nữ** | **`5.754` cặp Nam / Nữ** hoạt động song song ở cả `VI100` và `VI50` (`492` chuỗi gốc có bản Nữ + `5.265` cặp tinh chỉnh xưng hô tiếng Việt tự nhiên cho Watcher Nữ) — **giữ nguyên 100% lồng tiếng Anh gốc** |
| **Tách biệt rạch ròi `Bản 50` ↔ `Bản 100`** | **`16.927` chuỗi phân tách riêng** (`16.884` chuỗi game + `43` bia mộ) cho Kỹ năng, Hiệu ứng, Thuộc tính trang bị, Vật phẩm, Địa danh, Bách khoa & Nhiệm vụ |
| **Kiểm định kỹ thuật & xưng hô toàn cục** | **`0` lỗi / `0` cảnh báo** • **`0` trùng lặp** trên `152/152` mục Từ điển nội bộ (`Glossary`) & `159/159` mục Bách khoa • **`0` đứt gãy xưng hô** xuyên suốt `46.665` nhánh thoại ở cả 4 chế độ (`VI100`/`VI50` × Nam/Nữ) |
| **Tốc độ & dung lượng gói dữ liệu** | **`poe_viethoa.pvh`**: `2,93 MB` (`3.067.442` byte, giải nén `12,21 MB` vào RAM trong **`~300 ms`**) |

### Điểm nổi bật của kiến trúc nạp RAM (Không sửa tệp gốc — Không dùng `.exe`)
- **An toàn tuyệt đối & 100% Offline:** Chạy hoàn toàn bằng **UnityDoorstop v4.5.0** (`winhttp.dll` + `doorstop_config.ini`) kết hợp **Lib.Harmony 2.3.3.0** (`0Harmony.dll`). **Không chứa bất kỳ tệp `.exe` nào**, không có tệp nén lồng nhau, không kết nối mạng và **không sửa đổi hay ghi đè bất kỳ tệp gốc nào của game**.
- **3 chế độ ngôn ngữ trong một gói duy nhất** (đổi trực tiếp ngay trong game không cần khởi động lại):
  - **`TIẾNG VIỆT 100` (Mặc định):** Việt hóa trọn vẹn cốt truyện, hội thoại, tên Lớp nhân vật, Kỹ năng, Trang bị, Địa danh và Bách khoa Eora sang tiếng Việt hiện đại, tự nhiên.
  - **`TIẾNG VIỆT 50`:** Việt hóa tự nhiên cốt truyện & hội thoại; giữ nguyên tiếng Anh tên Lớp nhân vật (*Class*), Kỹ năng (*Ability*), Hiệu ứng (*Affliction*), Trang bị (*Item*), Địa danh và thuật ngữ Chế độ Đánh Theo Lượt để tiện tra Wiki / xây dựng nhân vật (*build*).
  - **`ENGLISH`:** Nguyên bản tiếng Anh gốc (nhấn **`F9`** bất kỳ lúc nào để lật đối chiếu nhanh 2 chiều Việt ↔ Anh).
- **Bảo toàn 100% lồng tiếng Anh (kể cả Watcher Nữ):** Game luôn giữ ngôn ngữ nền là `english` trong RAM và tích hợp bản vá dự phòng âm thanh (`GameResources.GetDialogueAudio`) giúp lồng tiếng Anh không bao giờ bị im tiếng trên các dòng thoại có bản Nữ tiếng Việt.
- **2 bộ phông chữ động Unity 2019.4 chuẩn bản địa (`fonts.bundle`) + Hỗ trợ tự thêm phông:**
  - **`Espinosa Nova (Việt hóa)` (Mặc định, tỷ lệ `1.00x`):** Phục dựng trực tiếp từ bộ phông gốc *Espinosa Nova* của Obsidian với đầy đủ **`134/134` ký tự tiếng Việt chuẩn UTF-8 NFC**, giữ nguyên chữ số thẳng hàng (*Lnums*), ghép chữ (*Ligatures*) và **chữ hoa đầu đoạn chạm khắc 2 màu (`CapitularIV`)** trên mọi chữ cái tiếng Việt có dấu (`Đ`, `Ở`, `Ấ`, `Ư`, `Ơ`...).
  - **`Be Vietnam Pro` (`SIL OFL 1.1`, tỷ lệ `0.87x`):** Phông chữ không chân thiết kế riêng cho tiếng Việt, sắc nét và dịu mắt ở mọi độ phân giải.
  - **Tự thêm phông chữ cá nhân:** Chỉ cần tạo thư mục bất kỳ trong `PoEVietHoa/fonts/<TênPhông>/` và thả các tệp `.ttf` hoặc `.otf` (`Regular.ttf`, `Bold.ttf`, `Italic.ttf`, `BoldItalic.ttf`...) — mod tự động biên dịch thành gói `AssetBundle` động trong RAM và hiện sẵn trong bảng **`Ctrl + F10`** (kèm thanh kéo cỡ chữ trực tiếp)!

---

## 2. Cấu trúc thư mục phát hành

- 📄 **`README.md`**: Tài liệu hướng dẫn cài đặt, phím tắt và thông tin bản quyền bạn đang đọc.
- 📁 **`Thư mục Việt Hóa/`**: Trọn bộ tệp cài đặt sẵn sàng chép thẳng vào thư mục gốc của game (chứa **0 tệp `.exe`**):
  - `winhttp.dll` & `doorstop_config.ini` — Trình nạp **UnityDoorstop v4.5.0** (x64).
  - `LICENSE` & `THIRD_PARTY_NOTICES.txt` — Giấy phép mã nguồn mở đầy đủ.
  - `PoEVietHoa/PoEVietHoa.dll` & `PoEVietHoa/0Harmony.dll` — Mod nạp RAM & thư viện Harmony.
  - `PoEVietHoa/poe_viethoa.pvh` — Gói dữ liệu hợp nhất `56.476` chuỗi (cả `VI100` & `VI50`).
  - `PoEVietHoa/config.ini` — Cấu hình chế độ, phông chữ, cỡ chữ và phím tắt.
  - `PoEVietHoa/fonts/EspinosaNova_VH/` & `PoEVietHoa/fonts/BeVietnamPro/` — Hai gói phông chữ động (`fonts.bundle` + `.ttf` + `font_manifest.json`).
- 📁 **`Tai_Lieu_Tra_Cuu/`**: Tài liệu tham khảo mở cho cộng đồng:
  - `TRA_CUU_THUAT_NGU_PILLARS_OF_ETERNITY.xlsx` — Bảng Excel đối chiếu song ngữ `EN | Bản 50 | Bản 100` đầy đủ.
  - `THU_VIEN_THUAT_NGU.json` — Từ điển thuật ngữ chuẩn hóa dạng JSON.
  - `HUONG_DAN_DICH_THUAT.md` — Quy chuẩn văn phong, xưng hô và quy tắc tách biệt Bản 50 / Bản 100.
  - `Ma_Nguon_CSharp/` — Toàn bộ mã nguồn mở C# của `PoEVietHoa.dll` kèm hướng dẫn biên dịch (`BUILD.md`).

---

## 3. Hướng dẫn cài đặt (3 bước — Không cần chạy `.exe`)

### Cách 1: Dành cho PC Windows (Steam / GOG / Epic Games)
1. Mở thư mục cài đặt gốc của ***Pillars of Eternity*** (nơi có tệp **`PillarsOfEternity.exe`** và thư mục **`PillarsOfEternity_Data`**).
2. Mở thư mục **`Thư mục Việt Hóa/`**, chọn **toàn bộ các tệp và thư mục bên trong** (`winhttp.dll`, `doorstop_config.ini`, `LICENSE`, `THIRD_PARTY_NOTICES.txt`, và thư mục `PoEVietHoa/`) rồi **chép thẳng** vào cạnh tệp **`PillarsOfEternity.exe`** *(nếu đang cập nhật từ bản cũ, chọn **Replace / Chép đè**)*.
3. Khởi động **`PillarsOfEternity.exe`** (hoặc bấm *Play* trên Steam / GOG / Epic) và thưởng thức!
   - Ở lần đầu tiên vào tới Menu chính, cửa sổ chọn nhanh sẽ tự động hiện lên **1 lần duy nhất** để bạn chọn **Chế độ (`TIẾNG VIỆT 100` / `TIẾNG VIỆT 50` / `ENGLISH`)** và **Phông chữ (`Espinosa Nova gốc Việt hóa` / `Be Vietnam Pro`)** rồi bấm **`Áp dụng & Lưu`**.

### Cách 2: Dành cho Steam Deck / Linux (qua Proton)
1. Chuyển sang **Desktop Mode** và mở thư mục cài đặt gốc của game (nơi có tệp **`PillarsOfEternity.exe`**).
2. Chép toàn bộ nội dung bên trong **`Thư mục Việt Hóa/`** (`winhttp.dll`, `doorstop_config.ini`, `LICENSE`, `THIRD_PARTY_NOTICES.txt`, `PoEVietHoa/`) vào cạnh tệp **`PillarsOfEternity.exe`**.
3. **Bước bắt buộc:** Mở **Steam → Properties (Thuộc tính) của Pillars of Eternity → General → Launch Options (Tùy chọn khởi chạy)** và dán chính xác dòng sau:
   ```bash
   WINEDLLOVERRIDES="winhttp=n,b" %command%
   ```
   *(Nếu thiếu dòng này, Proton sẽ dùng `winhttp.dll` mặc định của Wine và bỏ qua UnityDoorstop, khiến game vẫn hiển thị tiếng Anh gốc).*
4. Quay lại **Gaming Mode** và vào game như bình thường.
   - *(Mẹo cho Steam Deck)*: Bạn có thể gán một nút mặt lưng (`L4`/`R4` trong *Steam Input*) thành tổ hợp **`Ctrl + F10`** để mở bảng tùy chọn mọi lúc, hoặc chỉnh trực tiếp tệp `PoEVietHoa/config.ini`.

### Gỡ cài đặt (trả về nguyên bản 100%)
Bản mod **không chỉnh sửa bất kỳ tệp gốc nào của game**. Để gỡ sạch hoàn toàn, chỉ cần vào thư mục chứa `PillarsOfEternity.exe` và xóa:
- Thư mục **`PoEVietHoa/`**
- Các tệp **`winhttp.dll`**, **`doorstop_config.ini`**, **`LICENSE`**, **`THIRD_PARTY_NOTICES.txt`**
- *(Nếu dùng Steam Deck)*: Xóa dòng `WINEDLLOVERRIDES="winhttp=n,b" %command%` trong *Launch Options*.

---

## 4. Phím tắt & Tùy chỉnh trong game

| Phím tắt | Chức năng |
| :--- | :--- |
| **`Ctrl + F10`** | Mở / Đóng **Bảng Tùy chọn Việt hóa** ngay giữa lúc chơi: chuyển nóng giữa `TIẾNG VIỆT 100` / `TIẾNG VIỆT 50` / `ENGLISH`, đổi phông chữ, kéo thanh **Tỷ lệ cỡ chữ (`0.70x – 1.30x`)**, bật/tắt dòng thông báo VNT93 ở Menu chính và bấm **Lưu cấu hình**. |
| **`F9`** | Chuyển đổi nhanh 2 chiều giữa **bản Tiếng Việt đang dùng ↔ `ENGLISH`** để đối chiếu câu chữ gốc ngay lập tức. |
| **`F11`** | Tải lại nóng tệp `PoEVietHoa/poe_viethoa.pvh`, `config.ini` và quét lại thư mục phông `PoEVietHoa/fonts/` mà không cần thoát game. |
| **`ESC`** | Đóng nhanh bảng tùy chọn hoặc cửa sổ chọn lần đầu. |

- **Ghi chú kỹ thuật:** Nếu cần chẩn đoán hoặc kiểm tra trạng thái nạp phông/bản dịch, hãy xem tệp nhật ký được tự động tạo tại `PoEVietHoa/poe_viethoa.log`. Toàn bộ phím tắt và tỷ lệ phông cũng có thể chỉnh tay bằng Notepad trong tệp UTF-8 `PoEVietHoa/config.ini`.

---

## 5. Bản quyền Mã nguồn mở & Ghi công (Credits / Attribution)

- **Bản dịch tiếng Việt & Mod RAM `PoEVietHoa` (`MIT License`):** Dịch bởi **AI** — Hiệu chỉnh bởi **VNT93** (100% miễn phí). Toàn bộ mã nguồn C# mở và hướng dẫn tự biên dịch nằm tại `Tai_Lieu_Tra_Cuu/Ma_Nguon_CSharp/`. Xem toàn văn giấy phép tại `Thư mục Việt Hóa/LICENSE` và `Thư mục Việt Hóa/THIRD_PARTY_NOTICES.txt`.
- **UnityDoorstop v4.5.0 (`CC0 1.0 Universal / MIT`):** Tệp nạp `winhttp.dll` nguyên bản từ dự án mã nguồn mở **NeighTools/UnityDoorstop** (`https://github.com/NeighTools/UnityDoorstop`).
- **Lib.Harmony v2.3.3.0 (`MIT License`):** Thư viện `PoEVietHoa/0Harmony.dll` của **Andreas Pardeike** (`https://github.com/pardeike/Harmony`).
- **Be Vietnam Pro (`SIL Open Font License 1.1`):** Bộ phông chữ mã nguồn mở từ **Be Vietnam Pro Project Authors** (`https://github.com/bettergui/BeVietnamPro`, kèm nguyên bản `PoEVietHoa/fonts/BeVietnamPro/OFL.txt`).
- **Espinosa Nova (Việt hóa):** Phiên bản bổ sung dấu tiếng Việt phục vụ phi thương mại cho bản Việt hóa miễn phí *Pillars of Eternity*.

### Mẫu ghi công tiếng Anh để đăng kèm trên NexusMods (Description / Credits)
> **Credits & Open-Source License Notice:**
> - **Vietnamese Localization (`v1.0.0` — `56,476 / 56,476` strings, 100% Base + The White March I & II + Deadfire Pack + Turn-Based Mode v3.10.0):** Translated with AI assistance, edited and curated by **VNT93** (100% Free Localization). Full open-source C# mod code and build instructions are included in `Tai_Lieu_Tra_Cuu/Ma_Nguon_CSharp/` under the **MIT License**.
> - **Zero-Executable, 100% Offline RAM Loader:** Bundles unmodified **UnityDoorstop v4.5.0** (`winhttp.dll` by NeighTools, CC0 / MIT) and **Lib.Harmony v2.3.3.0** (`0Harmony.dll` by Andreas Pardeike, MIT), plus **Be Vietnam Pro** fonts (**SIL OFL 1.1**, `OFL.txt` included). Contains zero `.exe` files, zero nested archives, zero network connections, and makes zero modifications to vanilla game files.
