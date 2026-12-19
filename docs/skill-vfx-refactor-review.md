# Review VFX sau refactor — 31/10/2026

> Cập nhật sau review: đã sửa các nhóm lỗi 1–10 và bổ sung lớp prop/chuyển động cho 9 scene còn thiếu. Xem [implementation, ảnh hưởng của phase DB và kiểm chứng](./skill-vfx-timeline.md). Các phát hiện và số test bên dưới ghi lại trạng thái **trước khi sửa**, không phải trạng thái hiện tại.

Đối chiếu working tree hiện tại với [yêu cầu refactor](./skill-icon-audit-and-prompt.md#prompt-refactor-vfx), [audit trước đó](./skill-vfx-audit.md) và archive trước refactor. Đây là báo cáo kiểm tra; chưa sửa implementation và chưa chạy migration/rollback trên DB thật.

## Kết quả kiểm chứng

- Angular development build: thành công.
- Toàn bộ nhóm test `skill-vfx/**/*.spec.ts` và timeline: **139 test hiện có pass**.
- Bổ sung probe tạm để tái hiện lỗi: **6 tình huống tái hiện được**. Các probe cố ý assert trạng thái lỗi quan sát được, không phải acceptance test khẳng định implementation đúng. Mã probe được giữ ở [bản chẩn đoán](../.tmp/vfx-review-diagnostic.spec.ts); đã gỡ bản tạm khỏi source ứng dụng.
- Lượt chạy toàn bộ đầu tiên: 139 test hiện có + 5 probe = 144 pass. Lượt chẩn đoán bổ sung chạy riêng 6 probe.
- Log: [toàn bộ test](../.tmp/vfx-review-full-tests.log), [probe](../.tmp/vfx-review-diagnostics.log), [build](../.tmp/vfx-review-build.log).
- Archive: 159 file, tất cả checksum hiện tại khớp manifest.
- SQL Server local: chỉ SELECT. Tại thời điểm kiểm tra, Thanh Thái vẫn có budget basic 2000ms / nộ 3200ms; chưa có config cho Siba basic/nộ, Long Lê basic, Kiệt Bác Sĩ nộ, Chuẩn Men basic và Hải basic trong tập truy vấn. Chưa coi migration mới là đã triển khai.
- Chưa có kiểm tra hình ảnh trực tiếp trong trận đang chạy, screenshot/video trước–sau hoặc kiểm chứng rollback trong bản sao đầy đủ của ứng dụng. Unit test/build không chứng minh mỹ thuật đã đạt yêu cầu.

## Các vấn đề cần sửa

### 1. P1 — Rollback SQL xóa cả cấu hình đã tồn tại trước migration

[Migration](../Services/HRKGAME/GAME.Infrastructure/Data/Scripts/Migration_SkillAnimationTimeline_AddMissing.sql:131) dùng `WHEN MATCHED THEN UPDATE`. Nhưng [rollback](../Services/HRKGAME/GAME.Infrastructure/Data/Scripts/Migration_SkillAnimationTimeline_AddMissing_Rollback.sql:62) xóa mọi phase và config thuộc danh sách 39 SkillId, không phân biệt insert mới hay update dữ liệu cũ.

Ví dụ hai cấu hình Thanh Thái hiện đã tồn tại. Chạy migration rồi rollback sẽ xóa chúng, thay vì trả về budget/key/phase ban đầu. Bản snapshot DB của audit trước cũng có hai cấu hình Prime trong danh sách bị tác động. Rollback không có snapshot giá trị trước thay đổi và không bảo vệ nội dung admin sửa sau migration.

**Cần:** lưu trạng thái trước và sau của từng row trong phạm vi thay đổi; rollback khôi phục row cũ, chỉ xóa row do migration tạo, kiểm tra xung đột trước khi hoàn tác. Không chạy rollback hiện tại để thử trên DB đang dùng.

### 2. P1 — Migration rút budget nhưng giữ nguyên các phase đặc thù vượt budget

[Danh sách timeline](../Services/HRKGAME/GAME.Infrastructure/Data/Scripts/Migration_SkillAnimationTimeline_AddMissing.sql:77) thay Thanh Thái basic từ 2000 xuống 900ms, nộ từ 3200 xuống 2600ms. [MERGE phase](../Services/HRKGAME/GAME.Infrastructure/Data/Scripts/Migration_SkillAnimationTimeline_AddMissing.sql:145) chỉ thêm/cập nhật CAST, IMPACT, STATUS, RECOVERY; không đồng bộ các phase riêng đã tồn tại.

Trong snapshot DB trước refactor, nộ Thanh Thái có AURA_CONSUME tại 2700ms và BROOM_RETURN tại 2900–3200ms. Sau migration, chúng vẫn tồn tại nhưng TotalDurationMs chỉ còn 2600ms. Các mã generic còn được thêm bên cạnh AURA_CHECK/PREPARE/BROOM_THROW/... nên tập phase không còn nhất quán với tổng thời lượng.

**Cần:** giữ nguyên các timeline đã tinh chỉnh nếu chỉ bổ sung config thiếu; nếu chủ đích đổi timing, thiết kế lại toàn bộ phase/event/scene cùng nhau, xác thực mọi phase kết thúc trong budget và có snapshot rollback.

### 3. P1 — Siba cường hóa vẫn bị cắt khi có metadata từ DB

[resolveSkillConfig](../HrkUi/src/app/dcs-game/src/app/core/battle-animation/skill-animation-registry.ts:346) tính được `empoweredDurationMs = 3000`, nhưng sau đó [ưu tiên metadata.totalDurationMs](../HrkUi/src/app/dcs-game/src/app/core/battle-animation/skill-animation-registry.ts:356). Migration cung cấp 2200ms cho cùng SkillId Siba nộ.

Probe dùng metadata tương ứng migration: sau 2201ms, timeline chung đã kết thúc trong khi scene mới ở `wings_burst`; phần bay lên bắt đầu 2350ms sẽ không còn host để hiển thị trong luồng thật. Sửa policy chỉ có tác dụng khi metadata null. [Test mới hiện tại](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/vfx-refactor-verification.spec.ts:212) chỉ kiểm tra biến thể với metadata null nên bỏ sót trường hợp này.

**Cần:** biểu diễn budget normal/empowered rõ ràng và kiểm chứng cả payload server thật. Không giải quyết bằng cách bỏ phần thu cánh/bay lên.

### 4. P1 — Mục tiêu đến muộn vẫn để điện liên hoàn đánh vào ba vị trí giả

[Văn Trọng](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/rare-heroes/van-trong-scene-vfx.component.ts:348) lập danh sách target khi bắt đầu cast từ `activeTargetIds`. Lúc SKILL_CAST, danh sách thường chưa được engine đánh dấu. Scene tạo ba vị trí địch giả và đóng chúng vào callback của các timer.

Khi target thật xuất hiện, [updateTargetPositions](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/rare-heroes/van-trong-scene-vfx.component.ts:291) chỉ tìm điểm trong `struckTargets` vốn chưa có trước hit; không sửa kế hoạch target và các segment trong callback. Probe chỉ có một target thật nhưng vẫn ghi nhận ba điểm bị đánh tại vị trí fallback.

Các scene Epic cũng còn nhánh tạo ba đồng minh/địch giả, ví dụ [Kiệt Bác Sĩ](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/epic-heroes/kiet-bac-si-scene-vfx.component.ts:437). Nhiều phép đo vẫn dùng `document.querySelector` toàn trang và chỉ trừ left/top, chưa scope theo trận hay chuyển đổi tỷ lệ khi container bị scale.

**Cần:** lập kế hoạch từ event thuộc đúng cast và đúng loại tác động ngay đầu cast; dùng ID làm định danh. Nếu anchor chưa có, giữ/defer phép đo hoặc chỉ trình diễn ở caster; không tự tạo thêm người nhận hit/heal. Đây là lỗi presentation, không phải server tính thêm sát thương.

### 5. P2 — Pause chỉ dừng CSS/timeline chung, các timer scene vẫn chạy

[Scene bác sĩ](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/epic-heroes/kiet-bac-si-scene-vfx.component.ts:457) và nhiều scene khác vẫn tự gọi `setTimeout`. Host không truyền trạng thái pause, các scene cũng không đăng ký timer qua timeline chung. CSS pause không ngăn callback JavaScript đổi phase/xóa DOM.

Probe: pause tại 200ms ở phase scan; sau 800ms thời gian thực scene đã chuyển sang heal dù timeline chung vẫn paused. Resume sẽ thấy cảnh nhảy đoạn hoặc đã biến mất. Các basic CSS mới còn nhiều duration cố định 0.3–0.45s, chưa dùng visual speed; việc đổi tốc độ giữa cast cũng chưa được kiểm chứng.

**Cần:** một cơ chế clock/timer cho scene và lớp local, có pause/resume/cleanup; duration CSS dùng cùng playback rate. Thêm test pause ở giữa chuyển động và đổi x1/x2/x4.

### 6. P2 — Lifecycle chưa bảo đảm một lần chạy cho một cast

[Kiệt Bác Sĩ](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/epic-heroes/kiet-bac-si-scene-vfx.component.ts:339) gọi start ở cả ngOnChanges đầu tiên và ngOnInit. Angular binding thật qua `componentRef.setInput` tái hiện hai lần start. Lần sau clear timer lần trước nên chưa phải hai bộ timer chạy song song, nhưng vẫn khởi tạo/đo lại không cần thiết.

Ngoài ra [điều kiện phase idle](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/epic-heroes/kiet-bac-si-scene-vfx.component.ts:349) xem cùng cast đã chạy xong là activation mới. Scene bác sĩ kết thúc 1600ms, budget mới là 2400ms; chỉ cần activeTargetIds đổi trong khoảng này là chạy lại scan với đúng castSequence cũ. Mẫu điều kiện này lặp lại trong nhiều Epic/Rare/Legendary và Siba/Prime.

**Cần:** lưu trạng thái đã bắt đầu/đã hoàn tất theo cast identity, chỉ chạy lại khi cast mới; chỉ chọn một lifecycle làm điểm khởi tạo. Test qua binding Angular thật, cả lúc đang chạy và sau khi scene tự kết thúc.

### 7. P2 — Thanh Thái basic vẫn còn generic trắng ở phía nhận đòn

Việc chặn basic ở caster trong [SkillComponent](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.ts:64) chưa áp dụng cho [renderer impact](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/battle-character.component.html:46). [Resolver](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-effect-resolver.util.ts:34) không có identity của Thanh Thái/skill basic này nên trả `generic`.

Probe xác nhận HeroTemplateId 12 + THANH_THAI_DISRESPECTFUL_SWEEP vẫn resolve generic. Kết quả là chổi/sét đỏ có thể chồng thêm flash/vệt chém trắng tại target, dù caster đã được loại bỏ lớp chung.

**Cần:** thống nhất policy chọn lớp cast/hit/scene và cập nhật resolver/renderer nhận đòn; test cả caster và target.

### 8. P2 — Badge mới có thể báo buff sai và số buff bị hardcode

[Kiệt Bác Sĩ](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/epic-heroes/kiet-bac-si-scene-vfx.component.ts:328) coi bất kỳ STATUS_APPLIED nào trong cast là có kháng; khi thiếu event còn mặc định true. Badge cố định +10%/+15% và áp cho mọi target trong danh sách, không đối chiếu recipient/value cụ thể.

[Trường Kiệt](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/epic-heroes/truong-kiet-scene-vfx.component.ts:400) bật `hasPanic` với STATUS_APPLIED có skillId chứa TRUONG_KIET ngay cả khi effectTypeCode không phải PANIC. Basic mới cũng luôn tạo silence pulse/bleed spark mà chưa nhận event tương ứng.

**Cần:** badge/trạng thái chỉ xuất hiện cho target có đúng effect và đúng value từ payload/config. Phân biệt chi tiết trang trí với thông báo trạng thái gameplay.

### 9. P2 — Archive có dữ liệu nhưng đường rollback source chưa hoàn chỉnh

[Manifest](../HrkUi/legacy/skill-vfx/pre-refactor-20261031-033500/manifest.json) có 159 file với checksum khớp hiện tại. Tuy nhiên:

- Không có danh sách file tạo mới sau snapshot; [restore](../HrkUi/legacy/skill-vfx/pre-refactor-20261031-033500/restore.mjs:38) chỉ duyệt file cũ. Sau restore, test mới vẫn import `resolveSkillColor`, `CUSTOM_ULTIMATE_SKILL_IDS`, `EXCLUDED_BASIC_SKILL_IDS` trong khi các file registry/component đã trở lại bản không export các symbol đó. Lệnh kiểm chứng test theo README sẽ không compile.
- [Model animation đã sửa](../HrkUi/src/app/dcs-game/src/app/core/battle-animation/skill-animation.models.ts:26) không nằm trong archive. Thuộc tính thêm hiện là optional nên riêng việc này chưa đủ để gây lỗi runtime, nhưng snapshot không phủ hết tập file đã thay đổi.
- Script chỉ hash file đích, không xác thực bytes archive trước copy; thiếu source archive thì log và tiếp tục, có thể để trạng thái rollback một phần.
- Cờ force được khai báo nhưng không dùng; chưa có kiểm tra xung đột với phiên bản sau refactor trước khi ghi đè. Backup hiện hành trước restore là điểm đã có.

**Cần:** manifest trước/sau và new-files, preflight toàn bộ checksum/path, xử lý xung đột rõ ràng và verify restore + build/test trong bản sao biệt lập. Chưa chạy apply trên workspace thật.

### 10. P2 — Bổ sung timeline vẫn thiếu hai skill basic

Đối chiếu 37 SkillId thiếu config trong audit trước với 39 dòng migration mới: migration bổ sung được 35 trong số đó, đồng thời chỉnh bốn SkillId đã có config. Hai SkillId còn thiếu là CHUAN_MEN_BASIC và HAI_BUG_SLASH; SELECT local trong lượt review vẫn chưa thấy hai config này.

**Cần:** bổ sung có chủ đích, xác nhận API metadata và cache template sau triển khai; không chỉ dựa vào fallback UI.

## Phạm vi mỹ thuật còn thiếu so với prompt

So sánh trực tiếp phần component metadata chứa template + styles với archive cho thấy cả chín scene dưới đây **giống hệt trước refactor** ở phần đó. Có chỉnh lifecycle/tọa độ trong class, nhưng chưa thể tính là hoàn thành yêu cầu nâng hình ảnh/chuyển động:

| Nhóm | Scene nộ còn giữ nguyên template/style |
|---|---|
| Epic | Tiến Dũng Tổng Đài, Quốc Nhân Giả Diện, Cậu Vàng Mặt Lạnh |
| Rare | Trọng Chưa Nổ, Quang Vinh THCS, Nguyên Xàm Lớn, Tiến Dũng Xuân, Văn Trọng Điện Vàng, Tường Long Cấp 3 |

Ví dụ [Quốc Nhân](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/epic-heroes/quoc-nhan-scene-vfx.component.ts:39) vẫn dùng silhouette/streak hình học và mask CSS cũ, chưa có dư ảnh nhận diện nhân vật như prompt. Các local ultimate của nhóm mười hero đầu cũng chưa có thay đổi mỹ thuật riêng trong diff đang review; thay đổi palette/budget/layer không thay thế các yêu cầu đạo cụ và đường chuyển động.

Basic Rare/Epic đã thêm markup/CSS nhận diện; Kiệt Bác Sĩ và Trường Kiệt Chu Mỏ có chỉnh template/style đáng kể. Cần xem trong trận thật để đánh giá độ rõ, đẹp và đồng nhất; không kết luận bằng tên class mới.

## Những phần đã cải thiện

- Host lọc input theo metadata component, tránh gửi các input không tồn tại như trước.
- Policy màu trình diễn không còn phụ thuộc dữ liệu skill mock cho các skill đã khai báo.
- Generic ultimate bị chặn cho các chiêu có scene riêng, gồm Winter/heal.
- Có budget fallback cho Siba/Long Lê và nhiều skill mới; Long Lê basic đã có mốc 1050ms khi thiếu metadata.
- Thay đổi impactActive giữa lúc scene đang chạy không còn restart ngay ở các trường hợp đã có test. Cần hoàn thiện thêm các trường hợp mục 6.
- Đã có archive nằm ngoài source Angular và backup hiện hành trước thao tác restore.

## Thứ tự xử lý đề nghị

1. Sửa migration/rollback và test dữ liệu trước/sau trên DB test.
2. Sửa budget theo biến thể có metadata và kế hoạch target từ event.
3. Thống nhất clock, lifecycle và policy các lớp cast/hit/scene.
4. Sửa badge/event và bổ sung timeline còn thiếu.
5. Hoàn thiện archive/restore, bổ sung regression test ngược lại với các probe lỗi.
6. Tiếp tục phần mỹ thuật còn thiếu, quay/chụp x1/x2/x4, pause/resume, cả hai đội và nhiều mục tiêu trước khi coi refactor hoàn tất.
