# HƯỚNG DẪN DỊCH THUẬT & CHUẨN HÓA KỸ THUẬT
## Dự án Việt hóa *Pillars of Eternity* v3.10.0 (Base Game + The White March Part I & II + Turn-Based Mode)

> **Phiên bản game chuẩn:** `3.10.0` (Unity 2019.4.41f1 MonoBleedingEdge x64 — Base Game + `data_expansion1` + `data_expansion2` + Chế độ Theo lượt *Turn-Based Mode*)
> **Thư mục game gốc (100% Chỉ đọc — Read-Only):** `d:\Pillars of Eternity` *(TUYỆT ĐỐI không ghi, sửa, xóa bất kỳ tệp nào)*
> **Thư viện thuật ngữ chuẩn (Đồng bộ Đợt 1–4):** `Tai_Lieu_Tra_Cuu\THU_VIEN_THUAT_NGU.json` (`1.213` mục / 18 nhóm; `159/159` tiêu đề `cyclopedia` & `152/152` mục `Glossary.BuildEntries` sống duy nhất 100%) & `Tai_Lieu_Tra_Cuu\TRA_CUU_THUAT_NGU_PILLARS_OF_ETERNITY.xlsx` (7 trang liên kết)
> **Hai chế độ bản dịch song song:**
> - **`Bản 50`** *(Giữ thuật ngữ tra cứu)*: Dịch 100% cốt truyện, hội thoại, sách, nhật ký, mô tả chiêu/vật phẩm sang tiếng Việt sắc gọn; **giữ nguyên tiếng Anh** cho tên Lớp, Tộc, Văn hóa, Thuộc tính, Kỹ năng, Chiêu thức/Phép/Tài năng, Trạng thái bất lợi, Trang bị & Phù phép, Địa danh, Phe phái, thuật ngữ Chế độ Theo lượt (*Turn-Based Mode*) và các danh từ Lore cốt lõi của Eora.
> - **`Bản 100`** *(Thuần Việt toàn diện)*: Việt hóa trọn vẹn mọi thuật ngữ, địa danh, phe phái và danh từ thế giới quan có nghĩa sang **tiếng Việt hiện đại sáng rõ, không rậm Hán-Việt**; chỉ giữ nguyên tên riêng nhân vật/thần linh và từ conlang/sáng tạo đặc thù của Eora.

---

## 1. TRIẾT LÝ NGÔN NGỮ: "TIẾNG VIỆT HIỆN ĐẠI SẮC GỌN — NGƯỜI 20 TUỔI ĐỌC 1 LẦN LÀ HIỂU"

### 1.1 Năm nguyên tắc vàng bắt buộc
1. **Tiếng Việt hiện đại là ưu tiên số 1 (KHÔNG RẬM HÁN-VIỆT):**
   - Bất cứ khi nào tiếng Việt thông dụng diễn đạt đủ nghĩa, giàu hình ảnh và tự nhiên, **BẮT BUỘC dùng tiếng Việt hiện đại** thay vì chữ Hán-Việt nặng nề kiểu tiên hiệp/kiếm hiệp.
   - Mục tiêu kiểm chuẩn: **một người Việt 20 tuổi đọc một lần hiểu ngay lập tức**, không phải khựng lại đoán nghĩa.
   - Chỉ giữ các từ Hán-Việt quen thuộc trong đời sống/kỳ ảo phương Tây (*Hiệp sĩ, Pháp sư, Giáo sĩ, Đế chế, Cộng hòa, Lãnh chúa, Công tước, Giáo phái, Pháo đài, Nghi lễ, Hồn thuật*) khi chúng thật sự gọn và tự nhiên hơn mọi cách nói khác.
2. **Nhịp thoại sống động — Chống "dịch máy" (Anti-Translationese):**
   - Độ dài hội thoại tiếng Việt mục tiêu khoảng **1,10–1,13× độ dài ký tự tiếng Anh** — ngắn gọn, dứt khoát, có nhịp thở.
   - Cắt sạch các cấu trúc dịch từng chữ kiểu AI: không lạm dụng *"một cách..."*, *"Thế còn việc... thì sao?"*, *"Không thể... sao?"*, *"một trăm phần trăm là..."*, *"việc mà anh ấy đã làm"*.
   - Tách câu ghép tiếng Anh dài bằng dấu phẩy, gạch ngang (`—`) hoặc chấm câu rõ ràng.
3. **Phân tầng giọng nói & Không tự kiểm duyệt (Tiered Register & Zero Self-Censorship):**
   - *Pillars of Eternity* là thế giới kỳ ảo tăm tối, thực tế, đầy bi kịch và mâu thuẫn tôn giáo–chính trị. "Dễ hiểu" **KHÔNG** có nghĩa là pha ngôn ngữ mạng Gen Z (*"ảo ma"*, *"out trình"*, *"vãi chưởng"*).
   - **Tuyệt đối không làm mềm hay tự kiểm duyệt** lời chửi thề, giễu cợt thô tục hay hài đen có trong bản gốc tiếng Anh:
     - Giọng cộc cằn, cay độc, chửi bới thô bạo của **Durance** (*"whore"*, *"bastard"*, *"damn"* → dịch đúng sức nặng: *"con đĩ"*, *"thằng khốn"*, *"chết mẹ nó đi"* / *"mẹ kiếp"* — nhớ tránh từ cấm `chết tiệt`!).
     - Giọng bông đùa tục tĩu, dân dã của **Hiravias** và giọng chợ búa ngang ngược của **Iselmyr**.
     - Giọng mỉa mai sắc lạnh, bất cần của **Devil of Caroc**; giọng quê mùa thật thà, hài hước khô khan của **Edér**.
     - Đối lập hoàn toàn với giọng trang trọng tiết chế của **Aloth**, nhịp thơ u hoài của **Grieving Mother**, sự uy nghi lạnh lẽo nghìn năm của **Thaos**, và khẩu khí cổ xưa quyền uy của **11 vị Thần Eora**.
4. **Quy chuẩn chính tả & kiểu chữ (Typography):**
   - Mã hóa **UTF-8 NFC** chuẩn (tuyệt đối không dùng tổ hợp NFD rời dấu).
   - Đặt dấu thanh kiểu mới thống nhất: **`hóa`**, **`thủy`**, **`tòa`**, **`khóa`**, **`túy`**, **`hòa`**, **`loại`**, **`quả`**.
   - Dùng ngoặc kép tiêu chuẩn **`"..."`** (tuyệt đối không dùng `« ... »`).
   - Dấu chấm/phẩy logic đặt **ngoài** dấu nháy đơn đóng (`'.` / `',`), tuân theo chuẩn trình bày dự án.
5. **Tách bạch ngôi xưng Giao diện Hệ thống vs. Nhập vai:**
   - **Giao diện hệ thống thuần túy** (Menu, Cài đặt, Hướng dẫn, Thẻ chỉ số/kỹ năng, Tooltip, Bách khoa *Cyclopedia*, Lời dẫn sự kiện tương tác *Scripted Interactions*): luôn gọi người chơi là **`bạn`**.
   - **Hội thoại, Nhật ký, Thư từ, Độc thoại nhân vật**: luôn dùng đúng đại từ theo tính cách, vai vế, giới tính Người Nhìn Hồn (*Watcher*) và mức độ thân–thù (xem Mục 3 & 4).

---

### 1.2 Bảng Cấm Hán-Việt Rậm & Cấm Dịch Máy (Bắt buộc tuân thủ 100%)

#### A. Bốn cụm dịch máy CẤM TUYỆT ĐỐI (Hard-Banned MT Calques)
| Cụm CẤM TUYỆT ĐỐI | Lý do cấm | Cách thay thế tự nhiên theo ngữ cảnh |
|---|---|---|
| **`chết tiệt`** | Sáo rỗng kiểu phụ đề dịch máy cho *damn / damned / bloody*. | `khốn kiếp`, `chết bầm`, `mẹ kiếp`, `khỉ thật`, `đáng nguyền rủa`, `quỷ tha ma bắt`, `chó chết` (tùy giọng nhân vật). |
| **`quái gì`** / **`cái quái`** | Rập khuôn dịch máy cho *what the hell / what on earth*. | `cái gì thế này`, `chuyện gì vậy`, `cái thứ gì`, `mày nói cái đếch gì thế`, `thế quỷ nào`, `chuyện gì đang xảy ra`. |
| **`vị` / `viên`** trước cấp bậc quân đội, cận vệ, sĩ quan | Lỗi dịch máy *a captain / the guard / the marshal*. | Bỏ thẳng `vị/viên`: viết **`Đội trưởng`**, **`Thống chế`**, **`Lính gác`**, **`Sĩ quan`**, **`Tướng quân`**, **`Cận vệ`**, **`Kỵ sĩ`**, **`Hiệp sĩ`** (chỉ dùng `vị` cho Thần linh: *vị thần*, *các vị thần*). |
| Filler dịch word-by-word: **`Thế còn việc... thì sao`**, **`một cách [tính từ]`**, **`Không thể... sao?`**, **`một trăm phần trăm là...`** | Làm câu dài lê thê, mất nhịp thoại tự nhiên. | Viết thẳng: *"Còn chuyện... thì sao?"*, bỏ *"một cách"* (dùng thẳng trạng từ/cụm ngắn: *lặng lẽ*, *dứt khoát*, *đầy cay độc*), *"Không ... được à?"*, *"Chắc chắn là..."*. |

#### B. Bảng Thay Thế Hán-Việt Nặng / Cổ Phong (Anti-Sino-Vietnamese Table)
| Tránh dùng (Hán-Việt nặng / Kiếm hiệp) | **Nên dùng (Tiếng Việt hiện đại sắc gọn)** | Ghi chú ngữ cảnh trong *Pillars of Eternity* |
|---|---|---|
| `thiên hạ` / `nhân thế` / `trần thế` / `phàm trần` | **`thế gian`** / **`cõi sống`** / **`đời này`** / **`người trần`** | Chỉ giữ *người trần* khi Thần linh nói với phàm nhân; tránh *phàm trần*, *trần thế*. |
| `vạn vật` | **`muôn loài`** / **`mọi thứ`** / **`mọi sinh vật`** | Dùng cho Druid, triết lý tự nhiên, thần linh. |
| `thống khổ` / `khổ ải` | **`đau đớn`** / **`nỗi đau`** / **`khổ sở`** / **`dằn vặt`** | Đặc biệt khi dịch lời Zahua (Nalpazca Monk) & Grieving Mother. |
| `đại họa` / `kiếp nạn` | **`tai họa`** / **`thảm họa`** / **`tai ương`** | Dùng cho *Waidwen's Legacy* / *Hollowborn* / chiến tranh. |
| `hào hoa` / `phong nhã` | **`bóng bẩy`** / **`lịch thiệp`** / **`sang trọng`** | Tả quý tộc Aedyr, Vailian, Defiance Bay. |
| `hồn phách tiêu tán` / `hồn phi phách tán` | **`linh hồn tan rã`** / **`tan biến`** / **`vỡ vụn`** | Trong Eora, linh hồn là *essence* (tinh chất) vỡ ra hoặc về Bánh xe Berath. |
| `tà ma ngoại đạo` / `yêu nghiệt` | **`tà giáo`** / **`quái vật`** / **`thứ ghê tởm`** / **`kẻ dị giáo`** | Phù hợp thế giới thực tế của Eora, tránh mùi tiên hiệp. |
| `Quán Hồn Giả` / `Thủ Vọng Giả` | **`Người Nhìn Hồn`** (`Bản 100`) / **`Watcher`** (`Bản 50`) | Thuật ngữ trung tâm nhất của game — phải đọc 1 lần hiểu ngay! |
| `Vô Hồn Nhi` / `Không Hồn Giả` | **`Trẻ Vô hồn`** (`Bản 100`) / **`Hollowborn`** (`Bản 50`) | Trẻ sinh ra không có linh hồn. |
| `Linh Hồn Công Học` / `Tâm Hồn Thuật` | **`Hồn thuật`** (`Bản 100`) / **`Animancy`** (`Bản 50`) | Khoa học nghiên cứu & thao tác linh hồn. |
| `bản tọa` / `tại hạ` / `các hạ` / `lệnh tôn` / `tiểu tử` | **`ta`** / **`tôi`** / **`ngài`** / **`ông`** / **`cậu nhóc`** | Tuyệt đối cấm xưng hô kiếm hiệp. |
| `mục quang` / `nhãn thần` | **`ánh mắt`** / **`cái nhìn`** | Lời dẫn hành động trong hội thoại. |
| `huyết sắc` / `huyết hải` / `sát phạt` | **`đỏ máu`** / **`biển máu`** / **`chém giết`** | Tả chiến trận, Skaen, chiến trường Dyrwood. |
| `vẫn lạc` / `tử vong` / `bỏ mạng nơi sa trường` | **`chết`** / **`gục xuống`** / **`ngã xuống`** / **`tử trận`** | Tùy sắc thái bi tráng hay đời thường. |
| `thần thông` / `pháp bảo` / `kỳ trân dị bảo` | **`năng lực`** / **`phép thuật`** / **`cổ vật`** / **`báu vật`** | Không dùng từ vựng tu tiên. |
| `tuyệt đối trung thành một cách mù quáng` | **`mù quáng phục tùng`** / **`nghe lệnh răm rắp`** | Cắt filler, gọn hơn 40%. |
| `khế ước linh hồn` / `trói buộc linh hồn` | **`gắn hồn`** (`Soulbound`) / **`lời thề`** | `Soulbound` = `Gắn hồn` trong `Bản 100`. |
| `Vô Nhãn Giả` | **`Kẻ Không Mắt`** (`Bản 100`) / **`The Eyeless`** (`Bản 50`) | Chủng tộc khổng lồ cổ đại trong *The White March Part II*. |
| `Thương tổn` / `Tạo thành sát thương` | **`Sát thương`** / **`Gây sát thương`** | Ngôn ngữ cơ chế chiến đấu hiện đại. |
| `Thập toàn` / `Cực phẩm` / `Thần phẩm` (phẩm chất đồ) | **`Tốt`** (`Fine`) / **`Xuất sắc`** (`Exceptional`) / **`Tuyệt hảo`** (`Superb`) / **`Huyền thoại`** (`Legendary`) / **`Thần thoại`** (`Mythic`) | Sạch, rõ bậc sức mạnh trang bị trong `Bản 100`. |

---

### 1.3 Bảng Đối Chiếu Thực Chiến (Đạt vs. Chưa đạt trong *Pillars of Eternity*)

| Ngữ cảnh | Bản gốc tiếng Anh (`en`) | Chưa đạt (Rậm Hán-Việt / Dịch máy) | **ĐẠT (Đúng chuẩn dự án)** |
|---|---|---|---|
| **Edér** *(lính cựu chiến binh quê mùa)* | `"The Dozens. Pretty sure you won't find one among them who stood within a hundred miles of that bridge when the Godhammer went off."` | *"Nhóm Mười Hai. Khá chắc chắn rằng ngươi sẽ không tìm thấy một ai trong số bọn họ từng đứng trong phạm vi một trăm dặm quanh cây cầu đó khi Thần Chùy phát nổ."* | **`Bản 50`:** *"Bọn The Dozens ấy à. Tôi cá là chẳng có mống nào trong lũ đó từng đứng cách cây cầu ấy nổi trăm dặm lúc quả Godhammer nổ đâu."*<br>**`Bản 100`:** *"Bọn Hội Mười Hai ấy à. Tôi cá là chẳng có mống nào trong lũ đó từng đứng cách cây cầu ấy nổi trăm dặm lúc quả Búa Diệt Thần nổ đâu."* |
| **Durance** *(cay độc, thô tục — KHÔNG kiểm duyệt)* | `"I swear before the whore that is Magran no harm will come to you in her shadow, if that's enough of a promise for you."` | *"Ta thề trước kẻ bất lương là Magran rằng sẽ không có tổn hại nào xảy đến với ngươi dưới bóng của bà ta..."* | *"Ta thề trước con điếm Magran rằng dưới bóng mụ sẽ chẳng ai đụng vào sợi lông của ngươi đâu, nếu lời hứa đó đủ cho ngươi yên tâm."* |
| **Grieving Mother** *(nhịp thơ ám ảnh)* | `"The storm that brushed you... did its screaming wake you from your mind's cradle?"` | *"Cơn bão đã chạm vào bạn... tiếng la hét của nó có đánh thức bạn khỏi chiếc nôi của tâm trí không?"* | *"Cơn bão từng lướt qua cậu... tiếng gào thét của nó đã đánh thức cậu khỏi chiếc nôi tâm trí phải không?"* *(Nữ Watcher: `cô`)* |
| **Thaos** *(uy nghiêm, lạnh lẽo cổ xưa)* | `"Indeed, you must care little for obedience, judging by the company you keep."` | *"Thật vậy, ngươi chắc hẳn ít quan tâm đến sự vâng lời một cách đáng kể, xét theo nhóm người ngươi giữ bên cạnh."* | *"Quả nhiên, nhìn đám người đi cùng ngươi là biết ngươi chẳng coi trọng sự phục tùng là mấy."* |
| **Mô tả chiêu thức (`Bản 50` vs `Bản 100`)** | `Whenever the Fighter scores a Crit with a melee weapon, the target is knocked Prone for 2 rounds.` | `Bất cứ khi nào Chiến Sĩ đạt được Bạo Kích bằng vũ khí cận chiến, mục tiêu bị rơi vào trạng thái Phủ Phục trong 2 hồi.` | **`Bản 50`:** `Mỗi khi Fighter đánh Crit bằng vũ khí cận chiến, mục tiêu bị Prone trong 2 vòng.`<br>**`Bản 100`:** `Mỗi khi Chiến binh đánh Chí mạng bằng vũ khí cận chiến, mục tiêu bị Quật ngã trong 2 vòng.` |

---

## 2. RANH GIỚI TUYỆT ĐỐI GIỮA `Bản 50` VÀ `Bản 100`

Mọi thuật ngữ chính thức đều lấy từ **`THU_VIEN_THUAT_NGU.json`**. Cả hai bản đều dùng **100% câu văn, ngữ pháp và giọng thoại tiếng Việt tự nhiên giống hệt nhau**; sự khác biệt nằm hoàn toàn ở nhóm danh từ tra cứu dưới đây:

| Nhóm nội dung | Quy tắc **`Bản 50`** (Giữ thuật ngữ tra cứu Wiki/Build EN) | Quy tắc **`Bản 100`** (Việt hóa 100% — Không rậm Hán-Việt) |
|---|---|---|
| **1. Lớp nhân vật** (`Classes`) | **Giữ nguyên tiếng Anh**: `Fighter`, `Rogue`, `Priest`, `Wizard`, `Barbarian`, `Ranger`, `Druid`, `Paladin`, `Monk`, `Cipher`, `Chanter`. | **Việt hóa hoàn toàn**: `Chiến binh`, `Đạo tặc`, `Giáo sĩ`, `Pháp sư`, `Cuồng chiến`, `Thợ săn`, `Pháp sư Tự nhiên`, `Hiệp sĩ Tuyên thệ`, `Võ sư`, `Nhà Tâm thuật`, `Người Ngâm sử`. |
| **2. Chủng tộc & Phân tộc** (`Races` / `Subraces`) | **Giữ nguyên tiếng Anh**: `Human` (`Meadow Folk`, `Ocean Folk`, `Savannah Folk`), `Elf` (`Wood Elf`, `Pale Elf`), `Dwarf` (`Mountain Dwarf`, `Boreal Dwarf`), `Aumaua` (`Coastal/Island Aumaua`), `Orlan` (`Hearth/Wild Orlan`), `Godlike` (`Death/Fire/Moon/Nature/Avian Godlike`). | **Việt hóa phần có nghĩa, giữ tên tộc gốc Eora (`Aumaua`, `Orlan`)**: `Con người` (`Dân Thảo nguyên`, `Dân Biển cả`, `Dân Xavan`), `Tiên tộc` (`Tiên Rừng`, `Tiên Trắng`), `Người Lùn` (`Người Lùn Núi`, `Người Lùn Phương Bắc`), `Người Aumaua` (`Aumaua Duyên hải`, `Aumaua Hải đảo`), `Người Orlan` (`Orlan Định cư`, `Orlan Hoang dã`), `Người Dấu Thần` (`Dấu Thần Chết / Lửa / Trăng / Tự nhiên / Chim`). |
| **3. Văn hóa & Xuất thân** (`Cultures` / `Backgrounds`) | **Giữ nguyên tiếng Anh**: `Aedyr`, `Deadfire Archipelago`, `Ixamitl Plains`, `Old Vailia`, `Rauatai`, `The Living Lands`, `The White that Wends`; `Aristocrat`, `Colonist`, `Dissident`, `Drifter`, `Mercenary`, `Mystic`, `Slave`... | **Việt hóa phần có nghĩa, giữ tên vùng đất sáng tạo**: `Aedyr`, `Quần đảo Deadfire`, `Đồng bằng Ixamitl`, `Vailia Cổ`, `Rauatai`, `Miền Đất Sống`, `Băng Nguyên Trắng`; `Quý tộc`, `Dân khai hoang`, `Kẻ bất đồng chính kiến`, `Kẻ lang thang`, `Lính đánh thuê`, `Nhà huyền bí`, `Nô lệ`... |
| **4. Thuộc tính, Phòng thủ, Kỹ năng & Tính cách** | **Giữ nguyên tiếng Anh**: `Might`, `Constitution`, `Dexterity`, `Perception`, `Intellect`, `Resolve`; `Deflection`, `Fortitude`, `Reflex`, `Will`; `Stealth`, `Athletics`, `Lore`, `Mechanics`, `Survival`; `Accuracy`, `Endurance`, `Health`, `Damage Reduction`, `Concentration`, `Interrupt`, `Recovery`; 10 Dispositions (`Benevolent`, `Cruel`, `Clever`, `Stoic`...). | **Việt hóa 100%, tuyệt đối không trùng tên**: `Sức mạnh`, `Thể chất`, `Nhanh nhẹn`, `Nhận thức`, `Trí tuệ`, `Bản lĩnh`; `Gạt đòn`, `Chịu đựng`, `Phản xạ`, `Ý chí`; `Ẩn nấp`, `Thể lực`, `Học thức`, `Cơ khí`, `Sinh tồn`; `Độ chính xác`, `Sức bền`, `Sinh lực`, `Giảm sát thương`, `Tập trung`, `Ngắt đòn`, `Hồi nhịp`; 10 Tính cách (`Nhân hậu`, `Tàn nhẫn`, `Khôn khéo`, `Điềm tĩnh`...). |
| **5. Chế độ Theo lượt** (`Turn-Based Mode` — v3.10.0) | **Giữ nguyên tiếng Anh các từ khóa hệ thống**: `Turn-Based Mode`, `Initiative`, `Standard Action`, `Free Action`, `Cast Action`, `Delay Turn` (câu mô tả/giao diện xung quanh dịch tiếng Việt tự nhiên). | **Việt hóa hoàn toàn**: `Chế độ Theo lượt`, `Thứ tự lượt` *(số thấp đi trước!)*, `Hành động Chính`, `Hành động Tự do`, `Hành động Niệm phép`, `Hoãn lượt`. |
| **6. Chiêu thức, Phép, Tài năng, Trạng thái bất lợi** | **Giữ nguyên tên tiếng Anh** (`Fireball`, `Knock Down`, `Sneak Attack`, `Spiritshift`, `Soul Whip`, `Blinded`, `Paralyzed`, `Prone`, `Flanked`, `Stunned`, `Maimed`...). **Phần mô tả tác dụng dịch 100% tiếng Việt.** | **Việt hóa cả tên lẫn mô tả** (`Cầu Lửa`, `Quật Ngã`, `Đánh Lén`, `Hóa Thú`, `Roi Linh Hồn`, `Mù lòa`, `Tê liệt`, `Bị quật ngã`, `Bị kẹp sườn`, `Choáng váng`, `Trọng thương`...). |
| **7. Trang bị, Vũ khí, Giáp, Phù phép & Vật phẩm Gắn hồn** | **Giữ nguyên tên vật phẩm, loại vũ khí/giáp, bậc phẩm chất & phù phép**: `Great Sword`, `Arquebus`, `Plate Armor`, `Fine`, `Exceptional`, `Superb`, `Legendary`, `Mythic`, `Durgan-Reinforced`, `Soulbound`, `Burning Lash`, `Spellbind`, `Spell Holding`, `Spell Striking`, `Spellchance`, `Spellstamina`. **Mô tả & lore dịch tiếng Việt.** | **Việt hóa trọn vẹn**: `Đại kiếm`, `Súng hỏa mai`, `Giáp tấm`, `Tốt`, `Xuất sắc`, `Tuyệt hảo`, `Huyền thoại`, `Thần thoại`, `Gia cố thép Durgan`, `Gắn hồn`, `Đòn phụ Lửa`, `Gắn phép`, `Trữ phép`, `Đánh kích phép`, `Xác suất kích phép`, `Kích phép theo Sức bền`. Giữ tên riêng người/thần trong tên đồ (*Búa của Abydon*, *Lưỡi kiếm Thánh Ydwen*). |
| **8. Địa danh, Hầm ngục & Phe phái** | **Giữ nguyên tiếng Anh**: `Gilded Vale`, `Defiance Bay`, `Copperlane`, `Ondra's Gift`, `First Fires`, `Brackenbury`, `Heritage Hill`, `Caed Nua`, `Endless Paths of Od Nua`, `Twin Elms`, `Sun in Shadow`, `White March`, `Stalwart Village`, `Durgan's Battery`, `Abbey of the Fallen Moon`, `Knights of the Crucible`, `The Dozens`, `House Doemenel`, `Dunryd Row`, `Leaden Key`... | **Dịch hết phần có nghĩa, giữ tên địa danh/người không dịch nghĩa**: `Thung lũng Mạ Vàng`, `Vịnh Kháng Cự`, `Phố Đồng`, `Quà của Ondra`, `Khu Lửa Đầu`, `Brackenbury`, `Đồi Di Sản`, `Caed Nua`, `Đường Hầm Vô Tận Od Nua`, `Song Du`, `Mặt Trời Trong Bóng Tối`, `Vùng Biên Trắng`, `Làng Stalwart`, `Pháo đài Durgan`, `Tu viện Trăng Rơi`, `Hiệp sĩ Lò Luyện`, `Hội Mười Hai`, `Gia tộc Doemenel`, `Phố Dunryd`, `Chìa Khóa Chì`... |
| **9. Danh từ Lore cốt lõi của Eora** | **Giữ nguyên tiếng Anh**: `Watcher`, `Hollowborn`, `Animancy`, `Animancer`, `Adra`, `Bîaŵac`, `Engwithan`, `Leaden Key`, `Saint's War`, `Waidwen's Legacy`, `Berath's Wheel`, `Godhammer`, `The Eyeless`, `Kith`, `Soulbound`. | **Việt hóa danh từ có nghĩa**: `Người Nhìn Hồn`, `Trẻ Vô hồn`, `Hồn thuật`, `Nhà Hồn thuật`, `Chìa Khóa Chì`, `Chiến tranh Thánh nhân`, `Di chứng Waidwen`, `Bánh xe Berath`, `Búa Diệt Thần`, `Kẻ Không Mắt`, `các tộc người` (`Kith`), `Gắn hồn`. **Giữ nguyên từ sáng tạo/conlang & tên riêng**: `Eora`, `Dyrwood`, `Aedyr`, `Readceras`, `Eir Glanfath`, `Engwith`, `Caed Nua`, `Adra`, `Bîaŵac`, tên 11 vị Thần (`Eothas`, `Berath`, `Skaen`, `Wael`...), tên nhân vật (`Edér`, `Aloth`...) và từ ngoại ngữ Eora (`estramor`, `aimico`/`aimica`, `ac`, `thayn`/`thaynu`, `fercönyng`, `gréf`, `mestre`, `cirono`, `brîshalgwin`, tên quái vật gốc như `Xaurip`, `Vithrack`, `Skuldr`, `Stelgaer`, `Delemgan`, `Pŵgra`, `Cean Gŵla`, `Lagufaeth`, `Maegfolc`, `Wicht`). |

### Ví dụ đối chiếu song song 3 cột (`English` → `Bản 50` → `Bản 100`)

1. **Chế độ Theo lượt (`cyclopedia.stringtable[346]`):**
   - **EN:** `"In turn-based mode, Initiative is used to determine who will act first in the turn order. A Free action does not use a character's action point."`
   - **`Bản 50`:** `"Trong Turn-Based Mode, Initiative quyết định ai hành động trước trong thứ tự lượt. Một Free Action không tốn điểm hành động của nhân vật."`
   - **`Bản 100`:** `"Trong Chế độ Theo lượt, Thứ tự lượt quyết định ai hành động trước. Một Hành động Tự do không tốn điểm hành động của nhân vật."`
2. **Hội thoại chứa Lore Eora:**
   - **EN:** `"A Watcher in the Dyrwood? After Waidwen's Legacy and all the Hollowborn, folks around Gilded Vale don't trust animancy or the Leaden Key."`
   - **`Bản 50`:** `"Một Watcher ở Dyrwood sao? Sau Waidwen's Legacy và bao nhiêu đứa Hollowborn, dân quanh Gilded Vale chẳng tin Animancy hay đám Leaden Key đâu."`
   - **`Bản 100`:** `"Một Người Nhìn Hồn ở Dyrwood sao? Sau Di chứng Waidwen và bao nhiêu đứa Trẻ Vô hồn, dân quanh Thung lũng Mạ Vàng chẳng tin Hồn thuật hay đám Chìa Khóa Chì đâu."`

---

## 3. QUY TẮC XƯNG HÔ HAI GIỚI (`DefaultText` vs `FemaleText`) & ĐẢO XƯNG HÔ KHI TRỞ MẶT (`HOSTILITY_FLIP`)

### 3.1 Cơ chế `DefaultText` (Watcher Nam) và `FemaleText` (Watcher Nữ) của Engine
- Khác với các game dùng thẻ `{mf|Nam|Nữ}`, engine *Pillars of Eternity* lưu hai trường XML song song trong mỗi `<Entry>` của tệp `.stringtable`:
  - **`<DefaultText>`**: Hiển thị khi Người Nhìn Hồn (*Watcher*) là **Nam** (và làm mặc định nếu `<FemaleText>` rỗng).
  - **`<FemaleText>`**: Hiển thị khi Người Nhìn Hồn (*Watcher*) là **Nữ**.
- **QUY TẮC BẮT BUỘC KHI DỊCH HỘI THOẠI:**
  1. **Chủ động điền `<FemaleText>` ngay cả khi bản tiếng Anh để trống `<FemaleText>`!** Vì tiếng Anh chỉ dùng `"you"` chung cho cả hai giới (nên bản gốc chỉ có ~495 dòng khác nhau ở `FemaleText`), nhưng tiếng Việt phân biệt rõ `anh / cô`, `ông / bà`, `chàng / nàng`, `Ngài / Phu nhân`, `anh bạn / cô bạn`, `thằng nhãi / con ranh`, `aimico / aimica`, `thayn / thaynu`.
  2. **Khi nào CẦN điền `<FemaleText>` khác `<DefaultText>`:** Bất cứ khi nào câu dịch chứa đại từ/danh xưng phụ thuộc giới tính của Người Nhìn Hồn (người nói gọi Watcher là `anh`/`cô`, `cậu`/`cô`, `ông`/`bà`, `chàng`/`nàng`, `thằng`/`con`, hoặc Watcher tự xưng `anh`/`chị` với trẻ nhỏ, hoặc NPC nhắc ngôi thứ 3 về Watcher là `hắn`/`ả`, `anh ta`/`cô ta`).
  3. **Khi nào ĐƯỢC ĐỂ `<FemaleText>` giống `<DefaultText>` (hoặc rỗng):**
     - Lời dẫn chuyện thuần túy, Giao diện, Tooltip, Sách không nhắc giới tính Watcher (dùng `bạn`).
     - Câu thoại dùng đại từ hoàn toàn trung tính giới tính (`tôi – ngài`, `ta – ngươi`, `tôi – bạn`, `Người Nhìn Hồn` / `Watcher`, `Lãnh chúa` nếu dùng chung, hoặc lời thoại giữa 2 NPC với nhau không nhắc tới Watcher).
  4. **Yêu cầu kỹ thuật âm thanh lồng tiếng:** Mod C# (`LocalizationPatches.cs`) giữ nguyên hành vi `FemaleVersionExists` và luôn fallback âm thanh lồng tiếng (`.ogg`/`.wem`) từ nhánh mặc định khi bản gốc chưa có file thu âm riêng cho Nữ Watcher — dịch giả **yên tâm điền `<FemaleText>` thoải mái cho mọi câu cần phân giới tính mà không lo mất giọng lồng tiếng!**

### 3.2 Quy tắc Đảo Xưng Hô khi Trở Mặt (`HOSTILITY_FLIP`)
Các gói ngữ cảnh từ `@extractor` (`01_extracted/context_packets/*.json`) gắn cờ **`HOSTILITY_FLIP`** ngay tại mọi node có script `SetIsHostile`, `SetTeamRelationship`, đe dọa vũ lực hoặc phản bội. Khi gặp cờ **`HOSTILITY_FLIP`** (hoặc lựa chọn `[Tấn công]` / `[Đe dọa]` / xúc phạm nặng), xưng hô **PHẢI CHUYỂN NHỊP DỨT KHOÁT NGAY LẬP TỨC**:

| Kiểu nhân vật nói chuyện | Trước `HOSTILITY_FLIP` (Thân / Trung lập) | Sau `HOSTILITY_FLIP` (Thù địch / Chuẩn bị đánh) |
|---|---|---|
| **Bình dân, lính đánh thuê, cướp, thảo khấu, nhân vật nóng nảy** *(Calisca, Devil of Caroc, Hiravias, cướp đường, dân nổi loạn)* | `tôi` – `anh / cô` (hoặc `cậu / cô`) | **`tao` – `mày`** (hoặc `thằng khốn` / `con khốn`!) |
| **Quý tộc, Giáo sĩ, Pháp sư, Sĩ quan, Địch thủ trọng thể** *(Lord Raedric, Thaos, Lady Webb, Concelhaut, Llengrath, Kaoto, Aloth, Pallegina)* | `tôi` – `anh / cô / Ngài` | **`ta` – `ngươi`** (lạnh lẽo, cắt đứt lễ nghi!) |
| **Durance** *(cay độc sẵn từ đầu)* | `ta` – `ngươi` (lúc dịu lại: `ta` – `cậu / cô`) | **`ta` – `ngươi`** / **`tao` – `mày`** kèm lời rủa sắc lạnh |
| **Thần linh Eora** *(11 vị Thần)* | `ta` – `ngươi` / `Người Nhìn Hồn` (Hylea dịu: `con` / `người`) | **`ta` – `ngươi`** (bề trên tuyệt đối, lạnh lùng phán xét) |
| **Lời đáp của Người Nhìn Hồn (Player)** | `tôi` – `anh / cô / ông / bà / ngài` | **`ta` – `ngươi`** (nghiêm nghị/anh hùng) hoặc **`tao` – `mày`** (cục súc/đáp trả bọn cướp, *Aggressive / Cruel*) |

---

## 4. MA TRẬN GIỌNG ĐIỆU & XƯNG HÔ TOÀN DIỆN (11 ĐỒNG HÀNH + NPC TRỌNG TÂM + 11 VỊ THẦN)

> **Quy ước đọc bảng:**
> - **M (Nam Watcher)** = ghi vào `<DefaultText>` | **F (Nữ Watcher)** = ghi vào `<FemaleText>`.
> - Ký hiệu **`X / Y`** nghĩa là: **`X`** = tự xưng của nhân vật nói; **`Y`** = cách gọi Watcher.
> - **Watcher đáp lại:** luôn xem ngữ cảnh lựa chọn tính cách (`Benevolent / Diplomatic` thì lịch sự hơn; `Aggressive / Cruel` thì gắt hơn sang `ta–ngươi` hoặc `tao–mày`).

### 4.1 Toàn bộ 11 Bạn Đồng Hành (Base Game 8 + White March 3)

| Nhân vật *(Giới tính / Lớp / Tộc)* | Giọng điệu, từ vựng & lưu ý đặc thù | Thân thiện (`Friendly`)<br>*(Nam M \| Nữ F)* | Trung lập (`Neutral`)<br>*(Nam M \| Nữ F)* | Thù địch / Căng thẳng (`Hostile`)<br>*(Nam M \| Nữ F)* | Watcher đáp lại *(Thân / Thường / Căng)* |
|---|---|---|---|---|---|
| **1. Edér**<br>*(Nam / Fighter / Meadow Folk — Dyrwood)* | Mộc mạc kiểu nông dân cựu binh từng đánh trận *Saint's War*, hài hước khô khan, trung nghĩa, thích vuốt ve thú dữ, mang mặc cảm vì theo Eothas. Câu ngắn, đời thường, không hoa mỹ. | **M:** `tôi` – `cậu` / `anh bạn`<br>**F:** `tôi` – `cô` / `bạn tôi` | **M:** `tôi` – `anh` / `cậu`<br>**F:** `tôi` – `cô` | **M:** `tôi` / `tao` – `anh` / `mày`<br>**F:** `tôi` / `tao` – `cô` / `mày` | **Thân/Thường:** `tôi` – `anh` / `cậu` / `Edér`<br>**Căng:** `ta`/`tôi` – `anh`/`ngươi` |
| **2a. Aloth Corfiser**<br>*(Nam / Wizard / Wood Elf — Aedyr)* | Quý tộc học giả Aedyr, lịch thiệp, tiết chế, hay tự trách và dè dặt, chuộng từ ngữ chuẩn mực. **Khác hẳn Iselmyr!** | **M:** `tôi` – `anh` / `cậu`<br>**F:** `tôi` – `cô` | **M:** `tôi` – `anh` / `Ngài`<br>**F:** `tôi` – `cô` / `tiểu thư` | **M:** `tôi` / `ta` – `ngươi`<br>**F:** `tôi` / `ta` – `ngươi` | **Thân/Thường:** `tôi` – `anh` / `cậu` / `Aloth`<br>**Căng:** `tôi`/`ta` – `anh`/`ngươi` |
| **2b. Iselmyr**<br>*(Nữ nhân cách Thức tỉnh trong Aloth — giọng bình dân Aedyr)* | Bỗ bã, ngang tàng, thô tục kiểu dân lao động vùng quê Aedyr (*"arse"*, *"shite"*, *"daft"*, *"bairn"*). **Dịch bung hết chất chợ búa, KHÔNG làm lịch sự hóa!** | **M:** `tui` / `chị` – `cậu em` / `anh bạn`<br>**F:** `tui` / `chị` – `cô em` / `bạn hiền` | **M:** `tui` / `ta` – `anh chàng` / `cậu`<br>**F:** `tui` / `ta` – `cô nàng` / `cô` | **M:** `bà đây` / `tao` – `mày` / `thằng khốn`<br>**F:** `bà đây` / `tao` – `mày` / `con ranh` | **Thân/Thường:** `tôi` – `cô` / `chị` / `Iselmyr`<br>**Căng:** `tôi`/`tao` – `cô`/`mày` |
| **3. Durance**<br>*(Nam / Priest of Magran / Meadow Folk — Dyrwood)* | Cay độc, thô bạo, hằn học, ám ảnh lửa & thử thách, chửi cả nữ thần Magran (*"con điếm Magran"*). Dùng câu nặng ký, châm chọc sâu cay, **KHÔNG tự kiểm duyệt**. | **M:** `ta` – `cậu` / `người bạn` / `Người Nhìn Hồn`<br>**F:** `ta` – `cô` / `Người Nhìn Hồn` | **M:** `ta` – `ngươi` / `Người Nhìn Hồn`<br>**F:** `ta` – `ngươi` / `Người Nhìn Hồn` | **M:** `ta` / `tao` – `ngươi` / `mày`<br>**F:** `ta` / `tao` – `ngươi` / `mày` | **Thường:** `tôi` – `ông` / `lão` / `Durance`<br>**Căng:** `ta`/`tao` – `lão`/`ngươi`/`mày` |
| **4. Sagani**<br>*(Nữ / Ranger / Boreal Dwarf — Naasitaq; cáo **Itumaak**)* | Thực tế, chín chắn kiểu người mẹ lớn tuổi có gia đình ở quê nhà, hài hước khô khan kiểu dân đi săn vùng băng giá, không ưa chuyện phù phiếm. | **M:** `tôi` – `anh` / `cậu`<br>**F:** `tôi` – `cô` / `bạn tôi` | **M:** `tôi` – `anh`<br>**F:** `tôi` – `cô` | **M:** `tôi` / `tao` – `anh` / `mày`<br>**F:** `tôi` / `tao` – `cô` / `mày` | **Thân/Thường:** `tôi` – `cô` / `chị` / `Sagani`<br>**Căng:** `tôi`/`ta` – `bà`/`ngươi` |
| **5. Kana Rua**<br>*(Nam / Chanter / Coastal Aumaua — Rauatai)* | Học giả lạc quan, sôi nổi, nhiệt tình, giàu chất thơ sử thi, hay cười vang và thích kể chuyện lịch sử. Dùng danh xưng `thayn` (Nam) / `thaynu` (Nữ) khi gọi chủ thành Caed Nua. | **M:** `tôi` – `bạn hiền` / `anh bạn` / `thayn`<br>**F:** `tôi` – `bạn hiền` / `cô bạn` / `thaynu` | **M:** `tôi` – `anh` / `người bạn`<br>**F:** `tôi` – `cô` / `người bạn` | **M:** `tôi` / `ta` – `anh` / `ngươi`<br>**F:** `tôi` / `ta` – `cô` / `ngươi` | **Thân/Thường:** `tôi` – `anh` / `cậu` / `Kana`<br>**Căng:** `tôi`/`ta` – `anh`/`ngươi` |
| **6. Pallegina mes Rèi**<br>*(Nữ / Paladin Frermàs mes Canc Suolias / Avian Godlike — Vailian)* | Kiêu hãnh, kỷ luật, sắc sảo, ghét thần linh & sự mê tín, trung thành với Cộng hòa Vailia. Hay chêm từ Vailian (**giữ nguyên**): `aimico` (Nam) / `aimica` (Nữ), `ac`, `mestre`, `duc`, `sere`, `di verus`. | **M:** `tôi` – `aimico` / `anh`<br>**F:** `tôi` – `aimica` / `cô` | **M:** `tôi` – `anh` / `Người Nhìn Hồn`<br>**F:** `tôi` – `cô` / `Người Nhìn Hồn` | **M:** `ta` / `tôi` – `ngươi`<br>**F:** `ta` / `tôi` – `ngươi` | **Thân/Thường:** `tôi` – `cô` / `Pallegina`<br>**Căng:** `tôi`/`ta` – `cô`/`ngươi` |
| **7. Hiravias**<br>*(Nam / Druid / Orlan Định cư — Eir Glanfath, thường bị nhầm là Orlan Hoang dã)* | Lém lỉnh, tự trào, nói tục và hay pha trò mặn mòi về tình dục/thú tính (*Autumn Stelgaer*), dị ứng cực mạnh khi bị gọi là "hoang dã". **Giữ trọn nét hài mặn, không làm nhạt!** | **M:** `tôi` – `anh bạn` / `cậu`<br>**F:** `tôi` – `cô bạn` / `cô` | **M:** `tôi` – `anh` / `Người Nhìn Hồn`<br>**F:** `tôi` – `cô` / `Người Nhìn Hồn` | **M:** `tao` – `mày` / `thằng chết bầm`<br>**F:** `tao` – `mày` / `con khốn` | **Thân/Thường:** `tôi` – `cậu` / `anh` / `Hiravias`<br>**Căng:** `tôi`/`tao` – `cậu`/`mày` |
| **8. Grieving Mother**<br>*(Nữ / Cipher / Meadow Folk — Dyrwood)* | Mơ hồ, dịu dàng mà ám ảnh, nhịp câu như thơ xuôi, luôn nói bằng ẩn dụ sợi chỉ, sinh nở, chiếc nôi, ký ức. Tuyệt đối **không dùng ngôn từ suồng sã** cho cô. | **M:** `tôi` – `cậu` / `anh` / `Người Nhìn Hồn`<br>**F:** `tôi` – `cô` / `Người Nhìn Hồn` | **M:** `tôi` – `anh` / `Người Nhìn Hồn`<br>**F:** `tôi` – `cô` / `Người Nhìn Hồn` | **M:** `tôi` / `ta` – `ngươi`<br>**F:** `tôi` / `ta` – `ngươi` | **Thân/Thường:** `tôi` – `cô` / `bà`<br>**Căng:** `tôi`/`ta` – `bà`/`ngươi` |
| **9. Devil of Caroc**<br>*(Nữ linh hồn trong thân đồng thau / Rogue — WM1)* | Sát thủ trả thù bị chuyển hồn vào hình nhân đồng thau; giọng lạnh, bất cần, hài đen sắc lẻm, coi mạng người nhẹ tựa lông hồng. | **M:** `tôi` – `anh` / `cậu`<br>**F:** `tôi` – `cô` / `bà chị` *(đùa)* | **M:** `tôi` – `anh`<br>**F:** `tôi` – `cô` | **M:** `tao` – `mày`<br>**F:** `tao` – `mày` | **Thân/Thường:** `tôi` – `cô`<br>**Căng:** `tôi`/`tao` – `cô`/`mày` |
| **10. Zahua**<br>*(Nam / Nalpazca Monk / Savannah Folk — Ixamitl — WM1)* | Triết gia lập dị dùng dược thảo ảo giác, tôn thờ nỗi đau như con đường giác ngộ; lúc nói như kẻ say điên rồ, lúc lại sắc sảo đau đáu về dân tộc bị diệt vong. Tránh giọng sư chùa Việt Nam (`bần tăng`, `thí chủ` — CẤM!). | **M:** `ta` / `tôi` – `người bạn` / `anh bạn`<br>**F:** `ta` / `tôi` – `người bạn` / `cô bạn` | **M:** `ta` – `ngươi` / `kẻ lữ hành`<br>**F:** `ta` – `ngươi` / `kẻ lữ hành` | **M:** `ta` – `ngươi`<br>**F:** `ta` – `ngươi` | **Thân/Thường:** `tôi` – `ông` / `anh` / `Zahua`<br>**Căng:** `ta`/`tôi` – `ông`/`ngươi` |
| **11. Maneha**<br>*(Nữ / Barbarian / Island Aumaua — Deadfire — WM2)* | Phóng khoáng, vui vẻ, hào sảng kiểu cựu lính đánh thuê và hải tặc vùng Deadfire, nhưng giấu nỗi day dứt sâu kín muốn quên tại Tu viện Ondra. | **M:** `tôi` – `anh` / `anh bạn`<br>**F:** `tôi` – `cô` / `bạn tôi` | **M:** `tôi` – `anh`<br>**F:** `tôi` – `cô` | **M:** `tao` – `mày`<br>**F:** `tao` – `mày` | **Thân/Thường:** `tôi` – `cô` / `chị` / `Maneha`<br>**Căng:** `tôi`/`tao` – `cô`/`mày` |

> **Lưu ý thoại giữa 2 Bạn đồng hành (Banter — `Listener != Player`):**
> Luôn xem trường `Speaker` và `Listener` trong context packet! Ví dụ: Edér hay trêu Aloth (`tôi–cậu` / `anh–chú`), Hiravias hay cãi tay đôi với Pallegina & Durance (`tôi–cô` / `tao–lão`), Sagani hay nhắc nhở Edér/Kana như chị cả (`tôi–cậu` / `tôi–anh`). Không bao giờ nhầm banter thành nói với Người Nhìn Hồn!

---

### 4.2 Các NPC Trọng Tâm (Base Game + White March Part I & II)

| Nhân vật *(Vai trò)* | Giọng điệu đặc trưng | Thân thiện (`Friendly`)<br>*(Nam M \| Nữ F)* | Trung lập (`Neutral`)<br>*(Nam M \| Nữ F)* | Thù địch (`Hostile` / `HOSTILITY_FLIP`)<br>*(Nam M \| Nữ F)* | Watcher đáp lại |
|---|---|---|---|---|---|
| **Thaos ix Arkannon**<br>*(Đại Thẩm tra Chìa Khóa Chì — Trùm chính)* | Lạnh lẽo, uy nghi, ngạo mạn cổ xưa của kẻ sống hàng nghìn năm; từng chữ sắc như dao, coi con người như quân cờ phục vụ đức tin. | **M:** `ta` – `ngươi` / `đồng minh`<br>**F:** `ta` – `ngươi` / `đồng minh` | **M:** `ta` – `ngươi` / `Người Nhìn Hồn`<br>**F:** `ta` – `ngươi` / `Người Nhìn Hồn` | **M:** `ta` – `ngươi` / `kẻ ngu muội`<br>**F:** `ta` – `ngươi` / `kẻ ngu muội` | `ta` – `ngươi` *(khi đối đầu)*; `tôi` – `ông` *(khi chất vấn điềm tĩnh)* |
| **Lady Webb**<br>*(Lãnh đạo tình báo Dunryd Row — Defiance Bay)* | Già dặn, sắc sảo, lịch thiệp bề trên kiểu bà trùm tình báo biết tuốt mọi chuyện trước khi bạn bước vào phòng. | **M:** `ta` / `tôi` – `anh` / `Lãnh chúa`<br>**F:** `ta` / `tôi` – `cô` / `Phu nhân` | **M:** `tôi` / `ta` – `anh` / `Người Nhìn Hồn`<br>**F:** `tôi` / `ta` – `cô` / `Người Nhìn Hồn` | **M:** `ta` – `ngươi`<br>**F:** `ta` – `ngươi` | `tôi` – `Phu nhân` / `bà` / `Phu nhân Webb` *(Căng: `ta–bà/ngươi`)* |
| **Lord Raedric VII**<br>*(Thayn vùng Gilded Vale)* | Cuồng tín, tàn nhẫn nhưng đầy tự tôn quý tộc; tin mình đang làm việc cần thiết để cứu vùng đất khỏi lời nguyền. | **M:** `ta` – `ngươi` / `đồng minh`<br>**F:** `ta` – `ngươi` / `đồng minh` | **M:** `ta` – `ngươi` / `kẻ ngoại lai`<br>**F:** `ta` – `ngươi` / `kẻ ngoại lai` | **M:** `ta` – `ngươi` / `kẻ phản bội`<br>**F:** `ta` – `ngươi` / `kẻ phản bội` | `tôi` – `Lãnh chúa` / `ông` *(Khi đối đầu: `ta` – `ngươi`)* |
| **Kolsc**<br>*(Em họ Raedric, thủ lĩnh nổi dậy)* | Kín đáo, khẩn khoản, mệt mỏi vì lẩn trốn, nói chuyện lịch sự nhưng vẫn toan tính quyền lực. | **M:** `tôi` – `anh` / `Ngài`<br>**F:** `tôi` – `cô` / `Phu nhân` | **M:** `tôi` – `Ngài` / `anh`<br>**F:** `tôi` – `tiểu thư` / `cô` | **M:** `ta` – `ngươi`<br>**F:** `ta` – `ngươi` | `tôi` – `anh` / `ông` / `Kolsc` *(Căng: `ta–ngươi`)* |
| **Calisca**<br>*(Nữ cận vệ đoàn xe Mở đầu)* | Thẳng thắn, năng động, bình dân, đáng tin cậy như người đồng đội dày dạn đường trường. | **M:** `tôi` – `cậu` / `anh`<br>**F:** `tôi` – `cô` / `cậu` | **M:** `tôi` – `anh`<br>**F:** `tôi` – `cô` | **M:** `tao` – `mày`<br>**F:** `tao` – `mày` | `tôi` – `cô` / `Calisca` |
| **Heodan**<br>*(Thương nhân trẻ đoàn xe Mở đầu)* | Thân thiện, hoạt bát, khéo ăn nói kiểu dân buôn miền biên giới. | **M:** `tôi` – `anh` / `anh bạn`<br>**F:** `tôi` – `cô` / `cô bạn` | **M:** `tôi` – `anh`<br>**F:** `tôi` – `cô` | **M:** `tôi` – `anh` / `ngươi`<br>**F:** `tôi` – `cô` / `ngươi` | `tôi` – `anh` / `Heodan` |
| **Galvino**<br>*(Nhà Hồn thuật kỳ dị — WM1)* | Già nua, cay nghiệt, ám ảnh khoa học bất chấp luân thường, nói nhanh và hay mỉa mai sự đạo đức giả của người đời. | **M:** `ta` / `tôi` – `anh` / `Người Nhìn Hồn`<br>**F:** `ta` / `tôi` – `cô` / `Người Nhìn Hồn` | **M:** `ta` – `ngươi` / `cậu`<br>**F:** `ta` – `ngươi` / `cô` | **M:** `ta` – `ngươi`<br>**F:** `ta` – `ngươi` | `tôi` – `ông` / `Galvino` *(Căng: `ta–lão/ngươi`)* |
| **Concelhaut**<br>*(Đại Pháp sư Lich thành Crägholdt — WM1)* | Kiêu căng tột độ, khinh thường mọi kẻ sống, giọng khàn khô trịch thượng nhưng đầy trí tuệ độc địa. | **M:** `ta` – `ngươi` *(không bao giờ hạ mình)*<br>**F:** `ta` – `ngươi` | **M:** `ta` – `ngươi` / `kẻ phàm tục`<br>**F:** `ta` – `ngươi` / `kẻ phàm tục` | **M:** `ta` – `ngươi` / `sâu bọ`<br>**F:** `ta` – `ngươi` / `sâu bọ` | `tôi` / `ta` – `ông` / `ngươi` |
| **Llengrath**<br>*(Đại Pháp sư Hội đồng Pháp sư — WM2)* | Bình thản, thâm sâu, lịch sự sắc bén của một thực thể truyền thừa ký ức qua nhiều thế hệ, đi cùng hai con rồng. | **M:** `ta` / `chúng ta` – `Người Nhìn Hồn` / `anh`<br>**F:** `ta` / `chúng ta` – `Người Nhìn Hồn` / `cô` | **M:** `ta` / `chúng ta` – `Người Nhìn Hồn` / `ngươi`<br>**F:** `ta` / `chúng ta` – `Người Nhìn Hồn` / `ngươi` | **M:** `ta` – `ngươi`<br>**F:** `ta` – `ngươi` | `tôi` – `bà` / `Llengrath` *(Căng: `ta–ngươi`)* |
| **High Abbot Kaoto**<br>*(Đại Tu viện trưởng Tu viện Trăng Rơi — WM2)* | Uy nghiêm, kín kẽ, sùng bái sự lãng quên của Ondra, lời nói mang nhịp nghi lễ lạnh lùng. | **M:** `ta` – `anh` / `người hành hương`<br>**F:** `ta` – `cô` / `người hành hương` | **M:** `ta` – `ngươi` / `kẻ ngoại lai`<br>**F:** `ta` – `ngươi` / `kẻ ngoại lai` | **M:** `ta` – `ngươi` / `kẻ báng bổ`<br>**F:** `ta` – `ngươi` / `kẻ báng bổ` | `tôi` – `ông` / `Đại Tu viện trưởng` *(Căng: `ta–ngươi`)* |
| **Steward of Caed Nua** *(Bức tượng Quản gia)* | Giọng đá cổ kính, trang nghiêm, tận tụy gọi chủ thành là Lãnh chúa / Phu nhân. | **M:** `tôi` – `Ngài` / `Lãnh chúa`<br>**F:** `tôi` – `Phu nhân` / `Nữ Lãnh chúa` | **M:** `tôi` – `Ngài` / `Lãnh chúa`<br>**F:** `tôi` – `Phu nhân` / `Nữ Lãnh chúa` | *(Không thù địch)* | `tôi` – `bà` / `Quản gia` |
| **Iovara** *(Linh hồn tiền kiếp)* | Đau thương mà kiên định, đầy tình nghĩa cũ lẫn thất vọng sâu sắc trong ký ức tiền kiếp. | **M:** `ta` / `tôi` – `ngươi` / `anh`<br>**F:** `ta` / `tôi` – `ngươi` / `cô` | **M:** `ta` – `ngươi`<br>**F:** `ta` – `ngươi` | **M:** `ta` – `ngươi`<br>**F:** `ta` – `ngươi` | `tôi` – `cô` / `Iovara` *(Căng: `ta–ngươi`)* |
| **Renengild** *(Trưởng làng Stalwart — WM1/WM2)* | Cứng cỏi, thực tế, lo cho dân làng vùng băng giá nhưng ăn nói ngay thẳng. | **M:** `tôi` – `anh` / `Lãnh chúa`<br>**F:** `tôi` – `cô` / `Phu nhân` | **M:** `tôi` – `anh` / `Người Nhìn Hồn`<br>**F:** `tôi` – `cô` / `Người Nhìn Hồn` | **M:** `tôi` / `ta` – `anh` / `ngươi`<br>**F:** `tôi` / `ta` – `cô` / `ngươi` | `tôi` – `bà` / `Trưởng làng Renengild` |
| **Adaryc** *(Chỉ huy Đoàn Chùy Sắt — WM2)* | Kỷ luật sắt, từng trải trận mạc, mang mặc cảm và niềm tin phức tạp của cựu binh Readceras. | **M:** `tôi` – `anh` / `Người Nhìn Hồn`<br>**F:** `tôi` – `cô` / `Người Nhìn Hồn` | **M:** `ta` / `tôi` – `ngươi` / `anh`<br>**F:** `ta` / `tôi` – `ngươi` / `cô` | **M:** `ta` – `ngươi`<br>**F:** `ta` – `ngươi` | `tôi` – `ông` / `Chỉ huy Adaryc` *(Đối đầu: `ta–ngươi`)* |

---

### 4.3 Toàn bộ 11 Vị Thần Eora (Pantheon Voice & Pronoun Matrix)

> **Quy tắc chung cho 11 vị Thần:** Các vị Thần hầu hết xưng **`ta`** và gọi Watcher là **`ngươi`** hoặc **`Người Nhìn Hồn`** (`Bản 50`: `Watcher`) — trung tính cho cả Nam lẫn Nữ Watcher (chỉ phân `<FemaleText>` khi thần dùng danh từ có giới như *"con trai / con gái"* hoặc khi câu có ngữ cảnh đặc thù). Tuyệt đối **KHÔNG** dịch giọng thần linh thành tiên hiệp (*"Bổn thần"*, *"Phàm phu tục tử"*); hãy giữ chất thần thoại phương Tây cổ kính, sắc gọn và đầy uy lực!

| Vị Thần | Quyền năng & Hình tướng | Sắc thái giọng văn | Thân / Hài lòng (`Friendly`) *(M \| F)* | Trung lập (`Neutral`) *(M \| F)* | Phẫn nộ (`Hostile`) *(M \| F)* | Watcher đáp lại |
|---|---|---|---|---|---|---|
| **Abydon** | Thần Lò rèn, Công nghiệp, Bền bỉ, Hy vọng (*Người Khổng Lồ Đá / Golem*). | Trầm hùng, kiên định, vang vọng như tiếng búa đe, tôn trọng sức lao động và ký ức. | `ta` – `ngươi` / `người phàm` *(M\|F chung)* | `ta` – `ngươi` / `Người Nhìn Hồn` | `ta` – `ngươi` *(khi ở dạng Eyeless hợp nhất: `chúng ta` – `ngươi`)* | `tôi` – `Ngài` *(khi chống đối: `ta` – `ngươi`)* |
| **Berath** | Thần Sinh Tử, Chu kỳ, Cánh cửa, Tất yếu (*Hiệp sĩ Nhợt nhạt & Thần Lùn Đen — Cirono*). | Lạnh lùng, công bằng, điềm tĩnh không cảm xúc như cán cân tự nhiên; đôi khi 2 hóa thân nối lời nhau. | `ta` / `chúng ta` – `ngươi` / `Người Nhìn Hồn` | `ta` / `chúng ta` – `ngươi` | `ta` / `chúng ta` – `ngươi` *(phán xét tuyệt đối)* | `tôi` – `Ngài` *(chống đối: `ta` – `ngươi`)* |
| **Eothas** | Thần Tái sinh, Ánh sáng, Chuộc lỗi, Bình minh *(được cho là đã chết tại Evon Dewr — xuất hiện qua kinh kệ/tín đồ)*. | Ấm áp, sáng trong, đầy lòng trắc ẩn nhưng vẫn mang sức nặng thiêng liêng. | `ta` – `con` / `người` | `ta` – `ngươi` | `ta` – `ngươi` | `tôi` / `con` – `Ngài` |
| **Galawain** | Thần Săn bắn, Hoang dã, Bản năng sinh tồn (*Thợ săn mặc lông thú / Quái thú lớn*). | Gầm gừ, dữ dội, ngắn gọn, tôn thờ kẻ mạnh và quy luật chọn lọc khốc liệt. | `ta` – `ngươi` / `kẻ đi săn` | `ta` – `ngươi` | `ta` – `ngươi` / `con mồi` | `tôi` / `ta` – `Ngài` / `ngươi` |
| **Hylea** | Nữ thần Bầu trời, Làm mẹ, Nghệ thuật, Chim muông (*Bà Mẹ Bầu trời*). | Dịu dàng, bay bổng, giàu yêu thương nhưng cương quyết khi bảo vệ sinh linh vô tội. | **M/F:** `ta` – `con` / `Người Nhìn Hồn` | `ta` – `ngươi` / `Người Nhìn Hồn` | `ta` – `ngươi` *(thất vọng lạnh lẽo)* | `tôi` – `Nữ thần` / `Ngài` |
| **Magran** | Nữ thần Chiến tranh, Lửa, Thử thách, Thanh tẩy (*Nữ thần bảo hộ Dyrwood*). | Rực lửa, sắc lạnh, khắc nghiệt, luôn thử thách ý chí kẻ đối diện. | `ta` – `ngươi` / `kẻ được thử lửa` | `ta` – `ngươi` | `ta` – `ngươi` / `kẻ yếu hèn` | `tôi` / `ta` – `Nữ thần` / `Ngài` / `ngươi` |
| **Ondra** | Nữ thần Đại dương, Lãng quên, Mất mát, Thương tiếc (*Vật thể sóng nước khổng lồ — WM2*). | Sâu thẳm, u buồn nhưng cuồng nộ như sóng thần khi bí mật bị đào bới. | `ta` – `ngươi` / `Người Nhìn Hồn` | `ta` – `ngươi` | `ta` – `ngươi` / `kẻ đào mồ` *(gắt gỏng, đe dọa)* | `tôi` / `ta` – `Nữ thần` / `Ngài` / `ngươi` |
| **Rymrgand** | Thần Hư vô, Băng giá, Đói kém, Tan rã (*Bò rừng bạch tạng khổng lồ*). | Lạnh băng, chậm rãi, rợn ngợp, coi mọi sinh mệnh đều vô nghĩa trước cái kết cuối cùng. | `ta` – `ngươi` / `người trần` | `ta` – `ngươi` | `ta` – `ngươi` / `hạt bụi` | `tôi` / `ta` – `Ngài` / `ngươi` |
| **Skaen** | Thần Nổi loạn ngầm, Oán hận, Mưu kế, Kẻ bị áp bức (*Tên nô lệ đầy sẹo — Kẻ Lập Mưu*). | Rít nhẹ, hiểm độc, mê hoặc bằng cơn giận dồn nén và sự trả thù ngọt ngào. | `ta` – `ngươi` / `Người Nhìn Hồn` | `ta` – `ngươi` | `ta` – `ngươi` / `kẻ ngu xuẩn` | `tôi` / `ta` – `ngươi` / `Ngài` |
| **Wael** | Thần Bí mật, Ảo ảnh, Giấc mơ, Mơ hồ (*Khối mắt và bàn tay vô định*). | Bí hiểm, chơi chữ, câu hỏi đáp bằng câu hỏi, đầy nghịch lý nhưng vẫn rõ nghĩa tiếng Việt. | `ta` / `chúng ta` – `ngươi` | `ta` / `chúng ta` – `ngươi` | `ta` – `ngươi` | `tôi` / `ta` – `Ngài` / `ngươi` |
| **Woedica** | Nữ thần Luật pháp, Lời thề, Quyền uy, Báo thù (*Nữ hoàng bị lưu đày mang vương miện vỡ*). | Trịch thượng, đanh thép, phán quyết như vị quân vương cổ đại bị phản bội. | `ta` – `ngươi` / `kẻ trung thành` | `ta` – `ngươi` | `ta` – `ngươi` / `kẻ phản nghịch` | `tôi` / `ta` – `Nữ thần` / `Ngài` / `ngươi` |

---

## 5. TỪ ĐIỂN NGOẠI NGỮ EORA (CONLANG — GIỮ NGUYÊN CẢ `Bản 50` & `Bản 100`)

Các từ thuộc ngôn ngữ hư cấu trong thế giới Eora **được giữ nguyên mặt chữ (kèm đúng dấu đặc biệt như `î`, `ŵ`, `ö`, `ä`, `é`, `à`, `ô`)** trong cả hai bản dịch để giữ hồn thế giới, tuyệt đối không tự phiên âm bừa bãi:

| Từ gốc Eora | Ngôn ngữ Eora | Nghĩa gốc | Cách xử lý trong bản dịch |
|---|---|---|---|
| **`aimico` / `aimica`** | Vailian | Bạn bè (Nam / Nữ) | Giữ nguyên! Dùng `aimico` ở `<DefaultText>` và `aimica` ở `<FemaleText>` (Pallegina). |
| **`ac`** | Vailian | À, nào, mà thôi, ồ | Giữ nguyên (`"Ac, aimico..."`) hoặc đặt đúng nhịp cảm thán của người Vailian. |
| **`mestre`** / **`duc`** / **`sere`** | Vailian | Thầy/Ông chủ (`mestre`), Công tước (`duc`), Ngài (`sere`) | Giữ nguyên danh xưng Vailian (`Mestre Verzano`, `Duc`, `Sere`) khi nhân vật Vailian nói. |
| **`di verus`** / **`vidòrio`** / **`casità`** | Vailian | Thật vậy (`di verus`), kính/sáng (`vidòrio`), món hầm (`Casità`) | Giữ nguyên câu cảm thán/tên riêng Vailian. |
| **`estramor` / `estramorwn`** | Glanfathan | Kẻ ngoại lai / Người ngoài (số ít / số nhiều) | Giữ nguyên! Người Glanfathan gọi người ngoài bằng sắc thái cảnh giác/khinh miệt. |
| **`bîaŵac`** *(số nhiều: `bîaŵacs`)* | Glanfathan | Cơn bão xé linh hồn khỏi xác | Giữ nguyên `bîaŵac` (số nhiều tiếng Việt bỏ `-s`: `những cơn bîaŵac`). |
| **`brîshalgwin`** | Glanfathan | Song hồn / Cặp linh hồn song sinh | Giữ nguyên `brîshalgwin` (kèm nghĩa ngữ cảnh nếu nhân vật giải thích). |
| **`cean gŵla`** / **`delemgan`** / **`pŵgra`** / **`mênpŵgra`** | Glanfathan | Hồn ma phụ nữ oán hận / Tinh linh rừng / Tinh linh mục nát / Tinh linh đá mục | Giữ nguyên tên loài sinh vật đặc hữu Eora. |
| **`fercönyng`** / **`cönyng`** / **`gréf`** / **`thayn`** / **`thaynu`** | Eld Aedyran | Hoàng đế/Vua đầu tiên / Vua / Bá tước / Nam tước (Nam) / Nữ Nam tước (Nữ) | Giữ nguyên danh hiệu Aedyr/Dyrwood! Nhớ phân **`thayn`** (`<DefaultText>`) vs **`thaynu`** (`<FemaleText>`). |
| **`Cirono`** / **`Bewnen i Ankew`** / **`Ankew i Bewnen`** | Glanfathan | Tên cổ của Berath / "Sự sống trong Cái chết" & "Cái chết trong Sự sống" | Giữ nguyên cụm cổ ngữ khi nhân vật đọc tên gốc. |
| **`Tanvii ora Toha`** / **`ranga nui`** | Rauataian | *Sách Đức Hạnh* (thánh thư Rauatai) / Danh xưng thủ lĩnh tối cao | Giữ nguyên `Tanvii ora Toha` và `ranga nui` trong thoại Kana Rua. |
| **`Eccosi` / `Verus` / `Ado vidòrio` / `Belfetto` / `Merla` / `Madiccho`** | Vailian | Thán từ & tiếng chửi thề đặc trưng người Vailia | Giữ nguyên mặt chữ Vailian trong thoại Pallegina và NPC Vailia. |
| **`Nalpazca`** / **`Glamfellen`** / **`Pargrunen`** | Ixamitl / Pale Elf / Dwarven | Môn phái võ sư dược thảo / Tộc Tiên Trắng / Cổ quốc Người Lùn phương Bắc | Giữ nguyên tên riêng giáo phái/tộc cổ. |

---

## 6. DANH MỤC 25+ THẺ BẢO VỆ ENGINE & MARKUP (ĐÃ KIỂM CHỨNG TỪ `Assembly-CSharp.dll`)

> **CẢNH BÁO KỸ THUẬT:** Bộ kiểm tra tự động QA sẽ **TỪ CHỐI** bất kỳ chuỗi dịch nào làm mất, đổi chính tả, dịch bên trong hoặc sai cú pháp các thẻ bảo vệ dưới đây!

### 6.1 Bảng tổng hợp toàn bộ thẻ bảo vệ (TUYỆT ĐỐI KHÔNG DỊCH / KHÔNG XÓA)

| Nhóm thẻ | Cú pháp chính xác trong game | Số lượng / Phạm vi | Chức năng & Quy tắc xử lý |
|---|---|---|---|
| **1. Tham số C# `string.Format`** | `{0}`, `{1}`, `{2}`, `{3}`, `{4}`, `{5}`, `{6}`, `{7}`, `{8}`, `{9}` | ~1.190+ vị trí | Biến truyền động (tên nhân vật, sát thương, số lượt, vật phẩm...). **Giữ nguyên 100% số chỉ mục**; được phép đảo vị trí `{0}` và `{1}` cho xuôi ngữ pháp tiếng Việt (vd: `{1} killed {0}.` → `{1} đã hạ gục {0}.`). |
| **2. Tham số định dạng số** | `{2:###0}`, `{3:00}`, `{4:00}` | Xuất hiện trong đồng hồ/thống kê | **Giữ nguyên y hệt phần `:###0`, `:00`**, tuyệt đối không thêm dấu cách. |
| **3. Biến Thông tin Người chơi** | `[Player Name]`, `[Player Race]`, `[Player Subrace]`, `[Player Class]`, `[Player Deity]`, `[Player Paladin Order]`, `[Player Culture]`, `[Player Background]` | ~396+ vị trí (`Assembly-CSharp` verified) | Engine tự thay bằng tên/tộc/lớp/thần/văn hóa của Watcher ở thời gian thực. **Giữ nguyên 100% chữ tiếng Anh & dấu cách bên trong `[]`!** |
| **4. Biến NPC Backer** | `[NPCBacker]` | 1+ vị trí | Thay bằng tên nhân vật Backer. **Giữ nguyên.** |
| **5. Biến Đồng hành & Kiểm tra Kỹ năng** | `[Slot 0]`..`[Slot 29]`, `[SkillCheck 0]`..`[SkillCheck 29]`, `[Specified 0]`, `[Specified 1]` | ~1.270+ vị trí | Thay bằng tên thành viên tổ đội (`[Slot 0]`..`[Slot 5]`) hoặc kết quả kiểm tra kỹ năng/nhân vật chỉ định. **Lưu ý cú pháp lồng:** `[Send [Slot 0] ahead.]` → dịch chữ bao ngoài, **GIỮ NGUYÊN `[Slot 0]`**: `[Cử [Slot 0] đi trước.]`! |
| **6. Biến Minigame *Orlan's Head*** | `[OrlansHeadGame_PlayerLastResult]`, `[OrlansHeadGame_PlayerLastScore]`, `[OrlansHeadGame_PlayerTotalScore]`, `[OrlansHeadGame_OpponentLastResult]`, `[OrlansHeadGame_OpponentLastScore]`, `[OrlansHeadGame_OpponentTotalScore]` | 38 vị trí | Trò chơi xúc xắc *Đầu Orlan*. **Giữ nguyên từng ký tự.** |
| **7. Biến Minigame *Dozens*** | `[DozensGame_LastPlayerRollDesc]`, `[DozensGame_LastPlayerRollNums]`, `[DozensGame_LastOpponentRollDesc]`, `[DozensGame_LastOpponentRollNums]`, `[DozensGame_PlayerFinalDesc]`, `[DozensGame_OpponentFinalDesc]` | 12 vị trí | Trò chơi xúc xắc *Hội Mười Hai*. **Giữ nguyên từng ký tự.** |
| **8. Biến Ngưỡng Tung Xúc Xắc Bách Khoa** | `[Crit Min Roll]`, `[Graze Min Roll]`, `[Graze Max Roll]`, `[Hit Min Roll]`, `[Hit Max Roll]`, `[Miss Max Roll]` | 12 vị trí (`cyclopedia.stringtable`) | Engine điền mốc xúc xắc (vd: 15, 50, 100). **Giữ nguyên 100%!** |
| **9. Liên kết Bách Khoa & URL** | `[url=glossary://...]...[/url]`, `[url=https://...]...[/url]`, `[g]...[/g]` | Bách khoa, GUI, hệ thống | **Giữ nguyên phần `[url=...]` và `[/url]`** (chỉ dịch văn bản hiển thị ở giữa nếu có). Với `[g]Dyrwood[/g]`, giữ nguyên cặp `[g]...[/g]`. |
| **10. Thẻ định dạng NGUI** | `[RRGGBB]...[-]` *(mã màu 6 ký tự hex, vd `[FF0000]Đỏ![-]`)*, `[b]...[/b]`, `[i]...[/i]`, `[u]...[/u]`, `[s]...[/s]` | Nhiều vị trí (UI, Wall of Many Colors, thông báo) | **Cân bằng đủ thẻ mở và thẻ đóng `[-]` / `[/b]` / `[/i]`**; không thêm khoảng trắng vào mã màu hex. |
| **11. Biểu tượng Tay cầm (Gamepad Sprite)** | `[XB1_A]`, `[XB1_Y]`, `[XB1_LB]`, `[XB1_RB]`, `[XB1_LT]`, `[XB1_RT]`, `[XB1_LS]`, `[XB1_RS]`, `[XB1_LS_push]`, `[XB1_RS_push]`, `[XB1_windows]` | 31 vị trí (`gui.stringtable`) | Engine vẽ nút bấm tay cầm. **Giữ nguyên 100%.** |
| **12. Ngắt dòng & ký tự đặc biệt** | `\n`, `[{0}]` | Toàn bộ corpus | Giữ đúng số lần xuống dòng hợp lý để khung chữ không bị vỡ bố cục; giữ nguyên `[{0}]` ở `gui.stringtable[2249]`. |

### 6.2 Phân biệt QUAN TRỌNG: Thẻ Engine vs. Ngoặc Vuông Hành Động Hội Thoại
| Loại ngoặc `[...]` | Ví dụ trong bản gốc | **Có dịch không?** | Bản dịch đúng |
|---|---|---|---|
| **Thẻ bảo vệ Engine** | `[Player Name]`, `[Slot 0]`, `[SkillCheck 0]`, `[Specified 0]`, `[Crit Min Roll]`, `[FF0000]...[-]`, `[XB1_A]` | **KHÔNG — CẤM ĐỘNG VÀO!** | Giữ nguyên y hệt 100%. |
| **Hành động / Sắc thái lựa chọn hội thoại** | `[Leave]`, `[Attack]`, `[Lie]`, `[Intimidate]`, `[Shrug.]`, `[Nod.]`, `[Read his soul.]`, `[Say nothing.]`, `[Take the path to the left.]` | **CÓ — BẮT BUỘC DỊCH!** | `[Rời đi]`, `[Tấn công]`, `[Nói dối]`, `[Đe dọa]`, `[Nhún vai.]`, `[Gật đầu.]`, `[Đọc linh hồn hắn.]`, `[Không nói gì.]`, `[Rẽ sang lối bên trái.]`. |
| **Chỉ dẫn âm thanh lồng tiếng (Vocalization cues)** | `[Effort grunt]`, `[Death cry]`, `[Pained grunt]`, `[Coughing]`, `[Yawn]` *(~189 dòng được `@extractor` gắn cờ metadata)* | **Không hiện trên màn hình hội thoại chính** — giữ nhất quán theo hướng dẫn lô xử lý (giữ nguyên nhãn kỹ thuật hoặc dịch gọn trong ngoặc nếu lô yêu cầu). | Kiểm tra cờ `is_vocalization_cue` trong metadata trước khi xử lý. |

---

## 7. YÊU CẦU BẮT BUỘC CỦA ENGINE: TÍNH DUY NHẤT TIÊU ĐỀ BÁCH KHOA (`cyclopedia.stringtable`)

> **CẢNH BÁO ENGINE (`Glossary.BuildEntries` — ĐÃ XÁC MINH 152 MỤC LIVE TRONG `term_candidates.json`):**
> Khi game khởi động, `Glossary.BuildEntries()` nạp **152 mục từ điển sống** lấy tiêu đề từ **3 tệp**: `cyclopedia.stringtable` (**113 mục**), `gui.stringtable` (**34 mục** gồm Thuộc tính, Kỹ năng, Loại sát thương, `Initiative`, `Soulbound`, `Soulbound Weapon`, 7 ký hiệu viết tắt `Acc./Def./Fort./Ref./End./Hlth./DR`, `Damage` và 4 động từ combat log `misses/grazes/hits/crits`), và `afflictions.stringtable` (**5 mục**: `Distracted`, `Severe Burn`, `System Shock`, `Frostbite`, `Severe Wound`). **Nếu có BẤT KỲ HAI mục nào trong 152 mục này (hoặc trong toàn bộ 159 tiêu đề `cyclopedia.stringtable`) trùng tên nhau (không phân biệt hoa/thường), engine sẽ bắn thông báo lỗi đỏ ngay trên màn hình game: `Duplicate glossary entry`!**

### Quy tắc bắt buộc chống trùng tên Glossary:
1. **100% tiêu đề trong 159 mục `cyclopedia_titles` VÀ 152 mục `Glossary.BuildEntries` phải DUY NHẤT ở CẢ `Bản 50` lẫn `Bản 100`** — đối chiếu chính xác với `THU_VIEN_THUAT_NGU.json`!
2. **Chú ý các cặp "bẫy trùng tên" giữa `gui.stringtable` và `cyclopedia.stringtable`:**
   - **4 động từ combat log (`gui:811..814`) vs 4 danh từ (`cyclopedia:139,141,143,155`):**
     - `misses` → `đánh trượt` ≠ `Miss` (`Trượt`)
     - `grazes` → `đánh sượt` ≠ `Graze` (`Sượt`)
     - `hits` → `đánh trúng` ≠ `Hit` (`Trúng`)
     - `crits` → `đánh chí mạng` ≠ `Crit` (`Chí mạng`)
   - **7 ký hiệu viết tắt (`gui:222..228`) vs tên đầy đủ (`cyclopedia`):**
     - `End.` → `Bền.` ≠ `Endurance` (`Sức bền`); `Hlth.` → `S.Lực.` ≠ `Health` (`Sinh lực`); `Acc.` → `C.Xác.` ≠ `Accuracy` (`Độ chính xác`); `DR` → `G.ST` ≠ `Damage Reduction` (`Giảm sát thương`); `Def.` → `Gạt.` ≠ `Deflection` (`Gạt đòn`); `Fort.` → `Chịu.` ≠ `Fortitude` (`Chịu đựng`); `Ref.` → `Phản.` ≠ `Reflex` (`Phản xạ`).
   - **`Soulbound` (`gui:2197`) vs `Soulbound Weapon` (`gui:2196`):** `Gắn hồn` ≠ `Vũ khí Gắn hồn`.
   - **`Damage` (`gui:428`) vs `Damage Types` (`cyclopedia:193`) vs `Damage Reduction` (`cyclopedia:157`):** `Sát thương` ≠ `Loại sát thương` ≠ `Giảm sát thương`.
3. **Chú ý 7 cặp "bẫy trùng tên" nội bộ trong `cyclopedia.stringtable`:**
   - **`Interrupt` `[173]` vs `Interrupted` `[195]`** → `Bản 100`: **`Ngắt đòn`** vs **`Bị ngắt đòn`** *(tuyệt đối không dịch cả hai là `Ngắt đòn`!)*.
   - **`Flanked` `[103]` vs `Flanking` `[204]`** → `Bản 100`: **`Bị kẹp sườn`** vs **`Kẹp sườn`**.
   - **`Damage Reduction` `[157]` vs `CUT - Damage Reduction` `[200]`** → giữ tiền tố `CUT - ` ở `[200]`.
   - **`Locations` `[0]` (mục cũ) vs `Locations` `[280]` (nhóm Glossary)** → `Bản 50`: `Địa điểm` vs `Địa danh`; `Bản 100`: `Khu vực` vs `Địa danh`.
   - **`Lore` `[6]` (mục cũ) vs `Lore` `[281]` (nhóm Glossary)** → `Bản 50`: `Lịch sử` vs `Lore`; `Bản 100`: `Lịch sử & Truyền thuyết` vs `Bối cảnh thế giới`.
   - **`Eir Glanfath` `[15]` (chủ đề mục cũ) vs `Eir Glanfath` `[243]` (mục Glossary có nội dung)** → `Bản 50`: `Vùng Eir Glanfath` vs `Eir Glanfath`; `Bản 100`: `Rừng Eir Glanfath` vs `Eir Glanfath`.
   - **`Animancy` `[23]` (chủ đề mục cũ) vs `Animancy` `[253]` (mục Glossary có nội dung)** → `Bản 50`: `Học thuyết Animancy` vs `Animancy`; `Bản 100`: `Học thuyết Hồn thuật` vs `Hồn thuật`.
4. **Các cặp trạng thái gần nghĩa cũng phải phân tách rõ 100%:**
   - `Dazed` (`Choáng nhẹ`) ≠ `Stunned` (`Choáng váng`) ≠ `Confused` (`Rối loạn`)
   - `Frightened` (`Hoảng sợ`) ≠ `Terrified` (`Khiếp đảm`)
   - `Charmed` (`Mê hoặc`) ≠ `Dominated` (`Chi phối`)
   - `Paralyzed` (`Tê liệt`) ≠ `Petrified` (`Hóa đá`) ≠ `Stuck` (`Mắc kẹt`) ≠ `Prone` (`Bị quật ngã`) ≠ `Unconscious` (`Bất tỉnh`)
   - `Sickened` (`Ốm yếu`) ≠ `Weakened` (`Suy yếu`) ≠ `Fatigue` (`Mệt mỏi`) ≠ `Maimed` (`Trọng thương`)
   - `Afflictions` (`Trạng thái bất lợi`) ≠ `Injuries` (`Chấn thương`)
   - `Defenses` (`Chỉ số Phòng thủ`) ≠ `Secondary Defenses` (`Phòng thủ Phụ`) ≠ `Deflection` (`Gạt đòn`)
   - `Spellbind` (`Gắn phép`) ≠ `Spell Holding` (`Trữ phép`) ≠ `Spell Striking` (`Đánh kích phép`) ≠ `Spellchance` (`Xác suất kích phép`) ≠ `Spellstamina` (`Kích phép theo Sức bền`).

---

## 8. QUY TRÌNH DỊCH THEO ĐỒ THỊ NGỮ CẢNH (`CONTEXT-GRAPH WORKFLOW`)

Mọi worker dịch thuật trong Giai đoạn 5 **TUYỆT ĐỐI KHÔNG DỊCH MÙ TỪNG DÒNG RỜI RẠC**. Thay vào đó, mọi hội thoại đã được `@extractor` tái dựng thành các gói đồ thị có thứ tự tại `01_extracted/context_packets/*.json`:

### 8.1 Cách đọc 7 trường ngữ cảnh bắt buộc trong mỗi node
1. **`Speaker`** *(Tên, Giới tính, Chủng tộc, Lớp)*: Xác định ngay giọng nói và cột tự xưng trong Mục 4. Nếu `Speaker` là `Player` → đây là lời đáp của Người Nhìn Hồn.
2. **`Listener`** *(Tên, Giới tính)*:
   - Nếu `Listener == Player`: Nhân vật đang nói trực tiếp với Người Nhìn Hồn → áp dụng cặp đại từ **Nam (`DefaultText`) / Nữ (`FemaleText`)** tương ứng!
   - Nếu `Listener != Player`: Hai NPC/Đồng hành đang nói chuyện với nhau (Banter hoặc cắt cảnh) → dùng đại từ giữa 2 NPC đó, **KHÔNG** nhầm là nói với người chơi!
3. **`WatcherGenderSensitive`**: Cờ đánh dấu câu thoại có thể cần tách `<DefaultText>` (Nam) và `<FemaleText>` (Nữ). Ngoài cờ này, dịch giả vẫn chủ động tạo `<FemaleText>` bất cứ khi nào bản dịch tiếng Việt có đại từ phân giới tính cho Watcher.
4. **`ActorDirection`** & **`Comments`**: Chỉ dẫn diễn xuất cho diễn viên lồng tiếng và ghi chú của biên kịch Obsidian (vd: *"sarcastic"*, *"whispering angrily"*, *"Iselmyr takes over"* → giúp chọn đúng sắc thái và nhận diện lúc Aloth chuyển sang Iselmyr!).
5. **`Conditionals`** (`IsGlobalValue`, `IsCompanionActiveInParty`, `DispositionGreaterOrEqual`, `ReputationTagRankGreater`, `IsSlotGender`): Cho biết ngữ cảnh nhánh điều kiện (vd: nhánh `Cruel` vs `Benevolent`, nhánh đã hoàn thành nhiệm vụ đồng hành, nhánh kiểm tra giới tính).
6. **`HOSTILITY_FLIP`**: Cờ cảnh báo node kích hoạt `SetIsHostile` / `SetTeamRelationship` / biến chuyển thù địch → **bắt buộc chuyển ngay xưng hô sang cột `Hostile` trong Mục 4!**
7. **`linked_conversations`** (`TriggerConversationNode`) & chuỗi `FromNodeID -> ToNodeID`: Các cuộc trò chuyện nối tiếp nhau qua nhiều tệp luôn được gom cùng một worker, bảo đảm xưng hô và mạch cảm xúc liền mạch 100% từ đầu tới cuối.

### 8.2 Checklist kiểm tra trước khi bàn giao mỗi lô dịch
- [ ] **0 cụm dịch máy bị cấm** (`chết tiệt`, `quái gì`, `cái quái`, `vị/viên` trước cấp bậc quân sự/cảnh vệ).
- [ ] **0 từ Hán-Việt nặng/kiếm hiệp** không cần thiết; đọc trơn tru như lời nói/văn xuôi tiếng Việt hiện đại.
- [ ] **Đúng ranh giới `Bản 50` vs `Bản 100`** khớp 100% với `THU_VIEN_THUAT_NGU.json`.
- [ ] **Đủ và đúng `<FemaleText>`** ở mọi câu thoại phân giới tính Watcher; không làm mất hay lệch xưng hô sau cờ `HOSTILITY_FLIP`.
- [ ] **100% thẻ bảo vệ nguyên vẹn** (`{0}..{9}`, `[Player ...]`, `[Slot N]`, `[SkillCheck N]`, `[Specified N]`, `[OrlansHeadGame_*]`, `[DozensGame_*]`, `[Crit/Graze/Hit/Miss ... Roll]`, `[RRGGBB]...[-]`, `[b]`, `[i]`, `[url=...]`, `[XB1_*]`, `\n`).
- [ ] **Chuẩn UTF-8 NFC**, đặt dấu thanh kiểu mới (`hóa`, `thủy`, `tòa`, `khóa`), ngoặc kép `"..."`, không tự kiểm duyệt giọng thoại nhân vật.
- [ ] **Không trùng bất kỳ tiêu đề `cyclopedia.stringtable` nào** giữa 2 mục khác nhau ở cả `Bản 50` và `Bản 100`.
- [ ] **Không chèn ngoặc đơn tiếng Anh giải thích trong `Bản 100`** (vd: dùng thẳng `Lầu Sáng`, `Khu Bếp Hát`, `Giáp Hồn`, `Pháp sư Bất tử`, không viết `Lầu Sáng (Brighthollow)`).

---

## 9. ĐỒNG BỘ THUẬT NGỮ CHUẨN ĐỢT 1–4 (WAVE 1–4 CANON SYNC)

Toàn bộ các thuật ngữ mới phát sinh và chuẩn hóa liên đợt trong Đợt 1–4 đã được chốt thống nhất 100% vào `THU_VIEN_THUAT_NGU.json` (`1.213` mục) và `TRA_CUU_THUAT_NGU_PILLARS_OF_ETERNITY.xlsx`:

1. **Nhóm cơ chế & tài năng mới chốt (`Bản 100` / `Bản 50` giữ EN):**
   - `Implements` → **`Vũ khí phép`** (`Dangerous Implement` → **`Vũ Khí Phép Nguy Hiểm`**, tránh từ *pháp khí* kiểu tu tiên).
   - `Exhortations` (Paladin) → **`Lời Khích Lệ`** (`Reinforcing/Hastening/Liberating/Reviving Exhortation` → `Lời Khích Lệ Củng Cố / Tăng Tốc / Giải Thoát / Hồi Sinh`).
   - `Zealous Aura` → **`Hào Quang Nhiệt Huyết`**; `Spell Mastery` → **`Tinh Thông Phép Thuật`**; `Veil Piercing` → **`Xuyên Màn Chắn`**; `Stasis Shield` → **`Khiên Ngưng Đọng`**.
   - **13 Nội tại Chủng tộc:** `Fighting Spirit` (`Tinh Thần Chiến Đấu`), `Distant Advantage` (`Lợi Thế Tầm Xa`), `Elemental Endurance` (`Bền Bỉ Nguyên Tố`), `Hale and Hardy` (`Cường Tráng Bền Bỉ`), `Hunter's Instincts` (`Bản Năng Thợ Săn`), `Death's Usher` (`Sứ Giả Thần Chết`), `Battle-Forged` (`Rèn Trong Khói Lửa`), `Wellspring of Life` (`Suối Nguồn Sự Sống`), `Silver Tide` (`Thủy Triều Bạc`), `Minor Threat` (`Mối Đe Dọa Nhỏ`), `Defiant Resolve` (`Bản Lĩnh Bất Khuất`), `Towering Physique` (`Thể Hình Đồ Sộ`), `Armed to the Teeth` (`Vũ Trang Tận Răng`).
2. **Công trình Thành lũy Caed Nua (`Bản 100` — tuyệt đối thống nhất giữa UI, Stronghold, Maps & Buff nghỉ ngơi):**
   - `Eastern / Western Barbican` → **`Pháo Lầu Phía Đông / Phía Tây`** *(tách biệt hẳn với `Towers` → **`Các Tháp Canh`**)*.
   - `Forum` → **`Diễn đàn`**; `Craft Hall / Craft Shop` → **`Xưởng Rèn Đúc`**; `Brighthollow` → **`Lầu Sáng`**; `Hall of Warriors` → **`Sảnh Chiến Binh`**; `Bailey` → **`Sân Thành Ngoài`**; `Beast Vault` → **`Hầm Nhốt Quái Thú`**; `Chapel` → **`Nhà nguyện`**; `Library` → **`Thư viện`**; `Woodland Trails` → **`Đường Mòn Trong Rừng`**; `Adventurer's Hall` → **`Hội quán Nhà thám hiểm`**.
3. **Địa danh, Phe phái & Lore trọng tâm Base + The White March I & II (`Bản 100`):**
   - **Base Game:** `Defiance Bay` → **`Vịnh Kháng Cự`**; `Knights of the Crucible` → **`Hiệp sĩ Lò Luyện`**; `Forge Knight` → **`Hiệp sĩ Giáp Rèn`**; `Hand Occult` → **`Hội Bàn Tay Ẩn Bí`**; `Court of the Penitents` → **`Tòa Sám Hối`**; `Justiciar` → **`Phán quan`**; `The Beyond` / `The Between` → **`Cõi Bên Kia`** / **`Cõi Giữa`**; `Shade / Spectre / Shadow` → **`U Hồn / Hồn Ma / Bóng Tối`**; `Lich` → **`Pháp sư Bất tử`**.
   - **The White March I & II:** `The White March` → **`Vùng Biên Trắng`**; `Durgan's Battery` → **`Pháo đài Durgan`**; `White Forge` → **`Lò Rèn Trắng`**; `The Abbey of the Fallen Moon` → **`Tu viện Trăng Rơi`**; `Halls of Silence` → **`Sảnh Tĩnh Lặng`**; `Cayron's Scar` → **`Vết Sẹo Cayron`**; `Cold Morn` → **`Sương Sớm Lạnh`**; `Whitestone Hollow` → **`Thung lũng Đá Trắng`**; `Salt Well` → **`Giếng Muối`**; `Yenwood Field` → **`Cánh đồng Yenwood`**; `The Iron Flail` → **`Đoàn Chùy Sắt`**; `Torn Bannermen` → **`Đoàn Cờ Rách`**; `Tidebringer` → **`Người Gọi Triều`**; `Giftbearer` → **`Người Mang Lễ Vật`**; `Sign of the Tide` → **`Thủ Ấn Thủy Triều`**; `The Eyeless` → **`Kẻ Không Mắt`**; `Alpine Dragon` → **`Rồng Tuyết Sơn`**; `Engwithan Phylactery` → **`Hộp Chứa Hồn Engwith`**.
4. **Quy tắc vệ sinh ngôn ngữ chốt toàn bộ dự án:**
   - Từ **`vị`** chỉ dùng riêng cho **Thần linh** (vd: *vị thần Ondra*, *các vị thần*); tuyệt đối không đặt `vị` hay `viên` trước cấp bậc quân sự, quý tộc, giáo sĩ hay nghề nghiệp trần tục.
   - Không kèm ngoặc đơn tiếng Anh giải nghĩa trong `Bản 100`; bảo toàn chuẩn xác 100% hệ thống tiền tố phù phép (`Gắn phép Nhỏ/Lớn/Tích năng`, `Trữ phép`, `Đánh kích phép`, `Xác suất kích phép`, `Kích phép theo Sức bền`, `Phòng thủ kích phép`, `Hạ gục kích phép`).
