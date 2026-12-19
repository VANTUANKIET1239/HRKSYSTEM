# Kiểm kê VFX kỹ năng trong trận đấu — 31/10/2026

## Phạm vi và mức độ kiểm chứng

Đối chiếu 30 nhân vật/60 liên kết kỹ năng/53 SkillId trong DB local HRK bằng SELECT, cấu hình animation/timeline, luồng replay, renderer caster/target/scene, CSS và tham chiếu asset. Đây là hiệu ứng thi triển trong trận, tách khỏi [kiểm kê icon kỹ năng](./skill-icon-audit-and-prompt.md).

Đã chạy 5 probe chẩn đoán trong ChromeHeadless với Angular component thật và fake clock. Những nhận xét mỹ thuật là đánh giá từ source/asset và cấu trúc animation, chưa phải quan sát thủ công toàn bộ 30 nhân vật trong trận live ở mọi tốc độ. Chưa đối chiếu snapshot metadata đang nằm trong Redis; nếu cache cũ khác DB, cần kiểm tra payload trận thực tế.

Không sửa gameplay, UI production, SQL hay DB trong lần audit. Probe tạm được gỡ khỏi source UI sau khi chạy; bản lưu và log nằm ở .tmp để tra cứu.

## Kết luận

Không có cơ sở kết luận cả một nhóm nhân vật hoàn toàn chưa được lập trình VFX. Tất cả 30 nhân vật đều có nhánh local/basic hoặc scene tương ứng. Chất lượng chưa đều và có lỗi đồng bộ có thể làm hiệu ứng mất các đoạn nhận diện quan trọng.

- **Nhóm cơ bản/sơ sài nhất về mỹ thuật:** đánh thường của 6 Rare (ID 20–25) và 5 Epic (26–30). Nhiều nhánh chỉ có hai div, tận dụng các animation generic-slash/generic-flash hoặc ring/pulse. Ultimate của các nhân vật này có nhiều phase hơn, không phải trống.
- **Nhóm cần sửa thời gian trước khi vẽ thêm:** Siba, Long Lê, Tao là nhất, các hero Rare/Epic/Legendary mới.
- **Các bộ đã có nhận diện rõ:** Thanh Thái, Nghĩa Phục Prime, Chuẩn Men, Tao là nhất, Siba, Long Lê; các hero cũ cũng có nhiều cast/hit riêng.
- 37/53 SkillId chưa có bản ghi timeline DB; 18/30 nhân vật thiếu cả hai timeline. Chúng dùng policy frontend hoặc fallback.
- Registry có 25 scene component khác nhau; 21 scene dùng cùng mẫu restart khi actorActive/impactActive đổi. Đã tái hiện ở scene bác sĩ.
- 15 mapping scene nhận ít nhất một input không tồn tại trong Angular component metadata. Đây là sai contract; không có nghĩa mọi scene đều ngừng render.
- Không phát hiện file ảnh thiếu trong các tham chiếu VFX tĩnh được quét sau khi resolve asset alias. Năm scene Epic chủ đích dùng CSS artwork, nên kết quả thiếu icon không đồng nghĩa thiếu VFX.

## Các phát hiện cần ưu tiên

### P1 — thiếu timeline và cắt ngắn chuỗi có sẵn

[Registry thời lượng và fallback](../HrkUi/src/app/dcs-game/src/app/core/battle-animation/skill-animation-registry.ts) dùng DEFAULT_BASIC=700ms, DEFAULT_ULTIMATE=2200ms, trừ skill có policy riêng hoặc metadata. Ví dụ HAI_LAST_LAUGH có policy riêng 2900ms nên không áp 2200ms cho tất cả kỹ năng thiếu DB.

- Siba basic: source scene cần 1300ms, đạt impact ở 650ms, blessing ở 900ms; fallback kết thúc 700ms. Probe xác nhận timeline đã hết trong khi scene mới đang impact.
- Siba empowered: source scene cần 3000ms, bay lên ở 2350ms; fallback hết 2200ms, đang wings_burst. Có thể mất trọn đoạn bay lên/hồi cảnh.
- Long Lê basic: prep 180 + flight 320 + claw 250 + return 300 = khoảng 1050ms; fallback 700ms ngắn hơn chuỗi đặt mark/quay về.
- NORMAL_ATTACK cũ đang có DB duration 2400ms, trong khi nhiều basic mới dùng 700ms; nhịp thể hiện không nhất quán dù cùng loại đòn thường.

Nguồn: [Siba scene](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/siba-thien-than/siba-scene-vfx.component.ts:318), [Long Lê basic scene](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/legendary-heroes/long-le-cat/long-le-cat-basic-scene-vfx.component.ts), [Timeline service](../HrkUi/src/app/dcs-game/src/app/core/battle-animation/battle-visual-timeline.service.ts).

### P1 — khởi động lại animation khi cùng một cast chuyển sang impact

Trong nhiều scene, điều kiện 'seqChanged || changes['actorActive'] || changes['impactActive']' gọi lại startSequence và clear toàn bộ timers. Khi impactActive đổi false → true trong cùng castSequence, animation quay về phase đầu. Probe bác sĩ tái hiện **pulse → scan** dù castSequence vẫn là 1. Vì vậy có thể thấy charge lặp, hit đến muộn hoặc đoạn kết bị cắt.

[KietBacSiSceneVfxComponent.ngOnChanges](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/epic-heroes/kiet-bac-si-scene-vfx.component.ts:307) và [binding actor/impact trong battle scene](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-scene/battle-scene.component.html:27). Cần bắt đầu đúng một lần mỗi cast, cập nhật target/phase mà không restart cùng cast.

### P1 — các lớp hiệu ứng chung che nhận diện riêng

[SkillComponent template](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html:21) dùng danh sách loại trừ để quyết định thêm aura ultimate chung. Probe xác nhận Quà Tặng Đêm Đông cùng render 'app-skill-winter-blessings' và 'app-skill-ultimate'; kỹ năng nộ bác sĩ cũng có aura ultimate chung. Nhiều hero mới không nằm trong danh sách loại trừ.

Ngoài ra [basic resolver](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-effect-resolver.util.ts) chưa có identity/override cho Thanh Thái, trong khi SkillComponent vẫn render basic effect và nhánh chổi riêng. Cần tách renderer có chủ đích theo SkillId, tránh vô tình chồng lớp generic trắng/vàng lên palette riêng.

### P2 — input contract không thống nhất

[BattleSkillVfxHostComponent.componentInputs](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/battle-skill-vfx-host.component.ts:38) truyền cả skillId/isEmpowered/empowered cho một tập scene. Một số scene chỉ nhận isEmpowered, một số chỉ empowered; một số không có skillId. Kiểm tra bằng reflectComponentType xác nhận 15 mapping có input thừa. Cần chuẩn hóa contract hoặc chỉ truyền đúng input từng component; tránh dựa vào dictionary string không được kiểm tra.

### P2 — nhịp và màu nhận diện còn dựa vào dữ liệu mock

[BattleEngineService.beginSkill](../HrkUi/src/app/dcs-game/src/app/core/services/battle-engine.service.ts:366) lấy màu từ SKILL_LIST mock, fallback vàng #fbbf24. Có 36/53 SkillId hiện tại không nằm trong bảng đó, nên màu chung như vòng lựa chọn không thể hiện palette riêng dù scene tự có màu. Không phải tất cả ánh sáng VFX đều vàng: đây là phần màu chung của engine.

Nhiều CSS basic Rare/Epic dùng duration literal .35s/.4s; nhiều scene tự setTimeout, không dùng timer pause/resume của TimelineService. Cần kiểm tra đổi tốc độ/pause giữa cast, không chỉ x1/x2/x4 lúc bắt đầu. Đây là rủi ro từ source, chưa chạy đủ mọi tổ hợp pause/speed.

## Đánh giá từng nhân vật

P1 là sửa lỗi luồng/thời gian; P2 là nâng chất lượng mỹ thuật. Mức P1 không có nghĩa thiết kế của nhân vật đó sơ sài.

| ID | Nhân vật | Đánh thường/hồi phục cơ bản hiện có | Nộ hiện có | Nhận xét và phần cần chỉnh | Ưu tiên | Timeline DB |
|---|---|---|---|---|---|---|
| 1 | K Cởi Trần | Xung/năng lượng cyan và va chạm công nghệ riêng. | Vòng phán quyết, cột sét, vết nứt và hiệu ứng diện rộng. | Có nhận diện rõ; không thuộc nhóm chưa có VFX. Chuẩn hóa nhịp, tránh flash/sét che sprite quá lâu. | P2 | 2/2 |
| 2 | Nam Deadline | Hiệu ứng đánh công nghệ/y tế riêng. | Ống tiêm, bọt thuốc, luồng laser khử khuẩn quanh caster. | Có đạo cụ khác biệt; nên neo đường laser vào mục tiêu/cả làn thay vì chỉ cảm giác beam từ ô caster. | P2 | 2/2 |
| 3 | Chuẩn Men | Cú đấm đỏ riêng cho Chuẩn Men. | GIF Ricardo, cú đấm crimson và biến thể cường hóa riêng. | Nhiều chi tiết; chất liệu GIF/JPG và hiệu ứng CSS chưa đồng nhất. Đòn thường thiếu timeline DB. | P1 nhịp; P2 mỹ thuật | 1/2 |
| 4 | Coder Bảnh | Hiệu ứng riêng ở tay/caster và mục tiêu. | Sách thật rơi, portal, trang giấy và mảnh vỡ. | Có nhận diện sách rất rõ. Cải thiện khối lượng sách, tiếp xúc và tiết chế chữ kỹ thuật nếu làm art pass. | P2 | 2/2 |
| 5 | Tester Đẹp | Chủ đề bóng tối/sách riêng. | Sách hắc ám, void energy và khiên; có scene riêng. | Có nhận diện, cần làm rõ khoảnh khắc hấp thụ sát thương chuyển thành giáp, thay vì chỉ màn tím/ring. | P2 | 2/2 |
| 6 | Tướng Long Quân Đội | Đòn đánh quân đội riêng. | Radar, tên lửa và nổ dạng mây nấm tại mục tiêu. | Nổi bật sẵn; nên dùng một nhịp oanh tạc chung cho cả hàng, tránh nhiều vụ nổ lớn che đội hình. | P2 | 2/2 |
| 7 | PM Hối Hả | Động tác/hiệu ứng barber riêng. | Kéo cắt, tâm ngắm, vòng xoáy xanh-tím và biểu tượng dụng cụ. | Có chủ đề nhưng phụ thuộc emoji/chữ; nên trực quan hóa hai mục tiêu đổi chỗ bằng đường liên kết rõ hơn. | P2 | 2/2 |
| 8 | QA Kỹ Tính | Hiệu ứng cờ bạc/công nghệ riêng. | Điện thoại ALL IN, bài, xúc xắc, nến chứng khoán và cột sáng. | Có nhiều VFX, không phải thiếu. Cần giảm độ rối và thay emoji/chữ bằng đạo cụ art thống nhất. | P2 | 2/2 |
| 9 | Kiet Noel | Hồi phục/quà ở caster và mục tiêu. | Túi quà, hộp quà thường/đặc biệt và healing burst. | Có nét riêng; probe xác nhận chồng thêm aura ultimate chung không liên quan. Nên tách cảm giác hồi máu/bảo kê rõ hơn. | P1 lớp chung; P2 mỹ thuật | 2/2 |
| 10 | Hoàng Nguyên | Đòn đánh lực sĩ riêng. | Aura cơ bắp, tạ dạng emoji, light blades, rung đất và vết nứt. | Có nhiều hiệu ứng nhưng chưa tập trung vào deadlift: emoji tạ và chém kiếm làm giảm nhận diện động tác. | P2 cao | 2/2 |
| 11 | Tao là nhất | Dao chém/khóa mục tiêu riêng. | Lao tới, nhiều nhịp chém, chảy máu/đủ tầng phát nổ riêng. | Chuỗi có chiều sâu; thiếu cả hai timeline DB và host truyền input thừa. Giữ thiết kế, sửa luồng trước. | P1 | 0/2 |
| 12 | Thanh Thái Aura | Chổi đỏ và sweep có nhánh riêng. | Sét đỏ lan mục tiêu, nổ tầng Mất Tự Tin, thanh tài nguyên Aura. | Một trong các bộ riêng rõ nhất. Basic còn có thể chồng generic flash vì resolver chưa có identity Thanh Thái; scene có mẫu restart và input thừa. | P1 | 2/2 |
| 13 | Nghĩa Phục Prime | Khiên tháp charge/bash riêng. | Lắp thành trì, lao tới, chấn động, quay về và dome bảo vệ. | Nhiều lớp và đúng chủ đề. Có timeline DB nhưng scene có mẫu restart, input thừa và timers riêng. | P1 | 2/2 |
| 20 | Trọng Chưa Nổ | Hai lớp vệt chém cyan-cam và chớp trúng đòn. | Ném timed charge, nhấp nháy rồi nổ cyan-cam. | Basic sơ sài và chưa gợi thao tác rút chốt. Ultimate có đạo cụ riêng; thiếu timeline và có mẫu restart. | P1 luồng; P2 cao basic | 0/2 |
| 21 | Quang Vinh THCS | Hai lớp cung khiên và chớp va chạm. | Khiên trường học, sóng slam và barrier. | Basic còn đơn giản. Ultimate có asset nhận diện; cần phân biệt khiên trường với các tanker khác. | P1 luồng; P2 basic | 0/2 |
| 22 | Nguyên Xàm Lớn | Burst đỏ/navy và chớp sáng. | Dậm chân, dấu ấn đại ca và buff. | Đánh thường chủ yếu đổi màu vệt sáng; cần thêm tư thế/đòn đánh và dấu ấn quyền uy có hình dạng riêng. | P1 luồng; P2 cao basic | 0/2 |
| 23 | Tiến Dũng Xuân | Nét mực và cánh hoa. | Vẽ mực, lan thư pháp/hoa, đóng ấn. | Đã có chủ đề; basic vẫn gọn ít lớp. Nên nối nét bút tới mục tiêu, phân biệt vẽ/hoa nở/đóng ấn. | P1 luồng; P2 basic | 0/2 |
| 24 | Văn Trọng Điện Vàng | Tia điện và chớp điện nhỏ. | Cầu điện, SVG zigzag nối các mục tiêu, hit/stun. | Ultimate có chain thật trong code; basic dễ lẫn nhóm điện khác. Thiếu timeline, có mẫu restart. | P1 luồng; P2 basic | 0/2 |
| 25 | Tường Long Cấp 3 | Sóng chuông nhỏ và vòng sáng. | Chuông đồng, ba sóng âm và healing/tăng tốc. | Có đạo cụ riêng cho nộ nhưng basic ít khác biệt. Cần gắn rõ hành động giao bài/chuông vào diễn biến. | P1 luồng; P2 basic | 0/2 |
| 26 | Kiệt Bác Sĩ | Hai lớp cầu quét cyan và vòng hồi phục. | Cầu CSS, quét đội, dây xung ECG và vòng heal/badge. | Ưu tiên mỹ thuật cao: dùng artwork CSS chủ đích, không phải bitmap VFX bị mất. Đã tái hiện restart ở chính scene này. | P1 luồng; P2 cao mỹ thuật | 0/2 |
| 27 | Trường Kiệt Chu Mỏ | Hai lớp cung sóng âm magenta và ring. | Seal hình hôn bằng CSS, charge, travel và impact. | Có màu riêng nhưng hình học còn trừu tượng, khó nhận ra nụ hôn/đoạt hồn khi xem nhanh. | P1 luồng; P2 cao mỹ thuật | 0/2 |
| 28 | Tiến Dũng Tổng Đài | Gói dữ liệu và tile pulse cyan. | Panel hội nghị CSS, reticle và nhiều tia dữ liệu. | Dễ lẫn bác sĩ/điện do cùng cyan và ring/beam. Cần silhouette panel liên lạc rõ, đường truyền/ping đặc trưng. | P1 luồng; P2 cao mỹ thuật | 0/2 |
| 29 | Quốc Nhân Giả Diện | Khói và một vệt chém điện trắng. | Mặt nạ CSS, bóng silhouette, split/dash/strike. | Đã có cơ chế phân ảnh nhưng thiếu bóng nhân vật thực sự; silhouette hình học làm giảm nhận diện. | P1 luồng; P2 cao mỹ thuật | 0/2 |
| 30 | Cậu Vàng Mặt Lạnh | Sóng chuông ngọc và dấu chân sáng. | Chuông CSS, dấu chân và barrier toàn đội. | Có ý tưởng riêng nhưng phần art chủ yếu các khối/ring; nên dùng chuông thật, móng chân và dome nhận diện chó hộ vệ. | P1 luồng; P2 cao mỹ thuật | 0/2 |
| 31 | Siba Thiên Thần | Lông vũ/halo ở local; scene riêng cho basic. | Tia thiên giới, rune, cánh, giải hiệu ứng và biến thể đủ Ân Phúc. | Một trong các bộ phong phú nhất nhưng dễ bị hiểu là thiếu: basic scene 1300ms, fallback chỉ 700ms; empowered 3000ms, fallback 2200ms. | P1 rất cao | 0/2 |
| 32 | Kiệt Mái Xéo | Glint, afterimage, hai vệt kiếm giao nhau và mảnh teal. | Gom gió, blur dash, ba nhịp chém và nhát kết liễu. | Có nét riêng rõ hơn nhóm 2-div CSS. Sửa timeline/restart, làm rõ số nhịp và Phong Ấn trước khi thêm art. | P1 | 0/2 |
| 33 | Trường Kiệt Tốt Nghiệp Cấp 3 | Shield bash vàng, mảnh huy hiệu và vòm che. | Lễ tốt nghiệp, dấu tín chỉ, chấn động hàng trước và khiên đội. | Có nhận diện nhưng dễ lẫn tanker vàng nếu mất đạo cụ bằng/mũ. Giữ crest tốt nghiệp làm trọng tâm. | P1 luồng; P2 nhận diện | 0/2 |
| 34 | Quốc Nhân Tốt Nghiệp Cấp 3 | Giấy/sách, mực đỏ và dấu ngoặc luận điểm. | Sách/phản biện, ấn luận điểm, bùng nổ theo stack. | Có chủ đề học thuật; cần nối các tầng luận điểm với cú bùng nổ, phân biệt với sách rơi Coder Bảnh. | P1 luồng; P2 nhận diện | 0/2 |
| 35 | Long Lê Con Mèo | Mèo phóng từ caster, cào, đặt mark rồi quay về. | Mèo đồng hành từng đồng minh, vòng buff và nhánh mark. | Có bộ asset mèo và scene riêng tốt. Basic code kéo dài khoảng 1050ms nhưng đang dùng fallback 700ms; cần giữ đủ đoạn quay về/mark. | P1 rất cao | 0/2 |
| 36 | Quốc Nhân Chạy Ngay Đi | Lance lửa nến, khói và secondary pulse. | Nến đỏ, ấn nguyền và bùng lửa. | Có nhận diện rõ; nên thể hiện xuyên làn và phát nổ khi tiêu thụ dấu theo event, không chỉ màn đỏ chung. | P1 luồng; P2 nhận diện | 0/2 |

## Kỹ năng và nguồn kiểm tra theo nhân vật

### 1. K Cởi Trần

- **Đánh Thường** — `NORMAL_ATTACK`: DB `normal-attack`, 2400ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Phán Quyết Sấm Sét Cởi Trần** — `HEAVENLY_JUDGMENT`: DB `heavenly-judgment`, 2400ms. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/heavenly-judgment-scene-vfx.component.ts).

Đề xuất: Có nhận diện rõ; không thuộc nhóm chưa có VFX. Chuẩn hóa nhịp, tránh flash/sét che sprite quá lâu.

### 2. Nam Deadline

- **Đánh Thường** — `NORMAL_ATTACK`: DB `normal-attack`, 2400ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Pháo Quang Phổ Tiệt Trùng** — `VAX_A_MILLION_SANITZATION`: DB `vax-a-million-sanitzation`, 2400ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).

Đề xuất: Có đạo cụ khác biệt; nên neo đường laser vào mục tiêu/cả làn thay vì chỉ cảm giác beam từ ô caster.

### 3. Chuẩn Men

- **Cú Đấm Nam Thần** — `CHUAN_MEN_BASIC`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Ricardo Milos!** — `RICARDO_MILOS`: DB `ricardo-milos`, 2400ms. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/ricardo-scene-vfx.component.ts).

Đề xuất: Nhiều chi tiết; chất liệu GIF/JPG và hiệu ứng CSS chưa đồng nhất. Đòn thường thiếu timeline DB.

### 4. Coder Bảnh

- **Đánh Thường** — `NORMAL_ATTACK`: DB `normal-attack`, 2400ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Kiến Thức Sang Chấn** — `RANDOM_KNOWLEDGE_DROP`: DB `random-knowledge-drop`, 3100ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).

Đề xuất: Có nhận diện sách rất rõ. Cải thiện khối lượng sách, tiếp xúc và tiết chế chữ kỹ thuật nếu làm art pass.

### 5. Tester Đẹp

- **Đánh Thường** — `NORMAL_ATTACK`: DB `normal-attack`, 2400ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Giáp Hư Không** — `DARK_KNOWLEDGE_SHIELD_CONVERSION`: DB `dark-knowledge-shield-conversion`, 2400ms. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/dark-knowledge-scene-vfx.component.ts).

Đề xuất: Có nhận diện, cần làm rõ khoảnh khắc hấp thụ sát thương chuyển thành giáp, thay vì chỉ màn tím/ring.

### 6. Tướng Long Quân Đội

- **Đánh Thường** — `NORMAL_ATTACK`: DB `normal-attack`, 2400ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Oanh Tạc Hàng Sau** — `TACTICAL_AIR_STRIKE`: DB `tactical-air-strike`, 3100ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).

Đề xuất: Nổi bật sẵn; nên dùng một nhịp oanh tạc chung cho cả hàng, tránh nhiều vụ nổ lớn che đội hình.

### 7. PM Hối Hả

- **Đánh Thường** — `NORMAL_ATTACK`: DB `normal-attack`, 2400ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Đổi Ngôi Đầu Độc** — `DOI_NGOI_DAU_DOC`: DB `doi-ngoi-dau-doc`, 3000ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).

Đề xuất: Có chủ đề nhưng phụ thuộc emoji/chữ; nên trực quan hóa hai mục tiêu đổi chỗ bằng đường liên kết rõ hơn.

### 8. QA Kỹ Tính

- **Đánh Thường** — `NORMAL_ATTACK`: DB `normal-attack`, 2400ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Lệnh All-In Hủy Diệt** — `FATAL_ALL_IN_DIRECTIVE`: DB `fatal-all-in-directive`, 4900ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).

Đề xuất: Có nhiều VFX, không phải thiếu. Cần giảm độ rối và thay emoji/chữ bằng đạo cụ art thống nhất.

### 9. Kiet Noel

- **Hồi Máu Cơ Bản** — `BASIC_RANDOM_HEAL`: DB `basic-random-heal`, 2400ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Quà Tặng Đêm Đông** — `WINTER_NIGHT_BLESSINGS`: DB `winter-night-blessings`, 4800ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).

Đề xuất: Có nét riêng; probe xác nhận chồng thêm aura ultimate chung không liên quan. Nên tách cảm giác hồi máu/bảo kê rõ hơn.

### 10. Hoàng Nguyên

- **Đánh Thường** — `NORMAL_ATTACK`: DB `normal-attack`, 2400ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Deadlift Địa Chấn** — `DEADLIFT_DIA_CHAN`: DB `deadlift-dia-chan`, 4500ms. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/deadlift-scene-vfx.component.ts).

Đề xuất: Có nhiều hiệu ứng nhưng chưa tập trung vào deadlift: emoji tạ và chém kiếm làm giảm nhận diện động tác.

### 11. Tao là nhất

- **Dao Rạch Bug** — `HAI_BUG_SLASH`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Cười Đi, Sắp Hết Lượt Rồi** — `HAI_LAST_LAUGH`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/hai-last-laugh/hai-last-laugh-scene-vfx.component.ts).

Đề xuất: Chuỗi có chiều sâu; thiếu cả hai timeline DB và host truyền input thừa. Giữ thiết kế, sửa luồng trước.

### 12. Thanh Thái Aura

- **Quét Cho Có** — `THANH_THAI_DISRESPECTFUL_SWEEP`: DB `thanh-thai-sweep`, 2000ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Lôi Chổi Xích Hồng** — `THANH_THAI_CRIMSON_BROOM_LIGHTNING`: DB `thanh-thai-lightning`, 3200ms. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/thanh-thai-scene-vfx.component.ts).

Đề xuất: Một trong các bộ riêng rõ nhất. Basic còn có thể chồng generic flash vì resolver chưa có identity Thanh Thái; scene có mẫu restart và input thừa.

### 13. Nghĩa Phục Prime

- **Khiên Này Có Bảo Hành** — `PRIME_SHIELD_WARRANTY`: DB `prime-shield-warranty`, 2000ms. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Thành Trì Prime: Không Ai Được Phép Ngã** — `PRIME_FORTRESS_CHARGE`: DB `prime-fortress-charge`, 3200ms. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/nghia-phuc-prime/nghia-phuc-prime-scene-vfx.component.ts).

Đề xuất: Nhiều lớp và đúng chủ đề. Có timeline DB nhưng scene có mẫu restart, input thừa và timers riêng.

### 20. Trọng Chưa Nổ

- **Rút Chốt Thử Thôi** — `TRONG_CHUA_NO_BASIC`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Ba Giây Chưa Nổ** — `TRONG_CHUA_NO_THREE_SECONDS`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/rare-heroes/trong-chua-no-scene-vfx.component.ts).

Đề xuất: Basic sơ sài và chưa gợi thao tác rút chốt. Ultimate có đạo cụ riêng; thiếu timeline và có mẫu restart.

### 21. Quang Vinh THCS

- **Trực Nhật Kiên Cường** — `QUANG_VINH_THCS_BASIC`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Hàng Rào Danh Dự** — `QUANG_VINH_THCS_HONOR_BARRIER`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/rare-heroes/quang-vinh-scene-vfx.component.ts).

Đề xuất: Basic còn đơn giản. Ultimate có asset nhận diện; cần phân biệt khiên trường với các tanker khác.

### 22. Nguyên Xàm Lớn

- **Nói Một Là Một** — `NGUYEN_XAM_LON_BASIC`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Đại Ca Xuống Sân** — `NGUYEN_XAM_LON_BOSS_ENTERS`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/rare-heroes/nguyen-xam-lon-scene-vfx.component.ts).

Đề xuất: Đánh thường chủ yếu đổi màu vệt sáng; cần thêm tư thế/đòn đánh và dấu ấn quyền uy có hình dạng riêng.

### 23. Tiến Dũng Xuân

- **Khai Bút Đầu Xuân** — `TIEN_DUNG_XUAN_BASIC`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Vạn Tự Khai Hoa** — `TIEN_DUNG_XUAN_TEN_THOUSAND_GLYPHS`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/rare-heroes/tien-dung-xuan-scene-vfx.component.ts).

Đề xuất: Đã có chủ đề; basic vẫn gọn ít lớp. Nên nối nét bút tới mục tiêu, phân biệt vẽ/hoa nở/đóng ấn.

### 24. Văn Trọng Điện Vàng

- **Tĩnh Điện Má Hồng** — `VAN_TRONG_DIEN_VANG_BASIC`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Điện Vàng Liên Hoàn** — `VAN_TRONG_DIEN_VANG_CHAIN_LIGHTNING`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/rare-heroes/van-trong-scene-vfx.component.ts).

Đề xuất: Ultimate có chain thật trong code; basic dễ lẫn nhóm điện khác. Thiếu timeline, có mẫu restart.

### 25. Tường Long Cấp 3

- **Giao Bài Tận Nơi** — `TUONG_LONG_CAP_3_BASIC`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Chuông Vào Tiết** — `TUONG_LONG_CAP_3_CLASS_BELL`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/rare-heroes/tuong-long-scene-vfx.component.ts).

Đề xuất: Có đạo cụ riêng cho nộ nhưng basic ít khác biệt. Cần gắn rõ hành động giao bài/chuông vào diễn biến.

### 26. Kiệt Bác Sĩ

- **Chẩn Mạch Từ Xa** — `KIET_BAC_SI_BASIC`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Phác Đồ Cấp Cứu** — `KIET_BAC_SI_EMERGENCY_PROTOCOL`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/epic-heroes/kiet-bac-si-scene-vfx.component.ts).

Đề xuất: Ưu tiên mỹ thuật cao: dùng artwork CSS chủ đích, không phải bitmap VFX bị mất. Đã tái hiện restart ở chính scene này.

### 27. Trường Kiệt Chu Mỏ

- **Hôn Gió Cảnh Cáo** — `TRUONG_KIET_CHU_MO_BASIC`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Nụ Hôn Đoạt Hồn** — `TRUONG_KIET_SOUL_KISS`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/epic-heroes/truong-kiet-scene-vfx.component.ts).

Đề xuất: Có màu riêng nhưng hình học còn trừu tượng, khó nhận ra nụ hôn/đoạt hồn khi xem nhanh.

### 28. Tiến Dũng Tổng Đài

- **Ping Cuộc Gọi** — `TIEN_DUNG_TONG_DAI_BASIC`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Hội Nghị Khẩn Cấp** — `TIEN_DUNG_EMERGENCY_CONFERENCE`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/epic-heroes/tien-dung-tong-dai-scene-vfx.component.ts).

Đề xuất: Dễ lẫn bác sĩ/điện do cùng cyan và ring/beam. Cần silhouette panel liên lạc rõ, đường truyền/ping đặc trưng.

### 29. Quốc Nhân Giả Diện

- **Vết Cắt Ngụy Trang** — `QUOC_NHAN_GIA_DIEN_BASIC`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Dạ Hành Phân Ảnh** — `QUOC_NHAN_NIGHT_PHANTOMS`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/epic-heroes/quoc-nhan-scene-vfx.component.ts).

Đề xuất: Đã có cơ chế phân ảnh nhưng thiếu bóng nhân vật thực sự; silhouette hình học làm giảm nhận diện.

### 30. Cậu Vàng Mặt Lạnh

- **Ngồi Im Phán Xét** — `CAU_VANG_MAT_LANH_BASIC`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Bình Thản Che Chở** — `CAU_VANG_CALM_GUARD`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/epic-heroes/cau-vang-scene-vfx.component.ts).

Đề xuất: Có ý tưởng riêng nhưng phần art chủ yếu các khối/ring; nên dùng chuông thật, móng chân và dome nhận diện chó hộ vệ.

### 31. Siba Thiên Thần

- **Cánh Nhẹ Cổ Vũ** — `SIBA_ANGEL_GENTLE_WING`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/siba-thien-than/siba-scene-vfx.component.ts).
- **Thiên Hộ Giáng Thế** — `SIBA_CELESTIAL_PROTECTION`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/siba-thien-than/siba-scene-vfx.component.ts).

Đề xuất: Một trong các bộ phong phú nhất nhưng dễ bị hiểu là thiếu: basic scene 1300ms, fallback chỉ 700ms; empowered 3000ms, fallback 2200ms.

### 32. Kiệt Mái Xéo

- **Đường Kiếm Mái Xéo** — `KIET_MAI_XEO_BASIC`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Tam Phong Đoạn Ảnh** — `KIET_MAI_XEO_ENERGY`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/legendary-heroes/kiet-mai-xeo/kiet-mai-xeo-scene-vfx.component.ts).

Đề xuất: Có nét riêng rõ hơn nhóm 2-div CSS. Sửa timeline/restart, làm rõ số nhịp và Phong Ấn trước khi thêm art.

### 33. Trường Kiệt Tốt Nghiệp Cấp 3

- **Bảo Vệ Lễ Tốt Nghiệp** — `TRUONG_KIET_GRADUATION_BASIC`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Thủ Khoa Đứng Tuyến Đầu** — `TRUONG_KIET_GRADUATION_ENERGY`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/legendary-heroes/truong-kiet-graduation/truong-kiet-graduation-scene-vfx.component.ts).

Đề xuất: Có nhận diện nhưng dễ lẫn tanker vàng nếu mất đạo cụ bằng/mũ. Giữ crest tốt nghiệp làm trọng tâm.

### 34. Quốc Nhân Tốt Nghiệp Cấp 3

- **Nhận Xét Bên Lề** — `QUOC_NHAN_GRADUATION_BASIC`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Hội Đồng Phản Biện** — `QUOC_NHAN_GRADUATION_ENERGY`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/legendary-heroes/quoc-nhan-graduation/quoc-nhan-graduation-scene-vfx.component.ts).

Đề xuất: Có chủ đề học thuật; cần nối các tầng luận điểm với cú bùng nổ, phân biệt với sách rơi Coder Bảnh.

### 35. Long Lê Con Mèo

- **Mèo Cào Đánh Dấu** — `LONG_LE_CAT_SCRATCH_BASIC`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/legendary-heroes/long-le-cat/long-le-cat-basic-scene-vfx.component.ts).
- **Tam Miêu Hộ Trận** — `LONG_LE_CAT_COMPANIONS`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/legendary-heroes/long-le-cat/long-le-cat-scene-vfx.component.ts).

Đề xuất: Có bộ asset mèo và scene riêng tốt. Basic code kéo dài khoảng 1050ms nhưng đang dùng fallback 700ms; cần giữ đủ đoạn quay về/mark.

### 36. Quốc Nhân Chạy Ngay Đi

- **Lửa Nến Xuyên Hàng** — `QUOC_NHAN_RUN_NOW_BASIC`: chưa có timeline DB. [Kiểm tra local cast/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html); [local hit/basic](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- **Chạy Ngay Đi** — `QUOC_NHAN_RUN_NOW_ENERGY`: chưa có timeline DB. [Scene riêng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/legendary-heroes/quoc-nhan-run-now/quoc-nhan-run-now-scene-vfx.component.ts).

Đề xuất: Có nhận diện rõ; nên thể hiện xuyên làn và phát nổ khi tiêu thụ dấu theo event, không chỉ màn đỏ chung.

## Thứ tự xử lý đề xuất

1. Sửa start/restart theo castSequence và cách truyền input; bổ sung/chuẩn hóa metadata timeline. Chạy lại Siba, Long Lê và bác sĩ trước để thấy phần VFX vốn đã tồn tại.
2. Tách lớp ultimate/basic chung khỏi các bộ đã có renderer riêng, đưa palette vào config presentation thay vì mock.
3. Nâng mỹ thuật cho 5 Epic mới: cầu quét y tế, sóng hôn cộng hưởng, hội nghị dữ liệu, bóng giả diện, chuông ngọc/dấu chân. Tăng silhouette/đạo cụ, không chỉ thêm glow hoặc đổi màu.
4. Nâng basic của 6 Rare thành hành động đúng nhân vật: rút chốt, khiên trực nhật, dấu đại ca, bút thư pháp, điện vàng, giao bài/chuông.
5. Đồng bộ các hero cũ: giảm emoji/GIF/chữ lớn khi không phải chủ đích, tập trung động tác deadlift và cú hoán đổi, tránh vụ nổ phủ cả đội hình.
6. Duyệt runtime đủ 30 hero: thường/nộ/cường hóa, đội trái/phải, 1/nhiều mục tiêu, x1/x2/x4, pause/resume, khiên/né/chí mạng/hạ gục.

## Bằng chứng chẩn đoán

Năm probe đều qua (nghĩa là đã tái hiện đúng các trạng thái bất thường được mô tả, không phải hệ thống đã hết lỗi):

1. Angular metadata xác nhận input thừa.
2. Bác sĩ restart cùng cast khi impactActive đổi.
3. Siba basic fallback kết thúc trước blessing/recovery.
4. Siba empowered fallback kết thúc trước wing ascension.
5. Generic ultimate được gắn thêm cho Quà Tặng Đêm Đông và nộ bác sĩ.

Bản probe đã lưu: [.tmp/skill-vfx-audit-probe.spec.ts](../.tmp/skill-vfx-audit-probe.spec.ts). Log: [.tmp/skill-vfx-audit-probes.log](../.tmp/skill-vfx-audit-probes.log). Hai artifact chẩn đoán này là file local bị gitignore; tài liệu hiện tại lưu lại kết quả để tham khảo về sau.
