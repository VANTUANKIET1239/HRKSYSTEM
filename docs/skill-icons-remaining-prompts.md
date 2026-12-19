# Prompt tạo 25 icon kỹ năng còn lại

Đối chiếu SELECT trực tiếp DB `HRK` trên SQL Server local ngày 19/12/2026 với toàn bộ asset hiện có: 30 tướng, 60 liên kết tướng–kỹ năng, 53 SkillId. Có 28 icon riêng đã tồn tại; còn 11 kỹ năng thiếu ảnh và 14 kỹ năng đang dùng ảnh VFX/avatar. Các đoạn bên dưới là prompt để tạo ảnh; lần xử lý này chưa tạo 25 ảnh mới.

## Prompt chung — dùng cùng từng mục bên dưới

```text
Create a polished stylized-realistic mobile RPG skill icon for DCS. Use the attached hero image as the identity, costume, weapon and palette reference. Preserve the recognizable face or animal anatomy. Render one square 1024 x 1024 PNG in sRGB with a fully painted dark background, strong focal silhouette and cinematic rim lighting. Put the main action in the central 70–80% of the square, leave about 10% crop-safe margin, and make it readable at 48 x 48 and 64 x 64 pixels. Use one primary action and at most two supporting effect layers. Match the existing DCS icon style. Basic skills should be focused and compact; ultimate skills should have a distinct, stronger composition.
No text, letters, digits, UI, rarity borders, card frames, watermarks, logos, collage, contact sheet, gore, extra fingers or extra limbs. Avoid tiny full-body portraits lost inside the square, generic faces that differ from the reference, and a different character replacing the hero. Use actual PNG encoding, not another format renamed to .png. Produce one separate file for the selected SkillId with the exact filename below.
```

- Đính kèm ảnh tham chiếu của đúng mục, ghép prompt chung với phần `Prompt riêng` rồi tạo từng ảnh.
- Giữ master 1024px riêng; bản dùng trong game nên xuất PNG 256×256 và đặt đúng key trong bảng dưới, dưới thư mục [assets/](../HrkUi/src/assets/).
- Đánh giá riêng hình dạng/vũ khí và crop nhỏ. Không thay ảnh nhân vật hoặc các sprite trong [skill-vfx/](../HrkUi/src/assets/images/dcs-game/skill-vfx/).
- Hai kỹ năng của cùng tướng phải khác bố cục/động tác, không chỉ đổi màu.

## Manifest ảnh còn thiếu

| Ưu tiên | Tướng | SkillId | File PNG cần tạo |
|---|---|---|---|
| 1 — chưa có ảnh | Thanh Thái Aura | `THANH_THAI_DISRESPECTFUL_SWEEP` | `thanh-thai-disrespectful-sweep.png` |
| 1 — chưa có ảnh | Nghĩa Phục Prime | `PRIME_FORTRESS_CHARGE` | `prime-fortress-charge.png` |
| 1 — chưa có ảnh | Nghĩa Phục Prime | `PRIME_SHIELD_WARRANTY` | `prime-shield-warranty.png` |
| 1 — chưa có ảnh | Trường Kiệt Chu Mỏ | `TRUONG_KIET_SOUL_KISS` | `truong-kiet-soul-kiss.png` |
| 1 — chưa có ảnh | Tiến Dũng Tổng Đài | `TIEN_DUNG_TONG_DAI_BASIC` | `tien-dung-tong-dai-basic.png` |
| 1 — chưa có ảnh | Trường Kiệt Tốt Nghiệp Cấp 3 | `TRUONG_KIET_GRADUATION_BASIC` | `truong-kiet-graduation-basic.png` |
| 1 — chưa có ảnh | Trường Kiệt Tốt Nghiệp Cấp 3 | `TRUONG_KIET_GRADUATION_ENERGY` | `truong-kiet-graduation-energy.png` |
| 1 — chưa có ảnh | Quốc Nhân Tốt Nghiệp Cấp 3 | `QUOC_NHAN_GRADUATION_BASIC` | `quoc-nhan-graduation-basic.png` |
| 1 — chưa có ảnh | Quốc Nhân Tốt Nghiệp Cấp 3 | `QUOC_NHAN_GRADUATION_ENERGY` | `quoc-nhan-graduation-energy.png` |
| 1 — chưa có ảnh | Quốc Nhân Chạy Ngay Đi | `QUOC_NHAN_RUN_NOW_BASIC` | `quoc-nhan-run-now-basic.png` |
| 1 — chưa có ảnh | Quốc Nhân Chạy Ngay Đi | `QUOC_NHAN_RUN_NOW_ENERGY` | `quoc-nhan-run-now-energy.png` |
| 2 — thay ảnh dùng chung | Trọng Chưa Nổ | `TRONG_CHUA_NO_BASIC` | `trong-chua-no-basic.png` |
| 2 — thay ảnh dùng chung | Trọng Chưa Nổ | `TRONG_CHUA_NO_THREE_SECONDS` | `trong-chua-no-three-seconds.png` |
| 2 — thay ảnh dùng chung | Quang Vinh THCS | `QUANG_VINH_THCS_BASIC` | `quang-vinh-thcs-basic.png` |
| 2 — thay ảnh dùng chung | Quang Vinh THCS | `QUANG_VINH_THCS_HONOR_BARRIER` | `quang-vinh-thcs-honor-barrier.png` |
| 2 — thay ảnh dùng chung | Nguyên Xàm Lớn | `NGUYEN_XAM_LON_BASIC` | `nguyen-xam-lon-basic.png` |
| 2 — thay ảnh dùng chung | Nguyên Xàm Lớn | `NGUYEN_XAM_LON_BOSS_ENTERS` | `nguyen-xam-lon-boss-enters.png` |
| 2 — thay ảnh dùng chung | Tiến Dũng Xuân | `TIEN_DUNG_XUAN_BASIC` | `tien-dung-xuan-basic.png` |
| 2 — thay ảnh dùng chung | Tiến Dũng Xuân | `TIEN_DUNG_XUAN_TEN_THOUSAND_GLYPHS` | `tien-dung-xuan-ten-thousand-glyphs.png` |
| 2 — thay ảnh dùng chung | Văn Trọng Điện Vàng | `VAN_TRONG_DIEN_VANG_BASIC` | `van-trong-dien-vang-basic.png` |
| 2 — thay ảnh dùng chung | Văn Trọng Điện Vàng | `VAN_TRONG_DIEN_VANG_CHAIN_LIGHTNING` | `van-trong-dien-vang-chain-lightning.png` |
| 2 — thay ảnh dùng chung | Tường Long Cấp 3 | `TUONG_LONG_CAP_3_BASIC` | `tuong-long-cap-3-basic.png` |
| 2 — thay ảnh dùng chung | Tường Long Cấp 3 | `TUONG_LONG_CAP_3_CLASS_BELL` | `tuong-long-cap-3-class-bell.png` |
| 2 — thay ảnh dùng chung | Siba Thiên Thần | `SIBA_ANGEL_GENTLE_WING` | `siba-angel-gentle-wing.png` |
| 2 — thay ảnh dùng chung | Siba Thiên Thần | `SIBA_CELESTIAL_PROTECTION` | `siba-celestial-protection.png` |

Tất cả 25 file trong bảng dùng key `images/dcs-game/skills/<filename>`. Ưu tiên 1 có 11 ảnh; ưu tiên 2 có 14 ảnh.

## Prompt riêng theo kỹ năng

### 1. Thanh Thái Aura — Quét Cho Có

- SkillId: `THANH_THAI_DISRESPECTFUL_SWEEP`; loại: `NORMAL`.
- Ảnh tham chiếu: [thanh-thai-aura.png](../HrkUi/src/assets/images/dcs-game/heroes/thanh-thai-aura.png).
- Nhận diện bắt buộc: Giữ nam trùm áo choàng đỏ rách, giáp tối, một tay che mặt và cây chổi cán dài có chi tiết đỏ đen. Phép đỏ crimson; chổi vẫn là chổi.
- Nội dung kỹ năng hiện tại trong DB: Thanh Thái Aura vẫn giữ một tay che mặt, dùng tay còn lại quét cây chổi một cách hờ hững như đang phủi một thứ không đáng quan tâm. Gây 70% ATK Sát thương Vật lý và 60% Magic Damage Sát thương Phép. Nhận +10 Bá Khí. Ở trạng thái Full Aura Farming, đòn đánh có Độ Chính Xác Tuyệt Đối và áp dụng 1 tầng Mất Tự Tin.
- Đầu ra: `images/dcs-game/skills/thanh-thai-disrespectful-sweep.png`.

**Prompt riêng:**

```text
Create a square mobile RPG basic-skill icon. The referenced red-hooded man keeps one hand covering his face while the other casually sweeps his unmistakable long broom across the foreground. Use a short low crimson arc, a thin trail of dust and one restrained lightning spark to suggest an effortless dismissive strike. Crop at the upper torso, keep the broom head large and readable, and retain the ragged red cloak and dark armor. This is a compact basic attack with a dry, unimpressed attitude; reserve the enormous branching storm for his existing ultimate icon.
```

### 2. Nghĩa Phục Prime — Thành Trì Prime: Không Ai Được Phép Ngã

- SkillId: `PRIME_FORTRESS_CHARGE`; loại: `ENERGY`.
- Ảnh tham chiếu: [nghia-phuc-prime.png](../HrkUi/src/assets/images/dcs-game/heroes/nghia-phuc-prime.png).
- Nhận diện bắt buộc: Giữ khuôn mặt nam, giáp nặng xanh lam–bạc viền vàng, khiên tháp rất lớn và đường năng lượng xanh. Nhấn khiên và chất liệu kim loại, cảm giác hộ vệ.
- Nội dung kỹ năng hiện tại trong DB: Dựng thành trì năng lượng khổng lồ lao thẳng sang đội hình đối phương, gây 60% ATK sát thương vật lý lên toàn bộ kẻ địch (không crit). Kẻ địch trúng đòn nhận hiệu ứng Lung Lay (trừ 15 điểm thanh hành động và giảm 10% Tốc độ trong 1 lượt). Chọn ngẫu nhiên tối đa 3 kẻ địch và gây hiệu ứng Vỡ Trận (giảm 15% sát thương gây ra trong 2 lượt). Sau đó thành trì quay về bao phủ toàn bộ đồng minh, tạo khiên bằng 10% Max HP + 120% DEF của Nghĩa Phục Prime (tối đa 25% Max HP của mục tiêu) trong 2 lượt, và Nghĩa Phục Prime nhận trạng thái Hộ Vệ Prime trong 2 lượt: chuyển hướng 35% sát thương trực tiếp từ đồng minh về bản thân (không để máu tụt dưới 1 HP). Mỗi lần nhận sát thương thay tích 1 tầng Áp Lực (tối đa 5 tầng). Khi đạt 5 tầng hoặc khi Hộ Vệ Prime kết thúc, giải phóng Áp Lực: hồi 2% Max HP và gây 20% DEF sát thương vật lý lên toàn bộ kẻ địch với mỗi tầng Áp Lực tích lũy.
- Đầu ra: `images/dcs-game/skills/prime-fortress-charge.png`.

**Prompt riêng:**

```text
Create a square mobile RPG ultimate-skill icon. The referenced tower shield expands into a monumental blue energy fortress charging diagonally across the frame. Its front edge strikes dark enemy silhouettes, while a broad return arc curves into a protective dome around small allied silhouettes behind the fortress. Preserve the distinctive blue, silver and gold shield architecture. Make one fortress silhouette the dominant shape, with a powerful cyan core, sturdy layered battlements and a few pressure cracks. Convey both a crushing advance and protection of the whole team without overcrowding the icon.
```

### 3. Nghĩa Phục Prime — Khiên Này Có Bảo Hành

- SkillId: `PRIME_SHIELD_WARRANTY`; loại: `NORMAL`.
- Ảnh tham chiếu: [nghia-phuc-prime.png](../HrkUi/src/assets/images/dcs-game/heroes/nghia-phuc-prime.png).
- Nhận diện bắt buộc: Giữ khuôn mặt nam, giáp nặng xanh lam–bạc viền vàng, khiên tháp rất lớn và đường năng lượng xanh. Nhấn khiên và chất liệu kim loại, cảm giác hộ vệ.
- Nội dung kỹ năng hiện tại trong DB: Nghĩa Phục Prime dùng khiên đánh một kẻ địch, gây 90% ATK sát thương vật lý. Khi đánh trúng, tạo khiên bằng 8% Max HP của Nghĩa Phục Prime cho đồng minh có phần trăm máu thấp nhất trong 2 lượt (nếu đã có khiên thì hồi thêm 4% Max HP và làm mới thời gian). Đồng thời Nghĩa Phục Prime nhận 1 tầng Kiên Cố (+5% DEF và +5% Kháng Phép, tối đa 4 tầng). Khi đạt 4 tầng Kiên Cố, tạo khiên bằng 12% Max HP cho bản thân và giải phóng toàn bộ tầng Kiên Cố.
- Đầu ra: `images/dcs-game/skills/prime-shield-warranty.png`.

**Prompt riêng:**

```text
Create a square mobile RPG basic-skill icon centered on the referenced blue-and-silver tower shield being driven forward in a close-range shield bash. Show one armored gauntlet and a small part of the recognizable knight behind the shield. A compact cyan protective shield blooms beside a single small ally silhouette, while restrained angular blue reinforcement plates suggest fortitude. The tower shield occupies most of the frame, with crisp steel edges and gold trim. Use a diagonal impact composition and a tight burst of light so the defensive strike is readable at 64 pixels.
```

### 4. Trường Kiệt Chu Mỏ — Nụ Hôn Đoạt Hồn

- SkillId: `TRUONG_KIET_SOUL_KISS`; loại: `ENERGY`.
- Ảnh tham chiếu: [truong-kiet-chu-mo-epic.png](../HrkUi/src/assets/images/dcs-game/heroes/truong-kiet-chu-mo-epic.png).
- Nhận diện bắt buộc: Giữ nam tóc đen, áo khoác đen cổ magenta, vòng năng lượng tím hồng quanh tay và tư thế chiến đấu. Hiệu ứng là cộng hưởng âm ba.
- Nội dung kỹ năng hiện tại trong DB: Dồn năng lượng hội tụ thành nụ hôn cộng hưởng âm ba cực đại, gây 205% ATK Sát thương Vật lý lên mục tiêu đơn và có 45% khiến mục tiêu Hoảng Loạn trong 1 lượt (không thể nhận khiên).
- Đầu ra: `images/dcs-game/skills/truong-kiet-soul-kiss.png`.

**Prompt riêng:**

```text
Create a square mobile RPG ultimate icon using the referenced black-haired man in a black jacket with magenta trim. A sharp forward hand gesture and a brief pursed-lip silhouette release a huge concentrated magenta resonance ring through one dark enemy silhouette. Fractured violet sound-wave fragments and a broken shield outline imply panic and loss of protection. Keep the referenced face and collar visible in a cropped corner, while the luminous ring dominates the image. Use an intense focused single-target composition, distinct from the smaller basic kiss pulse. No romantic couple, writing or gore.
```

### 5. Tiến Dũng Tổng Đài — Ping Cuộc Gọi

- SkillId: `TIEN_DUNG_TONG_DAI_BASIC`; loại: `NORMAL`.
- Ảnh tham chiếu: [tien-dung-tong-dai-epic.png](../HrkUi/src/assets/images/dcs-game/heroes/tien-dung-tong-dai-epic.png).
- Nhận diện bắt buộc: Giữ nam đeo kính, áo khoác dài xanh navy, hologram cyan và đường liên lạc vàng quanh cánh tay. Giao diện là hình học trừu tượng.
- Nội dung kỹ năng hiện tại trong DB: Phóng tín hiệu viễn thông dữ liệu gây 105% Magic Damage Sát thương Phép lên mục tiêu, có 25% làm Câm Lặng mục tiêu trong 1 lượt.
- Đầu ra: `images/dcs-game/skills/tien-dung-tong-dai-basic.png`.

**Prompt riêng:**

```text
Create a square mobile RPG basic-skill icon. The referenced bespectacled man in a navy technology coat operates one compact cyan holographic call panel in the foreground. A narrow clean packet of light shoots from his fingers toward one enemy silhouette and ends in a disrupted circular waveform to suggest silence. Add only a few warm-gold communication nodes, with no readable interface text. Preserve his glasses, dark hair and recognizable hand gesture. Favor a tight one-panel composition and a single sharp signal, clearly simpler than his multi-target emergency conference ultimate.
```

### 6. Trường Kiệt Tốt Nghiệp Cấp 3 — Bảo Vệ Lễ Tốt Nghiệp

- SkillId: `TRUONG_KIET_GRADUATION_BASIC`; loại: `NORMAL`.
- Ảnh tham chiếu: [truong-kiet-tot-nghiep-cap-3.png](../HrkUi/src/assets/images/dcs-game/heroes/truong-kiet-tot-nghiep-cap-3.png).
- Nhận diện bắt buộc: Giữ nam với mũ tốt nghiệp đỏ, lễ phục/giáp đỏ vàng nhiều chi tiết và cuộn bằng lớn. Tông đỏ–vàng, vai trò tuyến đầu bảo hộ.
- Nội dung kỹ năng hiện tại trong DB: Gây 115% ATK sát thương vật lý lên mục tiêu. Tạo khiên bằng 8% Max HP của bản thân cho đồng minh có % HP thấp nhất trong 2 lượt (tăng thành 11% Max HP nếu đang có đủ 3 Tín Chỉ). Khi nhận đòn trực tiếp nhận 1 Tín Chỉ (+6% DEF & Kháng Phép/tầng, tối đa 3).
- Đầu ra: `images/dcs-game/skills/truong-kiet-graduation-basic.png`.

**Prompt riêng:**

```text
Create a square mobile RPG basic-skill icon of the referenced red-and-gold graduation guardian. His armored forearm thrusts an illuminated diploma scroll forward as a short physical strike; the scroll unfurls a compact warm-gold shield around one small ally silhouette. Show the recognizable red mortarboard and a cropped part of his face above the action. Use sturdy gold geometry and a single red ribbon to unify attack and protection. Keep the scroll and shield dominant, with a limited compact impact burst and no readable writing on the diploma.
```

### 7. Trường Kiệt Tốt Nghiệp Cấp 3 — Thủ Khoa Đứng Tuyến Đầu

- SkillId: `TRUONG_KIET_GRADUATION_ENERGY`; loại: `ENERGY`.
- Ảnh tham chiếu: [truong-kiet-tot-nghiep-cap-3.png](../HrkUi/src/assets/images/dcs-game/heroes/truong-kiet-tot-nghiep-cap-3.png).
- Nhận diện bắt buộc: Giữ nam với mũ tốt nghiệp đỏ, lễ phục/giáp đỏ vàng nhiều chi tiết và cuộn bằng lớn. Tông đỏ–vàng, vai trò tuyến đầu bảo hộ.
- Nội dung kỹ năng hiện tại trong DB: Gây 105% ATK sát thương vật lý lên toàn bộ hàng trước đối phương. Tiêu thụ toàn bộ Tín Chỉ và tạo khiên cho toàn bộ đồng minh còn sống bằng 9% Max HP (+2% Max HP mỗi Tín Chỉ đã tiêu thụ) trong 2 lượt. Nếu tiêu thụ đủ 3 tầng, nhận 20% Giảm Sát Thương trong 2 lượt.
- Đầu ra: `images/dcs-game/skills/truong-kiet-graduation-energy.png`.

**Prompt riêng:**

```text
Create a square mobile RPG ultimate icon of the referenced red-and-gold graduation guardian standing at the front line. His broad diploma scroll unfolds into a massive protective wall of golden shields, with a sweeping red-gold strike crossing the enemy front line. Three abstract luminous academic seals float above the wall, suggesting stored credits being spent; draw geometric seals without letters or numbers. Small allied silhouettes shelter behind the central guardian. Keep the red mortarboard, ornate robe and large scroll recognizable. Use one bold wall silhouette and a stronger gold flare than the basic-skill icon.
```

### 8. Quốc Nhân Tốt Nghiệp Cấp 3 — Nhận Xét Bên Lề

- SkillId: `QUOC_NHAN_GRADUATION_BASIC`; loại: `NORMAL`.
- Ảnh tham chiếu: [quoc-nhan-tot-nghiep-cap-3.png](../HrkUi/src/assets/images/dcs-game/heroes/quoc-nhan-tot-nghiep-cap-3.png).
- Nhận diện bắt buộc: Giữ nam đeo kính, mũ tốt nghiệp đỏ, lễ phục đỏ vàng và sách phép mở. Tông cam–vàng, các ấn chú hình học quanh trang sách.
- Nội dung kỹ năng hiện tại trong DB: Gây 120% Magic Damage sát thương phép lên một kẻ địch và khắc 1 tầng Luận Điểm trong 3 lượt (mỗi tầng tăng 4% sát thương phép nhận từ riêng Quốc Nhân, tối đa 12%). Nếu mục tiêu đã đủ 3 tầng, giảm 10% Kháng Phép trong 2 lượt (chỉ refresh, không stack).
- Đầu ra: `images/dcs-game/skills/quoc-nhan-graduation-basic.png`.

**Prompt riêng:**

```text
Create a square mobile RPG basic-skill icon. The referenced bespectacled graduate mage in a red mortarboard and red-gold robe holds an open thesis book close to the foreground. One thin orange magical argument-stroke leaves the page and brands a single dark target with a small angular seal. Preserve the glasses and academic hat in a cropped portrait behind the book. A few floating blank page fragments and restrained amber sparks support the scholarly magic. Keep one book and one focused spell as the main readable forms; all marks must be abstract and contain no legible script.
```

### 9. Quốc Nhân Tốt Nghiệp Cấp 3 — Hội Đồng Phản Biện

- SkillId: `QUOC_NHAN_GRADUATION_ENERGY`; loại: `ENERGY`.
- Ảnh tham chiếu: [quoc-nhan-tot-nghiep-cap-3.png](../HrkUi/src/assets/images/dcs-game/heroes/quoc-nhan-tot-nghiep-cap-3.png).
- Nhận diện bắt buộc: Giữ nam đeo kính, mũ tốt nghiệp đỏ, lễ phục đỏ vàng và sách phép mở. Tông cam–vàng, các ấn chú hình học quanh trang sách.
- Nội dung kỹ năng hiện tại trong DB: Gây 115% Magic Damage sát thương phép lên tối đa 3 kẻ địch còn sống. Sau đó tiêu thụ toàn bộ Luận Điểm trên từng mục tiêu, mỗi tầng gây thêm 18% Magic Damage. Nếu tiêu thụ đủ 3 tầng trên mục tiêu, có 50% tỉ lệ làm Câm Lặng mục tiêu trong 1 lượt.
- Đầu ra: `images/dcs-game/skills/quoc-nhan-graduation-energy.png`.

**Prompt riêng:**

```text
Create a square mobile RPG ultimate icon centered on the referenced graduate mage's open spellbook. Three distinct orange-gold verdict seals burst from the pages toward three small enemy silhouettes. Around the targets, stacked geometric argument rings fracture into light, suggesting accumulated arguments being consumed and a silencing verdict. Keep the referenced glasses, red graduation cap and ornate red-gold sleeves visible behind the large book. Use a triangular three-way spell composition, a brilliant amber center and deep red-violet shadows. Avoid adding unrelated committee members, readable letters, numbers or text on the pages.
```

### 10. Quốc Nhân Chạy Ngay Đi — Lửa Nến Xuyên Hàng

- SkillId: `QUOC_NHAN_RUN_NOW_BASIC`; loại: `NORMAL`.
- Ảnh tham chiếu: [quoc-nhan-chay-ngay-di.png](../HrkUi/src/assets/images/dcs-game/heroes/quoc-nhan-chay-ngay-di.png).
- Nhận diện bắt buộc: Giữ nam tóc đỏ, giáp/áo choàng đen đỏ, các dải lửa crimson quấn quanh cánh tay. Dùng nến đỏ và ma thuật nguyền ấn theo mô tả kỹ năng.
- Nội dung kỹ năng hiện tại trong DB: Phóng luồng lửa ma thuật xuyên hàng dọc trước mặt. Nếu hàng có >= 2 kẻ địch, gây 60% Magic Damage cho mỗi người; nếu chỉ có 1 kẻ địch, gây 120% Magic Damage. Nếu mục tiêu trúng đòn mang dấu Chạy Ngay Đi, tiêu thụ dấu và kích hoạt vệt lửa quét dọc gây thêm 75% Magic Damage và Choáng 1 lượt.
- Đầu ra: `images/dcs-game/skills/quoc-nhan-run-now-basic.png`.

**Prompt riêng:**

```text
Create a square mobile RPG basic-skill icon of the referenced red-haired caster in black-and-crimson armor. His dark gauntlet channels a red candle into one narrow spear of magical fire cutting a straight vertical lane through two small enemy silhouettes. A compact curse mark on the nearest silhouette flares on contact, with a restrained secondary ripple. Preserve a glimpse of the red hair, high black collar and ember-lined armor. Use clear candle, hand and straight flame silhouettes; the focused lane attack should read differently from the broad field of curse seals in the ultimate.
```

### 11. Quốc Nhân Chạy Ngay Đi — Chạy Ngay Đi

- SkillId: `QUOC_NHAN_RUN_NOW_ENERGY`; loại: `ENERGY`.
- Ảnh tham chiếu: [quoc-nhan-chay-ngay-di.png](../HrkUi/src/assets/images/dcs-game/heroes/quoc-nhan-chay-ngay-di.png).
- Nhận diện bắt buộc: Giữ nam tóc đỏ, giáp/áo choàng đen đỏ, các dải lửa crimson quấn quanh cánh tay. Dùng nến đỏ và ma thuật nguyền ấn theo mô tả kỹ năng.
- Nội dung kỹ năng hiện tại trong DB: Thắp nến đỏ ma mị đặt dấu ấn Chạy Ngay Đi lên toàn bộ kẻ địch còn sống ở hàng trước (nếu hàng trước hết người thì fallback sang hàng sau). Dấu ấn giảm 30% Kháng Phép trong 3 lượt và sẵn sàng phát nổ khi trúng đòn cơ bản.
- Đầu ra: `images/dcs-game/skills/quoc-nhan-run-now-energy.png`.

**Prompt riêng:**

```text
Create a square mobile RPG ultimate-skill icon. Place a thick crimson candle with dripping wax prominently in the foreground, held by the referenced red-haired man in dark red-black armor. Its ominous flame spreads into a row of red burning curse seals beneath several dark enemy silhouettes. Keep the caster's red hair and black collar recognizable behind the flame. Use deep charcoal shadows, saturated crimson and a few hot orange highlights, with a broad low sweeping composition that conveys a delayed magical threat rather than an immediate explosion. No text or readable markings.
```

### 12. Trọng Chưa Nổ — Rút Chốt Thử Thôi

- SkillId: `TRONG_CHUA_NO_BASIC`; loại: `NORMAL`.
- Ảnh tham chiếu: [trong-chua-no-rare.png](../HrkUi/src/assets/images/dcs-game/heroes/trong-chua-no-rare.png).
- Nhận diện bắt buộc: Giữ nam dáng mảnh, mũ bảo hiểm đen, kính chắn lớn, nụ cười và bộ đồ trinh sát xanh xám có điểm cam. Dùng khối năng lượng hẹn giờ hư cấu.
- Nội dung kỹ năng hiện tại trong DB: Rút chốt thử một khối kích nổ công nghệ rồi lướt nhanh tới tấn công mục tiêu, gây 105% ATK Sát thương Vật lý.
- Đầu ra: `images/dcs-game/skills/trong-chua-no-basic.png`.

**Prompt riêng:**

```text
Create a square mobile RPG basic-skill icon using the referenced slim helmeted urban demolition scout. In a close three-quarter crop, his gloved hand pulls a glowing safety loop from a small fictional cyan-orange energy charge while his body begins a quick forward dash. Preserve the black helmet, oversized dark visor, mischievous smile and steel-blue suit with orange tabs. Use a compact slash-like motion trail and one restrained warning glow. The energy gadget must look stylized and fictional, with no internal construction diagram, real explosive details or readable timer digits.
```

### 13. Trọng Chưa Nổ — Ba Giây Chưa Nổ

- SkillId: `TRONG_CHUA_NO_THREE_SECONDS`; loại: `ENERGY`.
- Ảnh tham chiếu: [trong-chua-no-rare.png](../HrkUi/src/assets/images/dcs-game/heroes/trong-chua-no-rare.png).
- Nhận diện bắt buộc: Giữ nam dáng mảnh, mũ bảo hiểm đen, kính chắn lớn, nụ cười và bộ đồ trinh sát xanh xám có điểm cam. Dùng khối năng lượng hẹn giờ hư cấu.
- Nội dung kỹ năng hiện tại trong DB: Ném khối chất nổ hẹn giờ vào chân mục tiêu rồi lùi lại kích hoạt. Gây 175% ATK Sát thương Vật lý và có 30% cơ hội khiến mục tiêu rơi vào trạng thái Hoảng Loạn trong 1 lượt.
- Đầu ra: `images/dcs-game/skills/trong-chua-no-three-seconds.png`.

**Prompt riêng:**

```text
Create a square mobile RPG ultimate icon. A compact fictional orange-and-cyan timed energy charge arcs down toward a dark target's feet, casting a bright warning ring on the ground. Behind it, the referenced helmeted scout recoils into a quick retreat with a handheld trigger, his visor and mischievous grin still recognizable. Build suspense through a pulsing amber core and a few sparks just before detonation, with a crisp curved throw trail. Keep the charge dominant and avoid a generic giant fireball. No readable countdown, numbers, real explosive mechanism or schematic.
```

### 14. Quang Vinh THCS — Trực Nhật Kiên Cường

- SkillId: `QUANG_VINH_THCS_BASIC`; loại: `NORMAL`.
- Ảnh tham chiếu: [quang-vinh-thcs-rare.png](../HrkUi/src/assets/images/dcs-game/heroes/quang-vinh-thcs-rare.png).
- Nhận diện bắt buộc: Giữ nam mặt tròn tóc ngắn, áo kem viền đỏ, giáp đệm navy và khiên tròn huy hiệu trừu tượng. Tông kem, đỏ gạch, vàng ấm; hộ vệ học đường gần gũi.
- Nội dung kỹ năng hiện tại trong DB: Dựng khiên học sinh húc mạnh vào mục tiêu gây 90% ATK Sát thương Vật lý. Sau đó tự tăng 10% DEF trong 1 lượt.
- Đầu ra: `images/dcs-game/skills/quang-vinh-thcs-basic.png`.

**Prompt riêng:**

```text
Create a square mobile RPG basic-skill icon centered on the referenced school guardian's cream circular shield with brick-red trim and abstract navy crest. The shield slams forward at one close dark enemy silhouette, producing a short gold impact arc. Show a cropped glimpse of his friendly round face, short black hair, cream uniform and navy padding behind the shield. A thin defensive rim remains wrapped around his forearm, suggesting personal fortification. Favor a simple forward shield-bash composition and warm dependable lighting; keep the emblem abstract without any school name or lettering.
```

### 15. Quang Vinh THCS — Hàng Rào Danh Dự

- SkillId: `QUANG_VINH_THCS_HONOR_BARRIER`; loại: `ENERGY`.
- Ảnh tham chiếu: [quang-vinh-thcs-rare.png](../HrkUi/src/assets/images/dcs-game/heroes/quang-vinh-thcs-rare.png).
- Nhận diện bắt buộc: Giữ nam mặt tròn tóc ngắn, áo kem viền đỏ, giáp đệm navy và khiên tròn huy hiệu trừu tượng. Tông kem, đỏ gạch, vàng ấm; hộ vệ học đường gần gũi.
- Nội dung kỹ năng hiện tại trong DB: Đập mạnh tấm khiên xuống đất tạo chấn động gây 65% ATK Sát thương Vật lý lên toàn bộ kẻ địch, đồng thời tạo một lớp khiên bảo hộ bằng 10% Max HP của bản thân cho toàn bộ đồng minh trong 2 lượt.
- Đầu ra: `images/dcs-game/skills/quang-vinh-thcs-honor-barrier.png`.

**Prompt riêng:**

```text
Create a square mobile RPG ultimate icon of the referenced sturdy school guardian driving his cream-and-red circular shield into the ground. A low warm-gold shockwave spreads toward dark enemies, while a row of translucent shield plates rises around small allied silhouettes. Preserve the short black hair, rounded friendly face, cream training shirt with red trim and navy protection. Make the planted shield and protective semicircle the two main shapes. The result should feel grounded, reassuring and stronger than his basic bash, with no cathedral-scale armor, written crest or floating text.
```

### 16. Nguyên Xàm Lớn — Nói Một Là Một

- SkillId: `NGUYEN_XAM_LON_BASIC`; loại: `NORMAL`.
- Ảnh tham chiếu: [nguyen-xam-lon-rare.png](../HrkUi/src/assets/images/dcs-game/heroes/nguyen-xam-lon-rare.png).
- Nhận diện bắt buộc: Giữ tóc mái đen, áo caro đỏ, áo phao navy không tay, bảo hộ cẳng tay xám và găng khuếch đại âm. Tính cách tự tin, khí thế khu phố.
- Nội dung kỹ năng hiện tại trong DB: Tung cú đấm âm thanh uy lực gây 110% ATK Sát thương Vật lý lên mục tiêu, có 20% giảm 15% DEF của mục tiêu trong 1 lượt.
- Đầu ra: `images/dcs-game/skills/nguyen-xam-lon-basic.png`.

**Prompt riêng:**

```text
Create a square mobile RPG basic-skill icon of the referenced youthful street bruiser. A gray sound-amplifier gauntlet punches toward the viewer, releasing one compressed red-white pressure ring that dents a dark armor silhouette. Keep the straight black fringe, red plaid sleeve and sleeveless navy padded vest visible behind the oversized foreground fist. Use steel gray, muted crimson and cold white highlights, with a short decisive impact. Convey a confident humorous neighborhood fighter rather than a huge fantasy bodybuilder. Keep the fist, plaid cuff and clean pressure ring readable at 64 pixels.
```

### 17. Nguyên Xàm Lớn — Đại Ca Xuống Sân

- SkillId: `NGUYEN_XAM_LON_BOSS_ENTERS`; loại: `ENERGY`.
- Ảnh tham chiếu: [nguyen-xam-lon-rare.png](../HrkUi/src/assets/images/dcs-game/heroes/nguyen-xam-lon-rare.png).
- Nhận diện bắt buộc: Giữ tóc mái đen, áo caro đỏ, áo phao navy không tay, bảo hộ cẳng tay xám và găng khuếch đại âm. Tính cách tự tin, khí thế khu phố.
- Nội dung kỹ năng hiện tại trong DB: Dậm chân thị uy giáng dấu ấn áp chế lên toàn bộ hàng trước kẻ địch gây 105% ATK Sát thương Vật lý mỗi mục tiêu, đồng thời tự tăng 10% ATK trong 2 lượt.
- Đầu ra: `images/dcs-game/skills/nguyen-xam-lon-boss-enters.png`.

**Prompt riêng:**

```text
Create a square mobile RPG ultimate icon. The referenced red-plaid, navy-vest street bruiser stamps one boot heavily into the ground, releasing a broad rectangular pressure seal across the enemy front line. His sound-amplifier gauntlet rises beside him, gathering a restrained red-white aura of confidence. Preserve his black fringe, youthful face and compact gray forearm guards. Show a few cracked stone fragments and flattened dark enemy silhouettes to suggest suppression. Use a low-angle boot-and-gauntlet composition with one geometric authority seal; avoid readable words, gang logos, firearms or throne imagery.
```

### 18. Tiến Dũng Xuân — Khai Bút Đầu Xuân

- SkillId: `TIEN_DUNG_XUAN_BASIC`; loại: `NORMAL`.
- Ảnh tham chiếu: [tien-dung-xuan-rare.png](../HrkUi/src/assets/images/dcs-game/heroes/tien-dung-xuan-rare.png).
- Nhận diện bắt buộc: Giữ nam đeo kính, áo dài vàng hoa văn, tóc đen và bút thư pháp lớn. Bảng màu vàng kim, đen mực và sắc xuân ấm.
- Nội dung kỹ năng hiện tại trong DB: Vung bút vẽ nét mực vàng đen hóa thành phiến giấy phép thuật gây 100% Magic Damage Sát thương Phép lên mục tiêu, có 20% khiến mục tiêu bị Câm Lặng trong 1 lượt.
- Đầu ra: `images/dcs-game/skills/tien-dung-xuan-basic.png`.

**Prompt riêng:**

```text
Create a square mobile RPG basic-skill icon of the referenced bespectacled scholar in a gold patterned ao dai. A large calligraphy brush draws one black-and-gold ink stroke, which becomes a single flying paper talisman heading toward a dark target. Preserve the glasses, short dark hair and gold sleeve near the hand. The talisman contains flowing abstract ink shapes with no readable characters. Use soft cream paper, glossy black ink and a concentrated warm-gold edge, with a few restrained spring petals. Keep one brush, one stroke and one talisman as the clear basic-action silhouette.
```

### 19. Tiến Dũng Xuân — Vạn Tự Khai Hoa

- SkillId: `TIEN_DUNG_XUAN_TEN_THOUSAND_GLYPHS`; loại: `ENERGY`.
- Ảnh tham chiếu: [tien-dung-xuan-rare.png](../HrkUi/src/assets/images/dcs-game/heroes/tien-dung-xuan-rare.png).
- Nhận diện bắt buộc: Giữ nam đeo kính, áo dài vàng hoa văn, tóc đen và bút thư pháp lớn. Bảng màu vàng kim, đen mực và sắc xuân ấm.
- Nội dung kỹ năng hiện tại trong DB: Vẽ vòng trận thư pháp tỏa ra muôn ấn phép mùa xuân giáng xuống toàn bộ kẻ địch gây 70% Magic Damage Sát thương Phép. Mỗi mục tiêu có 30% bị giảm 15% Kháng Phép trong 2 lượt.
- Đầu ra: `images/dcs-game/skills/tien-dung-xuan-ten-thousand-glyphs.png`.

**Prompt riêng:**

```text
Create a square mobile RPG ultimate icon. The referenced gold-ao-dai scholar sweeps his giant calligraphy brush through a broad circular seal of black ink and radiant gold. Multiple abstract paper sigils blossom outward over small dark enemy silhouettes, interspersed with delicate apricot flowers and warm spring light. Keep the glasses, gold embroidered sleeve and brush recognizable; let the circular ink formation dominate the frame. Use a lavish but uncluttered black-gold floral spell composition, clearly more expansive than the single talisman basic icon. All glyphs must remain nonlinguistic, without legible calligraphy or numbers.
```

### 20. Văn Trọng Điện Vàng — Tĩnh Điện Má Hồng

- SkillId: `VAN_TRONG_DIEN_VANG_BASIC`; loại: `NORMAL`.
- Ảnh tham chiếu: [van-trong-dien-vang-rare.png](../HrkUi/src/assets/images/dcs-game/heroes/van-trong-dien-vang-rare.png).
- Nhận diện bắt buộc: Giữ nam mặc hood vàng có tai nhọn như ảnh, giáp/vải tối, linh cầu điện vàng trên bàn tay. Nhân vật vẫn là người; linh cầu là đạo cụ chính.
- Nội dung kỹ năng hiện tại trong DB: Phóng tia điện vàng từ linh cầu sấm sét gây 95% Magic Damage Sát thương Phép lên mục tiêu, có 25% làm lùi 10 điểm thanh hành động của mục tiêu.
- Đầu ra: `images/dcs-game/skills/van-trong-dien-vang-basic.png`.

**Prompt riêng:**

```text
Create a square mobile RPG basic-skill icon of the referenced human caster in a bright yellow pointed-ear hood. A compact golden electric orb floats above one gloved hand and releases a single zigzag bolt toward a dark target. Include part of his recognizable human face and the dark fabric under the yellow hood. Use yellow-gold lightning, warm cheek reflections and deep navy shadows, with a tiny recoil ripple around the target to imply delayed action. Keep the orb and single bolt crisp; the hood remains clothing on a person, not an animal transformation.
```

### 21. Văn Trọng Điện Vàng — Điện Vàng Liên Hoàn

- SkillId: `VAN_TRONG_DIEN_VANG_CHAIN_LIGHTNING`; loại: `ENERGY`.
- Ảnh tham chiếu: [van-trong-dien-vang-rare.png](../HrkUi/src/assets/images/dcs-game/heroes/van-trong-dien-vang-rare.png).
- Nhận diện bắt buộc: Giữ nam mặc hood vàng có tai nhọn như ảnh, giáp/vải tối, linh cầu điện vàng trên bàn tay. Nhân vật vẫn là người; linh cầu là đạo cụ chính.
- Nội dung kỹ năng hiện tại trong DB: Khai hỏa luồng điện vàng liên hoàn giật qua tối đa 3 kẻ địch khác nhau, gây 85% Magic Damage Sát thương Phép mỗi mục tiêu. Mỗi mục tiêu trúng đòn có 30% độc lập bị Choáng trong 1 lượt.
- Đầu ra: `images/dcs-game/skills/van-trong-dien-vang-chain-lightning.png`.

**Prompt riêng:**

```text
Create a square mobile RPG ultimate icon. The referenced yellow-hooded human caster channels a brilliant golden electric orb into a chain of lightning connecting exactly three distinct dark enemy silhouettes. Make the links form a clear angular triangle, each contact ending in a compact luminous stun halo. Preserve the pointed-ear yellow hood, recognizable human face, dark gloves and orb held above his palm. Use a brilliant white-gold center with saturated yellow arcs and dark navy negative space. Favor three bold contacts over dozens of thin particles so the chain remains readable as a small skill icon.
```

### 22. Tường Long Cấp 3 — Giao Bài Tận Nơi

- SkillId: `TUONG_LONG_CAP_3_BASIC`; loại: `NORMAL`.
- Ảnh tham chiếu: [tuong-long-cap-3-rare.png](../HrkUi/src/assets/images/dcs-game/heroes/tuong-long-cap-3-rare.png).
- Nhận diện bắt buộc: Giữ nam tóc ngắn, áo khoác xanh lá trên sơ mi trắng, dáng giơ tay thân thiện và chuông đồng cầm tay. Tông xanh học đường, đồng vàng và ánh hồi phục.
- Nội dung kỹ năng hiện tại trong DB: Ném phiến thẻ tiếp tế gây 90% ATK Sát thương Vật lý lên mục tiêu. Sau đó phiến thẻ hóa thành ánh sáng hồi 10 Năng lượng cho đồng minh còn sống có năng lượng thấp nhất.
- Đầu ra: `images/dcs-game/skills/tuong-long-cap-3-basic.png`.

**Prompt riêng:**

```text
Create a square mobile RPG basic-skill icon. The referenced smiling young man in a green jacket and white shirt flicks one blank supply card diagonally across the foreground. The card first cuts a dark target silhouette, then leaves a small warm-gold energy ribbon curling toward one tiny allied silhouette. Show a cropped green sleeve and recognizable face near the throwing hand. Use cream paper, green accents and brass-gold light, with a clean boomerang-like path. Keep the card blank or decorated only with abstract shapes; no readable homework, school logo, letters or numbers.
```

### 23. Tường Long Cấp 3 — Chuông Vào Tiết

- SkillId: `TUONG_LONG_CAP_3_CLASS_BELL`; loại: `ENERGY`.
- Ảnh tham chiếu: [tuong-long-cap-3-rare.png](../HrkUi/src/assets/images/dcs-game/heroes/tuong-long-cap-3-rare.png).
- Nhận diện bắt buộc: Giữ nam tóc ngắn, áo khoác xanh lá trên sơ mi trắng, dáng giơ tay thân thiện và chuông đồng cầm tay. Tông xanh học đường, đồng vàng và ánh hồi phục.
- Nội dung kỹ năng hiện tại trong DB: Rung hồi chuông đồng học đường tiếp thêm sĩ khí, hồi máu cho toàn bộ đồng minh bằng 16% Max HP của bản thân và tăng 10% SPD cho toàn đội trong 1 lượt.
- Đầu ra: `images/dcs-game/skills/tuong-long-cap-3-class-bell.png`.

**Prompt riêng:**

```text
Create a square mobile RPG ultimate icon centered on a large polished bronze school handbell ringing in the referenced green-jacket support hero's hand. Broad warm-gold resonance rings expand into a protective semicircle around small allied silhouettes, joined by soft green healing light and light upward motion trails that imply increased speed. Keep the recognizable short dark hair, friendly smile, green sleeve and white shirt visible behind the bell. Use the bell's handle, clapper and circular resonance as strong readable forms. Avoid a clock face, readable timetable, numbers or school text.
```

### 24. Siba Thiên Thần — Cánh Nhẹ Cổ Vũ

- SkillId: `SIBA_ANGEL_GENTLE_WING`; loại: `NORMAL`.
- Ảnh tham chiếu: [siba-thien-than-mythic.png](../HrkUi/src/assets/images/dcs-game/heroes/siba-thien-than-mythic.png).
- Nhận diện bắt buộc: Giữ chó Shiba/Doge vàng, đôi cánh lông vũ trắng rất lớn và vòng hào quang vàng. Giữ rõ mặt chó, mõm, tai và bốn chân; không nhân hóa thành người.
- Nội dung kỹ năng hiện tại trong DB: Dang đôi cánh thiên thần hồi phục 140% Magic Damage cho 1 đồng minh có % HP thấp nhất (ưu tiên người chưa có Cổ Vũ), đồng thời tăng 10 Năng lượng. Có 50% cơ hội áp dụng Cổ Vũ trong 2 lượt (Hàng sau: +20% Sát thương; Hàng trước: +20% Phòng thủ & Kháng phép). Siba nhận 1 tầng Ân Phúc (tối đa 5 tầng).
- Đầu ra: `images/dcs-game/skills/siba-angel-gentle-wing.png`.

**Prompt riêng:**

```text
Create a square mobile RPG basic-support icon using the referenced golden Shiba dog with huge white feathered angel wings and a gold halo. Crop close on the recognizable dog face and one gently curved wing as a single large feather releases a thin golden healing ribbon toward one small allied silhouette. Add a restrained cyan spark at the ally to suggest restored energy and a soft encouraging glow. Preserve the dog muzzle, pointed ears and fur color; keep the anatomy canine with no human hands. The composition should feel gentle and focused, clearly smaller in scale than the full-team celestial ultimate.
```

### 25. Siba Thiên Thần — Thiên Hộ Giáng Thế

- SkillId: `SIBA_CELESTIAL_PROTECTION`; loại: `ENERGY`.
- Ảnh tham chiếu: [siba-thien-than-mythic.png](../HrkUi/src/assets/images/dcs-game/heroes/siba-thien-than-mythic.png).
- Nhận diện bắt buộc: Giữ chó Shiba/Doge vàng, đôi cánh lông vũ trắng rất lớn và vòng hào quang vàng. Giữ rõ mặt chó, mõm, tai và bốn chân; không nhân hóa thành người.
- Nội dung kỹ năng hiện tại trong DB: Mở rộng đôi cánh tỏa hào quang thiên hộ lên toàn đội trong 2 lượt (+20% Tốc độ, +20% Kháng hiệu ứng) và hóa giải ngẫu nhiên tối đa 1 hiệu ứng bất lợi cho mỗi đồng minh. CƯỜNG HÓA (khi có 5 Ân Phúc): Hồi phục thêm 110% Magic Damage cho toàn đội, làm mới Cổ Vũ về 2 lượt và hồi 15 Năng lượng cho những ai đang có Cổ Vũ, sau đó tiêu thụ 5 Ân Phúc.
- Đầu ra: `images/dcs-game/skills/siba-celestial-protection.png`.

**Prompt riêng:**

```text
Create a square mobile RPG ultimate-support icon of the referenced golden Shiba angel opening both enormous white wings beneath a radiant gold halo. The wings form a broad dome over a small group of allied silhouettes, with bright gold-white rays sweeping away a few dark curse shards. Add a small constellation of five abstract blessing sparks around the halo to suggest an empowered form, without digits. Preserve the unmistakable Shiba face, ears, muzzle and canine proportions. Use one symmetrical wing-dome silhouette, warm celestial light and subtle cyan healing accents; no human body or readable religious text.
```

## Mapping 28 ảnh hiện có vào database

Script: [Migration_MapAvailableSkillIcons.sql](../Services/HRKGAME/GAME.Infrastructure/Data/Scripts/Migration_MapAvailableSkillIcons.sql). Áp dụng sau các script seed hero/skill và sau khi deploy frontend chứa những ảnh hiện có. Chỉ chọn đúng database GAME khi chạy; script không chứa `USE` hoặc thông tin đăng nhập.

Script chỉ sửa `HRK_SkillTemplates.ImagePath` và `UpdatedOn` của những row thay đổi. Không sửa mô tả, tham số, effect, phase, mapping tướng, tài nguyên hay dữ liệu người chơi. Chạy lại không đổi timestamp của row đã khớp. Không thêm skill nếu SkillId chưa tồn tại.

Chỉ 28 file đã kiểm tra tồn tại mới được map. 25 tên file ở phần prompt chưa được gán vào DB để tránh 404; sau khi tạo xong, kiểm tra ảnh rồi bổ sung các mapping tương ứng.

| SkillId | Key đã có file |
|---|---|
| `NORMAL_ATTACK` | `images/dcs-game/skills/normal-attack.png` |
| `HEAVENLY_JUDGMENT` | `images/dcs-game/skills/heavenly-judgment.png` |
| `VAX_A_MILLION_SANITZATION` | `images/dcs-game/skills/vax-a-million-sanitzation.png` |
| `CHUAN_MEN_BASIC` | `images/dcs-game/skills/chuan-men-basic.png` |
| `RICARDO_MILOS` | `images/dcs-game/skills/ricardo-milos.png` |
| `RANDOM_KNOWLEDGE_DROP` | `images/dcs-game/skills/random-knowledge-drop.png` |
| `DARK_KNOWLEDGE_SHIELD_CONVERSION` | `images/dcs-game/skills/dark-knowledge-shield-conversion.png` |
| `TACTICAL_AIR_STRIKE` | `images/dcs-game/skills/tactical-air-strike.png` |
| `DOI_NGOI_DAU_DOC` | `images/dcs-game/skills/doi-ngoi-dau-doc.png` |
| `FATAL_ALL_IN_DIRECTIVE` | `images/dcs-game/skills/fatal-all-in-directive.png` |
| `BASIC_RANDOM_HEAL` | `images/dcs-game/skills/basic-random-heal.png` |
| `WINTER_NIGHT_BLESSINGS` | `images/dcs-game/skills/winter-night-blessings.png` |
| `DEADLIFT_DIA_CHAN` | `images/dcs-game/skills/deadlift-dia-chan.png` |
| `HAI_BUG_SLASH` | `images/dcs-game/skills/hai-bug-slash.png` |
| `HAI_LAST_LAUGH` | `images/dcs-game/skills/hai-last-laugh.png` |
| `THANH_THAI_CRIMSON_BROOM_LIGHTNING` | `images/dcs-game/skills/thanh-thai-crimson-broom-lightning.png` |
| `KIET_BAC_SI_BASIC` | `images/dcs-game/skills/kiet-bac-si-basic.png` |
| `KIET_BAC_SI_EMERGENCY_PROTOCOL` | `images/dcs-game/skills/kiet-bac-si-emergency-protocol.png` |
| `TRUONG_KIET_CHU_MO_BASIC` | `images/dcs-game/skills/truong-kiet-chu-mo-basic.png` |
| `TIEN_DUNG_EMERGENCY_CONFERENCE` | `images/dcs-game/skills/tien-dung-emergency-conference.png` |
| `QUOC_NHAN_GIA_DIEN_BASIC` | `images/dcs-game/skills/quoc-nhan-gia-dien-basic.png` |
| `QUOC_NHAN_NIGHT_PHANTOMS` | `images/dcs-game/skills/quoc-nhan-night-phantoms.png` |
| `CAU_VANG_MAT_LANH_BASIC` | `images/dcs-game/skills/cau-vang-mat-lanh-basic.png` |
| `CAU_VANG_CALM_GUARD` | `images/dcs-game/skills/cau-vang-calm-guard.png` |
| `KIET_MAI_XEO_BASIC` | `images/dcs-game/skills/kiet-mai-xeo-basic.png` |
| `KIET_MAI_XEO_ENERGY` | `images/dcs-game/skills/kiet-mai-xeo-energy.png` |
| `LONG_LE_CAT_SCRATCH_BASIC` | `images/dcs-game/skills/long-le-cat/cat-scratch.png` |
| `LONG_LE_CAT_COMPANIONS` | `images/dcs-game/skills/long-le-cat/cat-companions.png` |

## Cache và xác minh sau khi chạy

Sau khi commit SQL, dùng chức năng đồng bộ template hiện có hoặc gọi `POST /api/game-config/templates/refresh` bằng tài khoản được phép, rồi tải lại màn hình Võ tướng. Không chỉ xóa Redis thủ công vì GAME có cả cache memory và cơ chế revision. Xem [game-template-cache.md](./game-template-cache.md).

Lưu ý: `NORMAL_ATTACK` được nhiều tướng dùng chung theo mô hình hiện tại; một ảnh cho SkillId này áp dụng cho các tướng dùng nó. Muốn icon đánh thường khác nhau theo tướng cần một thiết kế override riêng.

## Kết quả thực thi

- Đã áp dụng trên SQL Server local `DESKTOP-87IELOL`, database `HRK`, ngày 19/12/2026.
- 28 SkillId có ảnh tồn tại đã khớp mapping: **24 row được cập nhật**, 4 row đã đúng từ trước.
- Trong tổng 68 skill template, 44 row không thay đổi. Toàn bộ 60 liên kết tướng–kỹ năng giữ nguyên; các cột gameplay, mô tả và phase không bị thay đổi.
- Chạy lại migration trên HRK: **0 row thay đổi**, kể cả `UpdatedOn`.
- Trước khi chạy đã lưu bản sao metadata tại [skill-icon-map-before-apply-20261219-201101.json](../.tmp/skill-icon-map-before-apply-20261219-201101.json).
- Kiểm tra trên DB fixture biệt lập: **13 assertion qua**, gồm mapping, bảo toàn dữ liệu ngoài phạm vi, chạy lại, thiếu SkillId, rollback khi có lỗi và thiếu schema. Fixture đã được xóa sau kiểm tra. [Log kiểm tra](../.tmp/skill-icon-map-tests.log).
- `node HrkUi/scripts/check-assets.mjs`: qua, 137 tham chiếu ảnh và 82 alias. 25 prompt và toàn bộ ảnh tham chiếu đã được đối chiếu với asset hiện hành.
- Chưa xác minh giao diện qua API hoặc refresh cache template của instance đang chạy; phần thực thi đã xác nhận bằng SQL read-back. Làm mới template bằng luồng có xác thực đã nêu ở trên để instance đang chạy nhận dữ liệu mới.
