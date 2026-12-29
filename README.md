# Việt Hóa Pillars of Eternity (`v3.10.0`)

<p align="center">
  <img src="Hướng%20dẫn/Media/PoE1_VietHoa_Banner.png" alt="Việt Hóa Pillars of Eternity (VNT93)" width="100%">
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Phi%C3%AAn%20b%E1%BA%A3n-v3.10.0.90434.4-2ea44f?style=flat-square" alt="Phiên bản: v3.10.0.90434.4">
  <img src="https://img.shields.io/badge/T%C6%B0%C6%A1ng%20th%C3%ADch-v3.10.0%20%2B%20White%20March%20I%20%26%20II%20%2B%20TBM-0969da?style=flat-square" alt="Tương thích: v3.10.0 + White March I & II + TBM">
  <img src="https://img.shields.io/badge/%C4%90%E1%BB%99%20ph%E1%BB%A7-100%25%20%2856.476%20chu%E1%BB%97i%29-8250df?style=flat-square" alt="Độ phủ: 100% (56.476 chuỗi)">
  <img src="https://img.shields.io/badge/An%20to%C3%A0n-0%20.exe%20%E2%80%A2%20Kh%C3%B4ng%20s%E1%BB%ADa%20t%E1%BB%87p%20g%E1%BB%91c-1f883d?style=flat-square" alt="An toàn: 0 .exe • Không sửa tệp gốc">
  <img src="https://img.shields.io/badge/Ph%C3%A1t%20h%C3%A0nh-Mi%E1%BB%85n%20ph%C3%AD%20%E2%80%A2%20VNT93-d97706?style=flat-square" alt="Phát hành: Miễn phí • VNT93">
</p>

> [!IMPORTANT]
> **Dịch bởi AI — Hiệu chỉnh bởi VNT93.**  
> **Bản dịch này hoàn toàn miễn phí. Nếu bạn phải trả tiền để mua bản dịch này, bạn đã bị lừa.**

---

## 📊 Tổng quan nhanh

| Hạng mục | Thông tin |
| :--- | :--- |
| **Tựa game & DLC hỗ trợ** | ***Pillars of Eternity*** `v3.10.0` — **Base Game** + *The White March I & II* + *Deadfire Pack* + **Chế độ Đánh Theo Lượt (*Turn-Based Mode*)** |
| **Độ phủ bản dịch** | **`56.476 / 56.476` chuỗi (`100%`)** — `55.472` `.stringtable` + `630` bia mộ *BackerMemorials* + `374` tiêu đề *Credits* |
| **Chế độ & Xưng hô** | **`TIẾNG VIỆT 100`** • **`TIẾNG VIỆT 50`** • **`ENGLISH`** • **`6.094` cặp Nam/Nữ Watcher** (bảo toàn 100% lồng tiếng Anh) |
| **Phông chữ Tiếng Việt** | **`Espinosa Nova (Việt hóa)`** *(mặc định, có chữ hoa 2 màu `CapitularIV`)* & **`Be Vietnam Pro`** + **tự thêm phông `.ttf`/`.otf` & kéo cỡ chữ `0.70x–1.30x`** |
| **Kiểm định chất lượng** | `0` lỗi / `0` cảnh báo • `0` trùng trên `152/152` mục Glossary & `159/159` Bách khoa • `0` đứt gãy xưng hô trên `46.665` nhánh thoại (cả 4 chế độ) |
| **Cơ chế cài đặt** | UnityDoorstop v4.5.0 + Lib.Harmony • **0 tệp `.exe`** • 100% Offline • Không sửa bất kỳ tệp game gốc nào |

---

## ✨ Tính năng nổi bật

- **3 chế độ ngôn ngữ chuyển đổi tức thì (không cần khởi động lại):**
  - **`TIẾNG VIỆT 100` (Mặc định):** Việt hóa trọn vẹn cốt truyện, hội thoại, Lớp nhân vật, Kỹ năng, Trang bị, Địa danh và Bách khoa Eora sang tiếng Việt hiện đại, tự nhiên.
  - **`TIẾNG VIỆT 50`:** Việt hóa tự nhiên cốt truyện & hội thoại; giữ nguyên tên Lớp (*Class*), Kỹ năng (*Ability*), Hiệu ứng (*Affliction*), Trang bị (*Item*), Địa danh và cơ chế Đánh Theo Lượt bằng tiếng Anh (`15.448` mục phân tách riêng).
  - **`ENGLISH`:** Nguyên bản tiếng Anh gốc (bấm **`F9`** để lật đối chiếu 2 chiều ngay lập tức).
- **Bảo toàn 100% lồng tiếng Anh (kể cả Watcher Nữ):** Game giữ ngôn ngữ nền là `english` kết hợp vá dự phòng âm thanh `GameResources.GetDialogueAudio` để thoại Nữ tiếng Việt không bao giờ làm im tiếng lồng tiếng Anh.
- **2 bộ phông chữ chuẩn bản địa + Tự thêm phông cá nhân:**
  - **`Espinosa Nova (Việt hóa)`:** Phục dựng trực tiếp từ phông gốc của Obsidian đủ `134/134` ký tự tiếng Việt NFC, giữ nguyên chữ số thẳng hàng (*Lnums*), ghép chữ (*Ligatures*) và **chữ hoa mở đầu 2 màu `CapitularIV`** trên mọi chữ tiếng Việt có dấu (`Đ`, `Ở`, `Ấ`, `Ư`, `Ơ`...).
  - **`Be Vietnam Pro` (`SIL OFL 1.1`):** Không chân, sắc nét và dịu mắt ở mọi độ phân giải.
  - **Tự thêm phông:** Tạo thư mục `PoEVietHoa/fonts/<TênPhông>/` và thả các tệp `.ttf`/`.otf` (`Regular.ttf`, `Bold.ttf`, `Italic.ttf`...) — mod tự biên dịch và hiển thị ngay trong bảng **`Ctrl + F10`**.

---

## 📥 Hướng dẫn cài đặt

### Cách 1: PC Windows (Steam / GOG / Epic Games)
1. Mở thư mục cài đặt gốc của ***Pillars of Eternity*** (nơi chứa tệp **`PillarsOfEternity.exe`** và thư mục **`PillarsOfEternity_Data/`**).
2. Mở **`Thư mục Việt Hóa/`**, chọn **toàn bộ các tệp và thư mục bên trong** (`winhttp.dll`, `doorstop_config.ini`, `LICENSE`, `THIRD_PARTY_NOTICES.txt`, `PoEVietHoa/`) rồi **chép thẳng** vào cạnh **`PillarsOfEternity.exe`** *(chọn **Replace / Chép đè** nếu đang cập nhật)*.
3. Khởi động **`PillarsOfEternity.exe`** và thưởng thức! Ở lần vào Menu chính đầu tiên, cửa sổ chọn nhanh sẽ hiện **1 lần duy nhất** để bạn chọn chế độ & phông chữ rồi bấm **`Áp dụng & Lưu`**.

### Cách 2: Steam Deck / Linux (qua Proton)
1. Chuyển sang **Desktop Mode**, chép toàn bộ nội dung trong **`Thư mục Việt Hóa/`** vào cạnh tệp **`PillarsOfEternity.exe`**.
2. **Bước bắt buộc:** Mở **Steam → Properties của Pillars of Eternity → General → Launch Options** và dán chính xác dòng:
   ```text
   WINEDLLOVERRIDES="winhttp=n,b" %command%
   ```
3. Quay lại **Gaming Mode** và vào game. *(Có thể gán nút lưng `L4`/`R4` thành `Ctrl + F10` hoặc chỉnh trực tiếp tệp `PoEVietHoa/config.ini`).*

---

## ⌨️ Phím tắt & Tùy chỉnh trong game

| Phím tắt | Chức năng |
| :--- | :--- |
| **`Ctrl + F10`** | Mở / Đóng **Bảng Tùy chọn Việt hóa**: đổi nóng `TIẾNG VIỆT 100` / `TIẾNG VIỆT 50` / `ENGLISH`, đổi phông chữ, kéo thanh **Tỷ lệ cỡ chữ (`0.70x – 1.30x`)**, bật/tắt thông báo VNT93 ở Menu chính và bấm **Lưu cấu hình**. |
| **`F9`** | Chuyển đổi nhanh 2 chiều giữa **bản Tiếng Việt đang dùng ↔ `ENGLISH`**. |
| **`F11`** | Tải lại nóng `PoEVietHoa/poe_viethoa.pvh`, `config.ini` và quét lại thư mục `PoEVietHoa/fonts/` không cần thoát game. |
| **`ESC`** | Đóng nhanh bảng tùy chọn hoặc cửa sổ chọn lần đầu. |

- Tệp cấu hình: `PoEVietHoa/config.ini` • Nhật ký chẩn đoán: `PoEVietHoa/poe_viethoa.log`.

---

## 📁 Cấu trúc thư mục

```text
8 Pillars of Eternity/
├── README.md                                          # Tài liệu hướng dẫn cài đặt & sử dụng
├── .gitignore                                         # Cấu hình loại trừ nhật ký & tệp tạm
├── Thư mục Việt Hóa/                                  # Chép toàn bộ nội dung vào thư mục chứa PillarsOfEternity.exe
│   ├── winhttp.dll & doorstop_config.ini              # Trình nạp UnityDoorstop v4.5.0 (x64, 0 .exe)
│   ├── LICENSE & THIRD_PARTY_NOTICES.txt              # Giấy phép mã nguồn mở đầy đủ
│   └── PoEVietHoa/
│       ├── PoEVietHoa.dll & 0Harmony.dll              # Thư viện Việt hóa & Lib.Harmony 2.3.3.0
│       ├── poe_viethoa.pvh                            # Gói dữ liệu hợp nhất 56.476 chuỗi (~2,96 MB)
│       ├── config.ini                                 # Cấu hình chế độ, phông chữ, cỡ chữ & phím tắt
│       └── fonts/                                     # 2 bộ phông EspinosaNova_VH & BeVietnamPro (fonts.bundle + .ttf)
└── Hướng dẫn/
    ├── TRA_CUU_THUAT_NGU_PILLARS_OF_ETERNITY.xlsx     # Bảng Excel tra cứu đối chiếu song ngữ (7 tab liên kết)
    ├── THU_VIEN_THUAT_NGU.json                        # Từ điển chuẩn hóa 1.213 thuật ngữ Eora
    ├── HUONG_DAN_DICH_THUAT.md                        # Quy chuẩn văn phong, xưng hô & tách Bản 50 / Bản 100
    ├── Ma_Nguon_CSharp/                               # Mã nguồn mở C# đầy đủ kèm hướng dẫn biên dịch (BUILD.md)
    └── Media/
        └── PoE1_VietHoa_Banner.png                    # Ảnh giới thiệu tối giản (1300×372) cho GitHub
```

---

## 🗑️ Gỡ cài đặt (Trở về nguyên bản 100%)

Vào thư mục chứa `PillarsOfEternity.exe` và xóa:
- Thư mục `PoEVietHoa/`
- Các tệp `winhttp.dll`, `doorstop_config.ini`, `LICENSE`, `THIRD_PARTY_NOTICES.txt`
- *(Nếu dùng Steam Deck)*: Xóa dòng `WINEDLLOVERRIDES="winhttp=n,b" %command%` trong *Launch Options*.

---

<details open>
<summary><b>📝 Nhật ký phiên bản (Changelog)</b></summary>

- **`v3.10.0.90434.4 / v1.3.0` (29/12/2026):** Rà soát và chuẩn hóa xưng hô, vai vế thân tộc, ngôi 1/ngôi 2 số nhiều, phân nhánh giới tính và mạch đồ thị toàn diện theo bộ máy 16 ống kính (`1.434` đồ thị `.conversation` / `42.421` nút + `645` GUID `CharacterStats` + đối chiếu 4 gói ngôn ngữ gốc `DE`, `RU`, `KO`, `PL` qua phễu `O(1)` không tràn ngữ cảnh, `0` ký tự ngoại lai) ➔ **`139` bản vá chính xác trên `51` gói dữ liệu** (`84 CAO`, `53 TRUNG BÌNH`, `2 NHẸ`): triệt tiêu `100%` lỗi trộn đại từ nội dòng `tôi – ngươi` / `chúng tôi – ngươi` (`74` câu), chuẩn hóa `24` câu ngôi 2 số nhiều (`DE ihr/euch + RU вы`) và `15` câu ngôi 1 số nhiều loại trừ (`bọn ta / chúng tôi / chúng con`), sửa lỗi gọi sai giới tính nữ Hiệp sĩ Berath & thị kiến nhập hồn nữ trưởng làng Renengild, đồng bộ thứ bậc chị/em xuyên tệp (*Abrecan – Danna Doemenel*, *Grynde – Arda*, *Sîdha – Rîhenwn*, *Wymund* `"mợ"`), đồng bộ mật khẩu nghi lễ *Tu viện Trăng Rơi* (*Kaoto* `"Ta là Saman, Triều Dâng."`) và nâng cấp bộ phân tích ngoặc kép đa đoạn cho cổng QA mạch xưng hô 4 chế độ.
- **`v3.10.0.90434.3 / v1.2.0` (26/12/2026):** Hậu kiểm xưng hô, ngôi 2 số ít/số nhiều, giới tính ngôi thứ 3 và đồng âm UI toàn game bằng bản tiếng Nga chính thức từ game gốc (`50.611` chuỗi đối chiếu) qua quy trình 2 tầng có tường lửa **0-Cyrillic** (`1.768` ứng viên mở rộng ➔ **`21` bản vá chính xác trên `18` shard**, đồng bộ `100%` `Bản 100` / `Bản 50` / `FemaleText`, `0` ký tự Cyrillic rò rỉ); sửa chuẩn xác các lỗi ngôi 2 số nhiều (Bellasege, Durance, sát thủ Hội Chìa Khóa Chì, Devil of Caroc, Matron Beregan, Terenat, Gafonercos), giới tính ngôi 3 (`Fangs Hunter` nữ), thiếu nhánh nữ (Hiravias), ngoại lệ lệch thanh ghi đơn lẻ (Iovara tại Đảo Chôn Cất, Lord Byrnwigar, Edér, Zahua, Angry Townsman, Robed Man) và từ đồng âm UI trò ném dao *Orlan's Head* (`nothing` ➔ `khoảng không`).
- **`v1.1.0` (25/12/2026):** Dịch mới hoàn toàn `190/201` gói dữ liệu (`53.235` chuỗi, `94,3%` toàn game — toàn bộ phạm vi của `17/20` phiên dịch cũ từng chạm trần ngữ cảnh ở `v1.0.0`) theo kiến trúc 3 làn `O(1)` (`2.235` micro-batch độc lập, `0` lần nén ngữ cảnh, ngữ cảnh đỉnh chỉ `7,2%` trần); loại bỏ `100%` Hán-Việt cổ (`334 → 0`), `vị/viên` trước cấp bậc (`7 → 0`), chú thích tiếng Anh thừa trong ngoặc ở `Bản 100` (`14 → 0`), nâng số cặp xưng hô Nam/Nữ Watcher lên `6.103` cặp và đồng bộ lại từ điển JSON/Excel.
- **`v1.0.0` (09/12/2026):** Phát hành bản Việt hóa `100%` (`56.476` chuỗi) hỗ trợ Base Game + *The White March I & II* + *Turn-Based Mode*, 2 bộ phông `Espinosa Nova (Việt hóa)` & `Be Vietnam Pro`, tinh chỉnh căn chỉnh chữ hoa đầu dòng `CapitularIV` và khoảng cách dòng.

</details>

---

## ⚖️ Bản quyền Mã nguồn mở & Ghi công

- **Bản dịch Tiếng Việt & Mod `PoEVietHoa` (`MIT License`):** Dịch bởi **AI** — Hiệu chỉnh bởi **VNT93** (100% miễn phí; mã nguồn mở tại `Hướng dẫn/Ma_Nguon_CSharp/`).
- **UnityDoorstop v4.5.0 (`CC0 / MIT`):** Tệp `winhttp.dll` từ **NeighTools/UnityDoorstop** (`https://github.com/NeighTools/UnityDoorstop`).
- **Lib.Harmony v2.3.3.0 (`MIT License`):** Thư viện `0Harmony.dll` của **Andreas Pardeike** (`https://github.com/pardeike/Harmony`).
- **Be Vietnam Pro (`SIL Open Font License 1.1`):** *Be Vietnam Pro Project Authors* (`https://github.com/bettergui/BeVietnamPro`, kèm `OFL.txt`).
- **Espinosa Nova (Việt hóa):** Bổ sung dấu tiếng Việt phục vụ phi thương mại cho bản Việt hóa miễn phí *Pillars of Eternity*.
